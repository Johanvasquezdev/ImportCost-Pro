using Application.Contracts;
using Application.DTOs.GastosImportacion;
using Persistence.Common;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Application.Services;

// Coordina las reglas de negocio de gastos de importacion y delega la persistencia al repositorio.
public class GastoImportacionService : IGastoImportacionService
{
    private readonly IGastoImportacionRepository _repository;
    private readonly IOrdenImportacionRepository _ordenRepository;
    private readonly IMonedaRepository _monedaRepository;

    public GastoImportacionService(IGastoImportacionRepository repository, IOrdenImportacionRepository ordenRepository, IMonedaRepository monedaRepository)
    {
        _repository = repository;
        _ordenRepository = ordenRepository;
        _monedaRepository = monedaRepository;
    }

    public Task<ServiceResult<GastoImportacionSelectDto>> AgregarAsync(GastoImportacionCreateDto dto) =>
        AgregarAsync(dto.OrdenImportacionId, dto);

    public async Task<ServiceResult<GastoImportacionSelectDto>> AgregarAsync(int ordenId, GastoImportacionCreateDto dto)
    {
        var validation = ServiceValidation.ValidateId<GastoImportacionSelectDto>(ordenId, "orden") ??
            ServiceValidation.ValidateDto<GastoImportacionSelectDto>(dto) ??
            ValidateGasto(dto?.MonedaId, dto?.Monto ?? 0, dto?.Fecha ?? default, dto?.MetodoDistribucion ?? default, dto?.Tipo);
        if (validation is not null)
        {
            return validation;
        }

        var orden = await _ordenRepository.GetByIdAsync(ordenId);
        if (orden is null)
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("Orden no encontrada.");
        }

        if (orden.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("No se pueden registrar gastos en una orden que no esta en estado Abierta.");
        }

        var moneda = await _monedaRepository.GetByIdAsync(dto!.MonedaId);
        if (moneda is null || !moneda.Activa)
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("La moneda seleccionada no existe o no esta activa.");
        }

        if (dto.Tipo is TipoGasto.FleteInternacional or TipoGasto.SeguroInternacional &&
            await _repository.ExistsTypeInOrderAsync(ordenId, dto.Tipo))
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail($"Ya existe un gasto de {dto.Tipo} registrado para esta orden.");
        }

        var gasto = new GastoImportacion
        {
            OrdenImportacionId = ordenId,
            Tipo = dto.Tipo,
            MonedaId = dto.MonedaId,
            Monto = dto.Monto,
            Fecha = dto.Fecha,
            MetodoDistribucion = dto.MetodoDistribucion
        };

        await _repository.AddAsync(gasto);
        await _repository.SaveChangesAsync();
        gasto = await _repository.GetByIdAsync(gasto.Id) ?? gasto;
        return ServiceResult<GastoImportacionSelectDto>.Ok(MapToDto(gasto));
    }

    public async Task<ServiceResult<GastoImportacionSelectDto>> ActualizarAsync(GastoImportacionEditDto dto)
    {
        var validation = ServiceValidation.ValidateDto<GastoImportacionSelectDto>(dto) ??
            ServiceValidation.ValidateId<GastoImportacionSelectDto>(dto?.Id ?? 0, "gasto de importacion") ??
            ValidateGasto(dto?.MonedaId, dto?.Monto ?? 0, dto?.Fecha ?? default, dto?.MetodoDistribucion ?? default, dto?.Tipo);
        if (validation is not null)
        {
            return validation;
        }

        var gasto = await _repository.GetByIdAsync(dto!.Id);
        if (gasto is null)
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("Gasto no encontrado.");
        }

        if (gasto.OrdenImportacion?.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("No se pueden editar gastos de una orden que no esta en estado Abierta.");
        }

        gasto.Monto = dto.Monto;
        gasto.Tipo = dto.Tipo;
        gasto.MonedaId = dto.MonedaId;
        gasto.Fecha = dto.Fecha;
        gasto.MetodoDistribucion = dto.MetodoDistribucion;

        _repository.Update(gasto);
        await _repository.SaveChangesAsync();
        gasto = await _repository.GetByIdAsync(gasto.Id) ?? gasto;
        return ServiceResult<GastoImportacionSelectDto>.Ok(MapToDto(gasto));
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "gasto de importacion");
        if (validation is not null)
        {
            return validation;
        }

        var gasto = await _repository.GetByIdAsync(id);
        if (gasto is null)
        {
            return ServiceResult.Fail("Gasto no encontrado.");
        }

        if (gasto.OrdenImportacion?.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult.Fail("No se pueden eliminar gastos de una orden que no esta en estado Abierta.");
        }

        _repository.Remove(gasto);
        await _repository.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<GastoImportacionSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<GastoImportacionSelectDto>(id, "gasto de importacion");
        if (validation is not null)
        {
            return validation;
        }

        var gasto = await _repository.GetByIdAsync(id);
        return gasto is null
            ? ServiceResult<GastoImportacionSelectDto>.Fail("Gasto no encontrado.")
            : ServiceResult<GastoImportacionSelectDto>.Ok(MapToDto(gasto));
    }

    public async Task<ServiceResult<IEnumerable<GastoImportacionSelectDto>>> ObtenerPorOrdenAsync(int ordenId)
    {
        var validation = ServiceValidation.ValidateId<IEnumerable<GastoImportacionSelectDto>>(ordenId, "orden");
        if (validation is not null)
        {
            return validation;
        }

        return ServiceResult<IEnumerable<GastoImportacionSelectDto>>.Ok((await _repository.GetByOrderAsync(ordenId)).Select(MapToDto));
    }

    private static ServiceResult<GastoImportacionSelectDto>? ValidateGasto(int? monedaId, decimal monto, DateTime fecha, MetodoDistribucion metodoDistribucion, TipoGasto? tipoGasto)
    {
        var validation = monedaId.HasValue
            ? ServiceValidation.ValidateId<GastoImportacionSelectDto>(monedaId.Value, "moneda")
            : null;

        if (validation is not null)
        {
            return validation;
        }

        if (tipoGasto.HasValue && !Enum.IsDefined(tipoGasto.Value))
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("El tipo de gasto seleccionado no es valido.");
        }

        if (!Enum.IsDefined(metodoDistribucion))
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("El metodo de distribucion seleccionado no es valido.");
        }

        return ServiceValidation.ValidatePositive<GastoImportacionSelectDto>(monto, "El monto") ??
            ServiceValidation.ValidateDate<GastoImportacionSelectDto>(fecha, "La fecha");
    }

    private static GastoImportacionSelectDto MapToDto(GastoImportacion gasto) => new()
    {
        Id = gasto.Id,
        Tipo = gasto.Tipo,
        MonedaId = gasto.MonedaId,
        MonedaNombre = gasto.Moneda?.Nombre ?? string.Empty,
        Monto = gasto.Monto,
        Fecha = gasto.Fecha,
        MetodoDistribucion = gasto.MetodoDistribucion,
        OrdenId = gasto.OrdenImportacionId,
        OrdenNumero = gasto.OrdenImportacion?.NumeroOrden ?? string.Empty,
    };

    public async Task<ServiceResult<IEnumerable<GastoImportacionSelectDto>>> ObtenerTodosAsync()
    {
        try
        {
            var gastos = await _repository.GetAllAsync();
            return ServiceResult<IEnumerable<GastoImportacionSelectDto>>.Ok(gastos.Select(MapToDto));
        }
        catch (Exception)
        {
            return ServiceResult<IEnumerable<GastoImportacionSelectDto>>.Fail("Error al obtener los gastos.");
        }
    }
}

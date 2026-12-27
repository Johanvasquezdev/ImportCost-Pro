using Application.Contracts;
using Application.DTOs.OrdenesImportacion;
using Persistence.Common;
using Persistence.Entities;
using Persistence.Repositories;
using Persistence.Repositories.Interfaces;

namespace Application.Services;

public class OrdenImportacionService : IOrdenImportacionService
{
    private readonly IOrdenImportacionRepository _repository;
    private readonly IImportadorRepository _importadorRepository;
    private readonly IProveedorRepository _proveedorRepository;
    private readonly IPaisRepository _paisRepository;
    private readonly IMonedaRepository _monedaRepository;
    private readonly IDetalleProductoRepository _detalleProductoRepository;

    public OrdenImportacionService(
        IOrdenImportacionRepository repository,
        IImportadorRepository importadorRepository,
        IProveedorRepository proveedorRepository,
        IPaisRepository paisRepository,
        IMonedaRepository monedaRepository,
        IDetalleProductoRepository detalleProductoRepository)
    {
        _repository = repository;
        _importadorRepository = importadorRepository;
        _proveedorRepository = proveedorRepository;
        _paisRepository = paisRepository;
        _monedaRepository = monedaRepository;
        _detalleProductoRepository = detalleProductoRepository;
    }

    public async Task<ServiceResult<OrdenImportacionSelectDto>> CrearAsync(OrdenImportacionCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<OrdenImportacionSelectDto>(dto) ??
            ValidateOrden(dto?.NumeroOrden, dto?.ImportadorId ?? 0, dto?.ProveedorId ?? 0, dto?.PaisOrigenId ?? 0, dto?.MonedaId ?? 0, dto?.FechaOrden ?? default, dto?.Observaciones);
        if (validation is not null)
        {
            return validation;
        }

        var numeroOrden = dto!.NumeroOrden.Trim();
        if (await _repository.ExistsNumeroOrdenAsync(numeroOrden))
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("Ya existe una orden registrada con este numero.");
        }

        validation = await ValidateRelationsAsync(dto.ImportadorId, dto.ProveedorId, dto.PaisOrigenId, dto.MonedaId);
        if (validation is not null)
        {
            return validation;
        }

        var orden = new OrdenImportacion
        {
            NumeroOrden = numeroOrden,
            ImportadorId = dto.ImportadorId,
            ProveedorId = dto.ProveedorId,
            PaisOrigenId = dto.PaisOrigenId,
            MonedaId = dto.MonedaId,
            FechaOrden = DateTime.SpecifyKind(dto.FechaOrden.Date, DateTimeKind.Utc),
            ModalidadTransporte = dto.ModalidadTransporte,
            Observaciones = dto.Observaciones,
            Estado = EstadoOrden.Abierta,
            FOBTotal = 0m,
            TieneCalculoOficial = false,
            FechaCreacion = DateTime.UtcNow
        };

        await _repository.AddAsync(orden);
        await _repository.SaveChangesAsync();
        orden = await _repository.GetByIdAsync(orden.Id) ?? orden;
        return ServiceResult<OrdenImportacionSelectDto>.Ok(MapToDto(orden));
    }

    public async Task<ServiceResult<OrdenImportacionSelectDto>> ActualizarAsync(OrdenImportacionEditDto dto)
    {
        var validation = ServiceValidation.ValidateDto<OrdenImportacionSelectDto>(dto) ??
            ServiceValidation.ValidateId<OrdenImportacionSelectDto>(dto?.Id ?? 0, "orden") ??
            ValidateOrden(dto?.NumeroOrden, dto?.ImportadorId ?? 0, dto?.ProveedorId ?? 0, dto?.PaisOrigenId ?? 0, dto?.MonedaId ?? 0, dto?.FechaOrden ?? default, dto?.Observaciones);
        if (validation is not null)
        {
            return validation;
        }

        var orden = await _repository.GetByIdAsync(dto!.Id);
        if (orden is null)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("Orden no encontrada.");
        }

        if (orden.Estado is EstadoOrden.Cerrada or EstadoOrden.Cancelada)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("No se puede editar una orden cerrada o cancelada.");
        }

        var numeroOrden = dto.NumeroOrden.Trim();
        if (await _repository.ExistsNumeroOrdenAsync(numeroOrden, dto.Id))
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("Ya existe una orden registrada con este numero.");
        }

        validation = await ValidateRelationsAsync(dto.ImportadorId, dto.ProveedorId, dto.PaisOrigenId, dto.MonedaId);
        if (validation is not null)
        {
            return validation;
        }

        orden.NumeroOrden = numeroOrden;
        orden.ImportadorId = dto.ImportadorId;
        orden.ProveedorId = dto.ProveedorId;
        orden.PaisOrigenId = dto.PaisOrigenId;
        orden.MonedaId = dto.MonedaId;
        orden.FechaOrden = DateTime.SpecifyKind(dto.FechaOrden.Date, DateTimeKind.Utc);
        orden.ModalidadTransporte = dto.ModalidadTransporte;
        orden.Observaciones = dto.Observaciones;
        orden.FechaModificacion = DateTime.UtcNow;

        _repository.Update(orden);
        await _repository.SaveChangesAsync();
        orden = await _repository.GetByIdAsync(orden.Id) ?? orden;
        return ServiceResult<OrdenImportacionSelectDto>.Ok(MapToDto(orden));
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "orden");
        if (validation is not null)
        {
            return validation;
        }

        var orden = await _repository.GetByIdAsync(id);
        if (orden is null)
        {
            return ServiceResult.Fail("Orden no encontrada.");
        }

        if (await _repository.HasOfficialCalculationAsync(id))
        {
            return ServiceResult.Fail("No se puede eliminar una orden que ya tiene un calculo oficial de landed cost guardado.");
        }

        _repository.Remove(orden);
        await _repository.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<OrdenImportacionSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<OrdenImportacionSelectDto>(id, "orden");
        if (validation is not null)
        {
            return validation;
        }

        var orden = await _repository.GetByIdAsync(id);
        return orden is null
            ? ServiceResult<OrdenImportacionSelectDto>.Fail("Orden no encontrada.")
            : ServiceResult<OrdenImportacionSelectDto>.Ok(MapToDto(orden));
    }

    public async Task<ServiceResult<IEnumerable<OrdenImportacionSelectDto>>> ObtenerTodas() =>
        ServiceResult<IEnumerable<OrdenImportacionSelectDto>>.Ok((await _repository.GetAllAsync()).Select(MapToDto));

    public async Task<ServiceResult> CancelarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "orden");
        if (validation is not null)
        {
            return validation;
        }

        var orden = await _repository.GetByIdAsync(id);
        if (orden is null)
        {
            return ServiceResult.Fail("Orden no encontrada.");
        }

        if (orden.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult.Fail("Solo se pueden cancelar ordenes en estado Abierta.");
        }

        orden.Estado = EstadoOrden.Cancelada;
        orden.FechaModificacion = DateTime.UtcNow;
        _repository.Update(orden);
        await _repository.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> CerrarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "orden");
        if (validation is not null)
        {
            return validation;
        }

        var orden = await _repository.GetByIdAsync(id);
        if (orden is null)
        {
            return ServiceResult.Fail("Orden no encontrada.");
        }

        if (orden.Estado != EstadoOrden.Calculada)
        {
            return ServiceResult.Fail("Solo se pueden cerrar ordenes en estado Calculada.");
        }

        if (!await _repository.HasOfficialCalculationAsync(id))
        {
            return ServiceResult.Fail("No se puede cerrar una orden sin calculo oficial de landed cost.");
        }

        orden.Estado = EstadoOrden.Cerrada;
        orden.FechaModificacion = DateTime.UtcNow;
        _repository.Update(orden);
        await _repository.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    private async Task<ServiceResult<OrdenImportacionSelectDto>?> ValidateRelationsAsync(int importadorId, int proveedorId, int paisOrigenId, int monedaId)
    {
        var importador = await _importadorRepository.GetByIdAsync(importadorId);
        if (importador is null || !importador.Activo)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("El importador seleccionado no existe o no esta activo.");
        }

        var proveedor = await _proveedorRepository.GetByIdAsync(proveedorId);
        if (proveedor is null || !proveedor.Activo)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("El proveedor seleccionado no existe o no esta activo.");
        }

        var pais = await _paisRepository.GetByIdAsync(paisOrigenId);
        if (pais is null || !pais.Activo)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("El pais de origen seleccionado no existe o no esta activo.");
        }

        var moneda = await _monedaRepository.GetByIdAsync(monedaId);
        if (moneda is null || !moneda.Activa)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("La moneda seleccionada no existe o no esta activa.");
        }

        return null;
    }

    private static ServiceResult<OrdenImportacionSelectDto>? ValidateOrden(string? numeroOrden, int importadorId, int proveedorId, int paisOrigenId, int monedaId, DateTime fechaOrden, string? observaciones) =>
        ServiceValidation.ValidateRequiredString<OrdenImportacionSelectDto>(numeroOrden, "El numero de orden") ??
        ServiceValidation.ValidateMaxLength<OrdenImportacionSelectDto>(numeroOrden, 50, "El numero de orden") ??
        ServiceValidation.ValidateId<OrdenImportacionSelectDto>(importadorId, "importador") ??
        ServiceValidation.ValidateId<OrdenImportacionSelectDto>(proveedorId, "proveedor") ??
        ServiceValidation.ValidateId<OrdenImportacionSelectDto>(paisOrigenId, "pais de origen") ??
        ServiceValidation.ValidateId<OrdenImportacionSelectDto>(monedaId, "moneda") ??
        ServiceValidation.ValidateDate<OrdenImportacionSelectDto>(fechaOrden, "La fecha de la orden") ??
        ServiceValidation.ValidateMaxLength<OrdenImportacionSelectDto>(observaciones, 500, "Las observaciones");

    private static OrdenImportacionSelectDto MapToDto(OrdenImportacion orden) => new()
    {
        Id = orden.Id,
        NumeroOrden = orden.NumeroOrden,
        ImportadorId = orden.ImportadorId,
        ImportadorNombre = orden.Importador?.Nombre ?? string.Empty,
        ProveedorId = orden.ProveedorId,
        ProveedorNombre = orden.Proveedor?.Nombre ?? string.Empty,
        PaisOrigenId = orden.PaisOrigenId,
        PaisOrigenNombre = orden.PaisOrigen?.Nombre ?? string.Empty,
        MonedaId = orden.MonedaId,
        MonedaNombre = orden.Moneda?.Nombre ?? string.Empty,
        FechaOrden = orden.FechaOrden,
        ModalidadTransporte = orden.ModalidadTransporte,
        Observaciones = orden.Observaciones,
        FOBTotal = orden.FOBTotal,
        Estado = orden.Estado,
        TieneCalculoOficial = orden.TieneCalculoOficial
    };

    public async Task<bool> TieneProductosAsync(int id)
    {
        return await _detalleProductoRepository.ExistsByOrdenAsync(id);
    }
}

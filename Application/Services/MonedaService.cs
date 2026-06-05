using Application.Contracts;
using Application.DTOs.Monedas;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Application.Services;

public class MonedaService : IMonedaService
{
    private readonly IMonedaRepository _repository;

    public MonedaService(IMonedaRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServiceResult<MonedaSelectDto>> CrearAsync(MonedaCreateDto dto)
    {
        if (dto!.EsMonedaLocal && dto.Activa)
        {
            var existeMonedaLocal = await _repository.ExistsLocalCurrencyAsync();
            if (existeMonedaLocal)
            {
                return ServiceResult<MonedaSelectDto>.Fail(
                    "Ya existe una moneda configurada como moneda local..."
                );
            }
        }
        var validation = ServiceValidation.ValidateDto<MonedaSelectDto>(dto) ??
            ValidateMoneda(dto?.Nombre, dto?.CodigoISO, dto?.Simbolo);
        if (validation is not null)
        {
            return validation;
        }
        

        var codigoIso = dto!.CodigoISO.Trim().ToUpperInvariant();
        if (await _repository.ExistsCodigoIsoAsync(codigoIso))
        {
            return ServiceResult<MonedaSelectDto>.Fail("Ya existe una moneda registrada con este codigo ISO.");
        }

        if (dto.EsMonedaLocal && await _repository.ExistsLocalCurrencyAsync())
        {
            return ServiceResult<MonedaSelectDto>.Fail("Ya existe una moneda local activa configurada.");
        }

        var moneda = new Moneda
        {
            Nombre = dto.Nombre.Trim(),
            CodigoISO = codigoIso,
            Simbolo = dto.Simbolo.Trim(),
            EsMonedaLocal = dto.EsMonedaLocal,
            Activa = dto.Activa
        };

        await _repository.AddAsync(moneda);
        await _repository.SaveChangesAsync();
        return ServiceResult<MonedaSelectDto>.Ok(MapToDto(moneda));
    }

    public async Task<ServiceResult<MonedaSelectDto>> ActualizarAsync(MonedaEditDto dto)
    {
        var validation = ServiceValidation.ValidateDto<MonedaSelectDto>(dto) ??
            ServiceValidation.ValidateId<MonedaSelectDto>(dto?.Id ?? 0, "moneda") ??
            ValidateMoneda(dto?.Nombre, dto?.CodigoISO, dto?.Simbolo);
        if (validation is not null)
        {
            return validation;
        }

        var moneda = await _repository.GetByIdAsync(dto!.Id);
        if (moneda is null)
        {
            return ServiceResult<MonedaSelectDto>.Fail("Moneda no encontrada.");
        }

        var codigoIso = dto.CodigoISO.Trim().ToUpperInvariant();
        if (await _repository.ExistsCodigoIsoAsync(codigoIso, dto.Id))
        {
            return ServiceResult<MonedaSelectDto>.Fail("Ya existe una moneda registrada con este codigo ISO.");
        }

        if (dto.EsMonedaLocal && dto.Activa && await _repository.ExistsLocalCurrencyAsync(dto.Id))
        {
            return ServiceResult<MonedaSelectDto>.Fail("Ya existe una moneda local activa configurada.");
        }

        moneda.Nombre = dto.Nombre.Trim();
        moneda.CodigoISO = codigoIso;
        moneda.Simbolo = dto.Simbolo.Trim();
        moneda.EsMonedaLocal = dto.EsMonedaLocal;
        moneda.Activa = dto.Activa;

        _repository.Update(moneda);
        await _repository.SaveChangesAsync();
        return ServiceResult<MonedaSelectDto>.Ok(MapToDto(moneda));
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "moneda");
        if (validation is not null)
        {
            return validation;
        }

        var moneda = await _repository.GetByIdAsync(id);
        if (moneda is null)
        {
            return ServiceResult.Fail("Moneda no encontrada.");
        }

        if (await _repository.IsInUseAsync(id))
        {
            return ServiceResult.Fail("No se puede eliminar esta moneda porque esta siendo utilizada por otros modulos. Cambie su estado a inactiva.");
        }

        _repository.Remove(moneda);
        await _repository.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<MonedaSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<MonedaSelectDto>(id, "moneda");
        if (validation is not null)
        {
            return validation;
        }

        var moneda = await _repository.GetByIdAsync(id);
        return moneda is null
            ? ServiceResult<MonedaSelectDto>.Fail("Moneda no encontrada.")
            : ServiceResult<MonedaSelectDto>.Ok(MapToDto(moneda));
    }

    public async Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerActivas() =>
        ServiceResult<IEnumerable<MonedaSelectDto>>.Ok((await _repository.GetActiveAsync()).Select(MapToDto));

    public Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerActivasAsync() => ObtenerActivas();

    public async Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerTodas() =>
        ServiceResult<IEnumerable<MonedaSelectDto>>.Ok((await _repository.GetAllAsync()).Select(MapToDto));

    public async Task<ServiceResult<MonedaSelectDto>> ObtenerMonedaLocalAsync()
    {
        var moneda = await _repository.GetLocalCurrencyAsync();
        return moneda is null
            ? ServiceResult<MonedaSelectDto>.Fail("No existe una moneda local activa configurada.")
            : ServiceResult<MonedaSelectDto>.Ok(MapToDto(moneda));
    }

    private static ServiceResult<MonedaSelectDto>? ValidateMoneda(string? nombre, string? codigoIso, string? simbolo) =>
        ServiceValidation.ValidateRequiredString<MonedaSelectDto>(nombre, "El nombre de la moneda") ??
        ServiceValidation.ValidateMaxLength<MonedaSelectDto>(nombre, 100, "El nombre de la moneda") ??
        ServiceValidation.ValidateRequiredString<MonedaSelectDto>(codigoIso, "El codigo ISO") ??
        ServiceValidation.ValidateExactLength<MonedaSelectDto>(codigoIso, 3, "El codigo ISO") ??
        ServiceValidation.ValidateRequiredString<MonedaSelectDto>(simbolo, "El simbolo") ??
        ServiceValidation.ValidateMaxLength<MonedaSelectDto>(simbolo, 5, "El simbolo");

    private static MonedaSelectDto MapToDto(Moneda moneda) => new()
    {
        Id = moneda.Id,
        Nombre = moneda.Nombre,
        CodigoISO = moneda.CodigoISO,
        Simbolo = moneda.Simbolo,
        EsMonedaLocal = moneda.EsMonedaLocal,
        Activa = moneda.Activa
    };

    public async Task<bool> TieneOrdenesAsociadasAsync(int id)
    {
        return await _repository.IsInUseAsync(id);
    }
}

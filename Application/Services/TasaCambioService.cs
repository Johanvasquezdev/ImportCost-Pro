using Application.Contracts;
using Application.DTOs.TasasCambio;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Application.Services;

// Coordina las reglas de negocio de tasas de cambio y delega la persistencia al repositorio.
public class TasaCambioService : ITasaCambioService
{
    private readonly ITasaCambioRepository _repository;
    private readonly IMonedaRepository _monedaRepository;

    public TasaCambioService(ITasaCambioRepository repository, IMonedaRepository monedaRepository)
    {
        _repository = repository;
        _monedaRepository = monedaRepository;
    }

    public async Task<ServiceResult<TasaCambioSelectDto>> CrearAsync(TasaCambioCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<TasaCambioSelectDto>(dto) ??
            ValidateTasa(dto?.MonedaOrigenId ?? 0, dto?.MonedaDestinoId ?? 0, dto?.Tasa ?? 0, dto?.FechaVigencia ?? default);
        if (validation is not null)
        {
            return validation;
        }

        validation = await ValidateCurrenciesAsync(dto!.MonedaOrigenId, dto.MonedaDestinoId);
        if (validation is not null)
        {
            return validation;
        }

        var tasa = new TasaCambio
        {
            MonedaOrigenId = dto.MonedaOrigenId,
            MonedaDestinoId = dto.MonedaDestinoId,
            Tasa = dto.Tasa,
            FechaVigencia = dto.FechaVigencia,
            Activa = dto.Activa
        };

        await _repository.AddAsync(tasa);
        await _repository.SaveChangesAsync();
        tasa = await _repository.GetByIdAsync(tasa.Id) ?? tasa;
        return ServiceResult<TasaCambioSelectDto>.Ok(MapToDto(tasa));
    }

    public async Task<ServiceResult<TasaCambioSelectDto>> ActualizarAsync(TasaCambioEditDto dto)
    {
        var validation = ServiceValidation.ValidateDto<TasaCambioSelectDto>(dto) ??
            ServiceValidation.ValidateId<TasaCambioSelectDto>(dto?.Id ?? 0, "tasa de cambio") ??
            ValidateTasa(dto?.MonedaOrigenId ?? 0, dto?.MonedaDestinoId ?? 0, dto?.Tasa ?? 0, dto?.FechaVigencia ?? default);
        if (validation is not null)
        {
            return validation;
        }

        var tasa = await _repository.GetByIdAsync(dto!.Id);
        if (tasa is null)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("Tasa de cambio no encontrada.");
        }

        validation = await ValidateCurrenciesAsync(dto.MonedaOrigenId, dto.MonedaDestinoId);
        if (validation is not null)
        {
            return validation;
        }

        tasa.MonedaOrigenId = dto.MonedaOrigenId;
        tasa.MonedaDestinoId = dto.MonedaDestinoId;
        tasa.Tasa = dto.Tasa;
        tasa.FechaVigencia = dto.FechaVigencia;
        tasa.Activa = dto.Activa;

        _repository.Update(tasa);
        await _repository.SaveChangesAsync();
        tasa = await _repository.GetByIdAsync(tasa.Id) ?? tasa;
        return ServiceResult<TasaCambioSelectDto>.Ok(MapToDto(tasa));
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "tasa de cambio");
        if (validation is not null)
        {
            return validation;
        }

        var tasa = await _repository.GetByIdAsync(id);
        if (tasa is null)
        {
            return ServiceResult.Fail("Tasa de cambio no encontrada.");
        }

        _repository.Remove(tasa);
        await _repository.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<TasaCambioSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<TasaCambioSelectDto>(id, "tasa de cambio");
        if (validation is not null)
        {
            return validation;
        }

        var tasa = await _repository.GetByIdAsync(id);
        return tasa is null
            ? ServiceResult<TasaCambioSelectDto>.Fail("Tasa de cambio no encontrada.")
            : ServiceResult<TasaCambioSelectDto>.Ok(MapToDto(tasa));
    }

    public async Task<ServiceResult<IEnumerable<TasaCambioSelectDto>>> ObtenerActivas() =>
        ServiceResult<IEnumerable<TasaCambioSelectDto>>.Ok((await _repository.GetActiveAsync()).Select(MapToDto));

    public async Task<ServiceResult<IEnumerable<TasaCambioSelectDto>>> ObtenerTodas() =>
        ServiceResult<IEnumerable<TasaCambioSelectDto>>.Ok((await _repository.GetAllAsync()).Select(MapToDto));

    public async Task<ServiceResult<TasaCambioSelectDto>> ObtenerTasaVigenteAsync(int monedaOrigenId, int monedaDestinoId, DateTime fecha)
    {
        var validation = ValidateCurrencyPair(monedaOrigenId, monedaDestinoId);
        if (validation is not null)
        {
            return validation;
        }

        validation = await ValidateCurrenciesAsync(monedaOrigenId, monedaDestinoId);
        if (validation is not null)
        {
            return validation;
        }

        var tasa = await _repository.GetCurrentRateAsync(monedaOrigenId, monedaDestinoId, fecha);
        return tasa is null
            ? ServiceResult<TasaCambioSelectDto>.Fail("No existe una tasa de cambio vigente para los criterios especificados.")
            : ServiceResult<TasaCambioSelectDto>.Ok(MapToDto(tasa));
    }

    private async Task<ServiceResult<TasaCambioSelectDto>?> ValidateCurrenciesAsync(int monedaOrigenId, int monedaDestinoId)
    {
        var origen = await _monedaRepository.GetByIdAsync(monedaOrigenId);
        var destino = await _monedaRepository.GetByIdAsync(monedaDestinoId);

        if (origen is null || !origen.Activa || destino is null || !destino.Activa)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("Las monedas de origen y destino deben existir y estar activas.");
        }

        var monedaLocal = await _monedaRepository.GetLocalCurrencyAsync();
        if (monedaLocal is null)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("Debe existir una moneda local activa antes de registrar tasas de cambio.");
        }

        return destino.Id != monedaLocal.Id
            ? ServiceResult<TasaCambioSelectDto>.Fail($"La moneda destino de la tasa de cambio debe ser la moneda local activa ({monedaLocal.CodigoISO}).")
            : null;
    }

    private static ServiceResult<TasaCambioSelectDto>? ValidateCurrencyPair(int monedaOrigenId, int monedaDestinoId)
    {
        if (monedaOrigenId <= 0 || monedaDestinoId <= 0)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("Las monedas de origen y destino son requeridas.");
        }

        return monedaOrigenId == monedaDestinoId
            ? ServiceResult<TasaCambioSelectDto>.Fail("La moneda de origen y destino no pueden ser la misma.")
            : null;
    }

    private static ServiceResult<TasaCambioSelectDto>? ValidateTasa(int monedaOrigenId, int monedaDestinoId, decimal tasa, DateTime fechaVigencia) =>
        ValidateCurrencyPair(monedaOrigenId, monedaDestinoId) ??
        ServiceValidation.ValidatePositive<TasaCambioSelectDto>(tasa, "La tasa") ??
        ServiceValidation.ValidateDate<TasaCambioSelectDto>(fechaVigencia, "La fecha de vigencia");

    private static TasaCambioSelectDto MapToDto(TasaCambio tasa) => new()
    {
        Id = tasa.Id,
        MonedaOrigenId = tasa.MonedaOrigenId,
        MonedaOrigenNombre = tasa.MonedaOrigen?.Nombre ?? string.Empty,
        MonedaOrigenCodigo = tasa.MonedaOrigen?.CodigoISO ?? string.Empty,
        MonedaDestinoId = tasa.MonedaDestinoId,
        MonedaDestinoNombre = tasa.MonedaDestino?.Nombre ?? string.Empty,
        MonedaDestinoCodigo = tasa.MonedaDestino?.CodigoISO ?? string.Empty,
        Tasa = tasa.Tasa,
        FechaVigencia = tasa.FechaVigencia,
        Activa = tasa.Activa
    };
}

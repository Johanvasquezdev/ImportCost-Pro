using Application.DTOs.TasasCambio;
using Application.Interfaces;
using Application.Contracts;

namespace Application.Services;

// Coordina las validaciones de aplicacion para TasaCambio antes de delegar la persistencia.
public class TasaCambioService : ITasaCambioService
{
    private readonly ITasaCambioRepository _repository;

    public TasaCambioService(ITasaCambioRepository repository)
    {
        _repository = repository;
    }

    // Valida monedas distintas, tasa positiva y fecha antes de crear la tasa.
    public Task<ServiceResult<TasaCambioSelectDto>> CrearAsync(TasaCambioCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<TasaCambioSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateTasa(dto.MonedaOrigenId, dto.MonedaDestinoId, dto.Tasa, dto.FechaVigencia);
        return validation is not null ? Task.FromResult(validation) : _repository.CrearAsync(dto);
    }

    // Valida el identificador, monedas distintas, tasa positiva y fecha antes de actualizar la tasa.
    public Task<ServiceResult<TasaCambioSelectDto>> ActualizarAsync(TasaCambioEditDto dto)
    {
        if (dto is null)
        {
            return Task.FromResult(ServiceResult<TasaCambioSelectDto>.Fail("Los datos recibidos son requeridos."));
        }

        var validation = ServiceValidation.ValidateId<TasaCambioSelectDto>(dto.Id, "tasa de cambio") ??
            ServiceValidation.ValidateDto<TasaCambioSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateTasa(dto.MonedaOrigenId, dto.MonedaDestinoId, dto.Tasa, dto.FechaVigencia);

        return validation is not null ? Task.FromResult(validation) : _repository.ActualizarAsync(dto);
    }

    // Valida que la tasa solicitada sea valida antes de eliminarla.
    public Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "tasa de cambio");
        return validation is not null ? Task.FromResult(validation) : _repository.EliminarAsync(id);
    }

    // Valida que la tasa solicitada sea valida antes de consultarla.
    public Task<ServiceResult<TasaCambioSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<TasaCambioSelectDto>(id, "tasa de cambio");
        return validation is not null ? Task.FromResult(validation) : _repository.ObtenerPorIdAsync(id);
    }

    public Task<ServiceResult<IEnumerable<TasaCambioSelectDto>>> ObtenerActivas() => _repository.ObtenerActivas();

    // Valida los criterios usados para buscar la tasa vigente mas reciente.
    public Task<ServiceResult<TasaCambioSelectDto>> ObtenerTasaVigenteAsync(int monedaOrigenId, int monedaDestinoId, DateTime fecha)
    {
        var validation = ValidateCurrencyPair(monedaOrigenId, monedaDestinoId);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        if (fecha == default)
        {
            return Task.FromResult(ServiceResult<TasaCambioSelectDto>.Fail("La fecha de vigencia es requerida."));
        }

        return _repository.ObtenerTasaVigenteAsync(monedaOrigenId, monedaDestinoId, fecha);
    }

    // Garantiza que una tasa no convierta una moneda hacia si misma.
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

    // Valida las monedas, tasa y fecha de vigencia requeridas para una tasa de cambio.
    private static ServiceResult<TasaCambioSelectDto>? ValidateTasa(int monedaOrigenId, int monedaDestinoId, decimal tasa, DateTime fechaVigencia)
    {
        return ValidateCurrencyPair(monedaOrigenId, monedaDestinoId) ??
            ServiceValidation.ValidatePositive<TasaCambioSelectDto>(tasa, "La tasa") ??
            ServiceValidation.ValidateDate<TasaCambioSelectDto>(fechaVigencia, "La fecha de vigencia");
    }
}

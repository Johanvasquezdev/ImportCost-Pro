using Application.DTOs.Monedas;
using Application.Interfaces;
using Application.Contracts;

namespace Application.Services;

// Coordina las validaciones de aplicacion para Moneda antes de delegar la persistencia.
public class MonedaService : IMonedaService
{
    private readonly IMonedaRepository _repository;

    public MonedaService(IMonedaRepository repository)
    {
        _repository = repository;
    }

    // Valida los datos de entrada y normaliza el codigo ISO antes de crear la moneda.
    public Task<ServiceResult<MonedaSelectDto>> CrearAsync(MonedaCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<MonedaSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateMoneda(dto.Nombre, dto.CodigoISO, dto.Simbolo);
        return validation is not null ? Task.FromResult(validation) : _repository.CrearAsync(dto);
    }

    // Valida el identificador, datos y codigo ISO antes de actualizar la moneda.
    public Task<ServiceResult<MonedaSelectDto>> ActualizarAsync(MonedaEditDto dto)
    {
        if (dto is null)
        {
            return Task.FromResult(ServiceResult<MonedaSelectDto>.Fail("Los datos recibidos son requeridos."));
        }

        var validation = ServiceValidation.ValidateId<MonedaSelectDto>(dto.Id, "moneda") ??
            ServiceValidation.ValidateDto<MonedaSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateMoneda(dto.Nombre, dto.CodigoISO, dto.Simbolo);

        return validation is not null ? Task.FromResult(validation) : _repository.ActualizarAsync(dto);
    }

    // Valida que la moneda solicitada sea valida antes de eliminarla.
    public Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "moneda");
        return validation is not null ? Task.FromResult(validation) : _repository.EliminarAsync(id);
    }

    // Valida que la moneda solicitada sea valida antes de consultarla.
    public Task<ServiceResult<MonedaSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<MonedaSelectDto>(id, "moneda");
        return validation is not null ? Task.FromResult(validation) : _repository.ObtenerPorIdAsync(id);
    }

    public Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerActivas() => _repository.ObtenerActivas();
    public Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerTodas() => _repository.ObtenerTodas();
    public Task<ServiceResult<MonedaSelectDto>> ObtenerMonedaLocalAsync() => _repository.ObtenerMonedaLocalAsync();

    // Valida nombre, simbolo y regla ISO de exactamente tres caracteres visibles.
    private static ServiceResult<MonedaSelectDto>? ValidateMoneda(string nombre, string codigoIso, string simbolo)
    {
        return ServiceValidation.ValidateRequiredString<MonedaSelectDto>(nombre, "El nombre de la moneda") ??
            ServiceValidation.ValidateMaxLength<MonedaSelectDto>(nombre, 100, "El nombre de la moneda") ??
            ServiceValidation.ValidateRequiredString<MonedaSelectDto>(codigoIso, "El codigo ISO de la moneda") ??
            ServiceValidation.ValidateExactLength<MonedaSelectDto>(codigoIso, 3, "El codigo ISO de la moneda") ??
            ServiceValidation.ValidateRequiredString<MonedaSelectDto>(simbolo, "El simbolo") ??
            ServiceValidation.ValidateMaxLength<MonedaSelectDto>(simbolo, 10, "El simbolo");
    }
}

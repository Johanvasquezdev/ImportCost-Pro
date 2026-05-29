using Application.DTOs.Paises;
using Application.Interfaces;
using Application.Contracts;

namespace Application.Services;

// Coordina las validaciones de aplicacion para Pais antes de delegar la persistencia.
public class PaisService : IPaisService
{
    private readonly IPaisRepository _repository;

    public PaisService(IPaisRepository repository)
    {
        _repository = repository;
    }

    // Valida los datos de entrada y crea el pais en persistencia.
    public Task<ServiceResult<PaisSelectDto>> CrearAsync(PaisCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<PaisSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidatePais(dto.Nombre, dto.CodigoISO);
        return validation is not null ? Task.FromResult(validation) : _repository.CrearAsync(dto);
    }

    // Valida el identificador y los datos de entrada antes de actualizar el pais.
    public Task<ServiceResult<PaisSelectDto>> ActualizarAsync(PaisEditDto dto)
    {
        if (dto is null)
        {
            return Task.FromResult(ServiceResult<PaisSelectDto>.Fail("Los datos recibidos son requeridos."));
        }

        var validation = ServiceValidation.ValidateId<PaisSelectDto>(dto.Id, "pais") ??
            ServiceValidation.ValidateDto<PaisSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidatePais(dto.Nombre, dto.CodigoISO);
        return validation is not null ? Task.FromResult(validation) : _repository.ActualizarAsync(dto);
    }

    // Valida que el pais solicitado sea valido antes de eliminarlo.
    public Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "pais");
        return validation is not null ? Task.FromResult(validation) : _repository.EliminarAsync(id);
    }

    // Valida que el pais solicitado sea valido antes de consultarlo.
    public Task<ServiceResult<PaisSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<PaisSelectDto>(id, "pais");
        return validation is not null ? Task.FromResult(validation) : _repository.ObtenerPorIdAsync(id);
    }

    public Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerActivosAsync() => _repository.ObtenerActivosAsync();
    public Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerTodosAsync() => _repository.ObtenerTodosAsync();

    // Valida nombre y codigo ISO requeridos para mantener el catalogo de paises.
    private static ServiceResult<PaisSelectDto>? ValidatePais(string nombre, string codigoIso)
    {
        return ServiceValidation.ValidateRequiredString<PaisSelectDto>(nombre, "El nombre del pais") ??
            ServiceValidation.ValidateMaxLength<PaisSelectDto>(nombre, 100, "El nombre del pais") ??
            ServiceValidation.ValidateRequiredString<PaisSelectDto>(codigoIso, "El codigo ISO") ??
            ServiceValidation.ValidateLengthBetween<PaisSelectDto>(codigoIso, 2, 3, "El codigo ISO");
    }
}

using Application.DTOs.Importadores;
using Application.Interfaces;
using Application.Contracts;

namespace Application.Services;

// Coordina las validaciones de aplicacion para Importador antes de delegar la persistencia.
public class ImportadorService : IImportadorService
{
    private readonly IImportadorRepository _repository;

    public ImportadorService(IImportadorRepository repository)
    {
        _repository = repository;
    }

    // Valida los datos fiscales y de contacto antes de crear el importador.
    public Task<ServiceResult<ImportadorSelectDto>> CrearAsync(ImportadorCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<ImportadorSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateImportador(dto.Nombre, dto.RNC, dto.Telefono, dto.Email, dto.Direccion);
        return validation is not null ? Task.FromResult(validation) : _repository.CrearAsync(dto);
    }

    // Valida el identificador y los datos fiscales antes de actualizar el importador.
    public Task<ServiceResult<ImportadorSelectDto>> ActualizarAsync(ImportadorEditDto dto)
    {
        if (dto is null)
        {
            return Task.FromResult(ServiceResult<ImportadorSelectDto>.Fail("Los datos recibidos son requeridos."));
        }

        var validation = ServiceValidation.ValidateId<ImportadorSelectDto>(dto.Id, "importador") ??
            ServiceValidation.ValidateDto<ImportadorSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateImportador(dto.Nombre, dto.RNC, dto.Telefono, dto.Email, dto.Direccion);

        return validation is not null ? Task.FromResult(validation) : _repository.ActualizarAsync(dto);
    }

    // Valida que el importador solicitado sea valido antes de eliminarlo.
    public Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "importador");
        return validation is not null ? Task.FromResult(validation) : _repository.EliminarAsync(id);
    }

    // Valida que el importador solicitado sea valido antes de consultarlo.
    public Task<ServiceResult<ImportadorSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<ImportadorSelectDto>(id, "importador");
        return validation is not null ? Task.FromResult(validation) : _repository.ObtenerPorIdAsync(id);
    }

    public Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerActivosAsync() => _repository.ObtenerActivosAsync();
    public Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerTodosAsync() => _repository.ObtenerTodosAsync();

    // Valida los campos fiscales y de contacto del importador antes de persistirlos.
    private static ServiceResult<ImportadorSelectDto>? ValidateImportador(string nombre, string rnc, string? telefono, string? email, string? direccion)
    {
        return ServiceValidation.ValidateRequiredString<ImportadorSelectDto>(nombre, "El nombre del importador") ??
            ServiceValidation.ValidateMaxLength<ImportadorSelectDto>(nombre, 150, "El nombre del importador") ??
            ServiceValidation.ValidateRequiredString<ImportadorSelectDto>(rnc, "El RNC o identificacion fiscal") ??
            ServiceValidation.ValidateMaxLength<ImportadorSelectDto>(rnc, 20, "El RNC o identificacion fiscal") ??
            ServiceValidation.ValidateMaxLength<ImportadorSelectDto>(telefono, 20, "El telefono") ??
            ServiceValidation.ValidateMaxLength<ImportadorSelectDto>(email, 150, "El email") ??
            ServiceValidation.ValidateEmail<ImportadorSelectDto>(email, "El email") ??
            ServiceValidation.ValidateMaxLength<ImportadorSelectDto>(direccion, 200, "La direccion");
    }
}

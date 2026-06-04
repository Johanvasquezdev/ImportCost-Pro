using Application.Contracts;
using Application.DTOs.Importadores;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Application.Services;

// Coordina las reglas de negocio de importadores y delega la persistencia al repositorio.
public class ImportadorService : IImportadorService
{
    private readonly IImportadorRepository _repository;
    private readonly IPaisRepository _paisRepository;

    public ImportadorService(IImportadorRepository repository, IPaisRepository paisRepository)
    {
        _repository = repository;
        _paisRepository = paisRepository;
    }

    public async Task<ServiceResult<ImportadorSelectDto>> CrearAsync(ImportadorCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<ImportadorSelectDto>(dto) ??
            ValidateImportador(dto?.Nombre, dto?.RNC, dto?.Telefono, dto?.Email, dto?.Direccion);
        if (validation is not null)
        {
            return validation;
        }

        var rnc = dto!.RNC.Trim();
        if (await _repository.ExistsRncAsync(rnc))
        {
            return ServiceResult<ImportadorSelectDto>.Fail("Ya existe un importador registrado con este RNC.");
        }

        validation = await ValidatePaisAsync(dto.PaisId);
        if (validation is not null)
        {
            return validation;
        }

        var importador = new Importador
        {
            Nombre = dto.Nombre.Trim(),
            RNC = rnc,
            PaisId = dto.PaisId,
            Telefono = dto.Telefono,
            Email = dto.Email,
            Direccion = dto.Direccion,
            Activo = dto.Activo
        };

        await _repository.AddAsync(importador);
        await _repository.SaveChangesAsync();
        return ServiceResult<ImportadorSelectDto>.Ok(MapToDto(importador));
    }

    public async Task<ServiceResult<ImportadorSelectDto>> ActualizarAsync(ImportadorEditDto dto)
    {
        var validation = ServiceValidation.ValidateDto<ImportadorSelectDto>(dto) ??
            ServiceValidation.ValidateId<ImportadorSelectDto>(dto?.Id ?? 0, "importador") ??
            ValidateImportador(dto?.Nombre, dto?.RNC, dto?.Telefono, dto?.Email, dto?.Direccion);
        if (validation is not null)
        {
            return validation;
        }

        var importador = await _repository.GetByIdAsync(dto!.Id);
        if (importador is null)
        {
            return ServiceResult<ImportadorSelectDto>.Fail("Importador no encontrado.");
        }

        var rnc = dto.RNC.Trim();
        if (await _repository.ExistsRncAsync(rnc, dto.Id))
        {
            return ServiceResult<ImportadorSelectDto>.Fail("Ya existe un importador registrado con este RNC.");
        }

        validation = await ValidatePaisAsync(dto.PaisId);
        if (validation is not null)
        {
            return validation;
        }

        importador.Nombre = dto.Nombre.Trim();
        importador.RNC = rnc;
        importador.PaisId = dto.PaisId;
        importador.Telefono = dto.Telefono;
        importador.Email = dto.Email;
        importador.Direccion = dto.Direccion;
        importador.Activo = dto.Activo;

        _repository.Update(importador);
        await _repository.SaveChangesAsync();
        return ServiceResult<ImportadorSelectDto>.Ok(MapToDto(importador));
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "importador");
        if (validation is not null)
        {
            return validation;
        }

        var importador = await _repository.GetByIdAsync(id);
        if (importador is null)
        {
            return ServiceResult.Fail("Importador no encontrado.");
        }

        if (await _repository.HasOrdersAsync(id))
        {
            return ServiceResult.Fail("No se puede eliminar este importador porque tiene ordenes asociadas. Cambie su estado a inactivo.");
        }

        _repository.Remove(importador);
        await _repository.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<ImportadorSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<ImportadorSelectDto>(id, "importador");
        if (validation is not null)
        {
            return validation;
        }

        var importador = await _repository.GetByIdAsync(id);
        return importador is null
            ? ServiceResult<ImportadorSelectDto>.Fail("Importador no encontrado.")
            : ServiceResult<ImportadorSelectDto>.Ok(MapToDto(importador));
    }

    public async Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerActivosAsync() =>
        ServiceResult<IEnumerable<ImportadorSelectDto>>.Ok((await _repository.GetActiveAsync()).Select(MapToDto));

    public async Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerTodosAsync() =>
        ServiceResult<IEnumerable<ImportadorSelectDto>>.Ok((await _repository.GetAllAsync()).Select(MapToDto));

    private static ServiceResult<ImportadorSelectDto>? ValidateImportador(string? nombre, string? rnc, string? telefono, string? email, string? direccion) =>
        ServiceValidation.ValidateRequiredString<ImportadorSelectDto>(nombre, "El nombre del importador") ??
        ServiceValidation.ValidateMaxLength<ImportadorSelectDto>(nombre, 150, "El nombre del importador") ??
        ServiceValidation.ValidateRequiredString<ImportadorSelectDto>(rnc, "El RNC") ??
        ServiceValidation.ValidateLengthBetween<ImportadorSelectDto>(rnc, 9, 11, "El RNC") ??
        ServiceValidation.ValidateMaxLength<ImportadorSelectDto>(telefono, 20, "El telefono") ??
        ServiceValidation.ValidateMaxLength<ImportadorSelectDto>(email, 150, "El email") ??
        ServiceValidation.ValidateEmail<ImportadorSelectDto>(email, "El email") ??
        ServiceValidation.ValidateMaxLength<ImportadorSelectDto>(direccion, 250, "La direccion");

    private async Task<ServiceResult<ImportadorSelectDto>?> ValidatePaisAsync(int paisId)
    {
        var validation = ServiceValidation.ValidateId<ImportadorSelectDto>(paisId, "pais");
        if (validation is not null)
        {
            return validation;
        }

        var pais = await _paisRepository.GetByIdAsync(paisId);
        return pais is null || !pais.Activo
            ? ServiceResult<ImportadorSelectDto>.Fail("El pais seleccionado no existe o no esta activo.")
            : null;
    }

    private static ImportadorSelectDto MapToDto(Importador importador) => new()
    {
        Id = importador.Id,
        Nombre = importador.Nombre,
        RNC = importador.RNC,
        PaisId = importador.PaisId,
        PaisNombre = importador.Pais?.Nombre ?? string.Empty,
        Telefono = importador.Telefono,
        Email = importador.Email,
        Direccion = importador.Direccion,
        Activo = importador.Activo
    };

    public async Task<bool> TieneOrdenesAsociadasAsync(int id)
    {
        return await _repository.HasOrdersAsync(id);
    }
}

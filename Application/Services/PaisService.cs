using Application.Contracts;
using Application.DTOs.Paises;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Application.Services;

// Coordina las reglas de negocio del catalogo de paises y delega la persistencia al repositorio.
public class PaisService : IPaisService
{
    private readonly IPaisRepository _repository;

    public PaisService(IPaisRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServiceResult<PaisSelectDto>> CrearAsync(PaisCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<PaisSelectDto>(dto) ??
            ValidatePais(dto?.Nombre, dto?.CodigoISO);
        if (validation is not null)
        {
            return validation;
        }

        var codigoIso = dto!.CodigoISO.Trim().ToUpperInvariant();
        if (await _repository.ExistsCodigoIsoAsync(codigoIso))
        {
            return ServiceResult<PaisSelectDto>.Fail("Ya existe un pais registrado con este codigo ISO.");
        }

        var pais = new Pais { Nombre = dto.Nombre.Trim(), CodigoISO = codigoIso, Activo = dto.Activo };
        await _repository.AddAsync(pais);
        await _repository.SaveChangesAsync();

        return ServiceResult<PaisSelectDto>.Ok(MapToDto(pais));
    }

    public async Task<ServiceResult<PaisSelectDto>> ActualizarAsync(PaisEditDto dto)
    {
        var validation = ServiceValidation.ValidateDto<PaisSelectDto>(dto) ??
            ServiceValidation.ValidateId<PaisSelectDto>(dto?.Id ?? 0, "pais") ??
            ValidatePais(dto?.Nombre, dto?.CodigoISO);
        if (validation is not null)
        {
            return validation;
        }

        var pais = await _repository.GetByIdAsync(dto!.Id);
        if (pais is null)
        {
            return ServiceResult<PaisSelectDto>.Fail("Pais no encontrado.");
        }

        var codigoIso = dto.CodigoISO.Trim().ToUpperInvariant();
        if (await _repository.ExistsCodigoIsoAsync(codigoIso, dto.Id))
        {
            return ServiceResult<PaisSelectDto>.Fail("Ya existe un pais registrado con este codigo ISO.");
        }

        pais.Nombre = dto.Nombre.Trim();
        pais.CodigoISO = codigoIso;
        pais.Activo = dto.Activo;
        _repository.Update(pais);
        await _repository.SaveChangesAsync();

        return ServiceResult<PaisSelectDto>.Ok(MapToDto(pais));
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "pais");
        if (validation is not null)
        {
            return validation;
        }

        var pais = await _repository.GetByIdAsync(id);
        if (pais is null)
        {
            return ServiceResult.Fail("Pais no encontrado.");
        }

        if (await _repository.IsInUseAsync(id))
        {
            return ServiceResult.Fail("No se puede eliminar este pais porque esta siendo utilizado por otros modulos. Cambie su estado a inactivo.");
        }

        _repository.Remove(pais);
        await _repository.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<PaisSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<PaisSelectDto>(id, "pais");
        if (validation is not null)
        {
            return validation;
        }

        var pais = await _repository.GetByIdAsync(id);
        return pais is null
            ? ServiceResult<PaisSelectDto>.Fail("Pais no encontrado.")
            : ServiceResult<PaisSelectDto>.Ok(MapToDto(pais));
    }

    public async Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerActivosAsync() =>
        ServiceResult<IEnumerable<PaisSelectDto>>.Ok((await _repository.GetActiveAsync()).Select(MapToDto));

    public async Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerTodosAsync() =>
        ServiceResult<IEnumerable<PaisSelectDto>>.Ok((await _repository.GetAllAsync()).Select(MapToDto));

    private static ServiceResult<PaisSelectDto>? ValidatePais(string? nombre, string? codigoIso) =>
        ServiceValidation.ValidateRequiredString<PaisSelectDto>(nombre, "El nombre del pais") ??
        ServiceValidation.ValidateMaxLength<PaisSelectDto>(nombre, 100, "El nombre del pais") ??
        ServiceValidation.ValidateRequiredString<PaisSelectDto>(codigoIso, "El codigo ISO") ??
        ServiceValidation.ValidateLengthBetween<PaisSelectDto>(codigoIso, 2, 3, "El codigo ISO");

    private static PaisSelectDto MapToDto(Pais pais) => new()
    {
        Id = pais.Id,
        Nombre = pais.Nombre,
        CodigoISO = pais.CodigoISO,
        Activo = pais.Activo
    };

    public async Task<bool> TieneOrdenesAsociadasAsync(int id)
    {
        return await _repository.IsInUseAsync(id);
    }
}

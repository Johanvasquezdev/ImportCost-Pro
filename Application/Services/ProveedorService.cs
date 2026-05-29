using Application.DTOs.Proveedores;
using Application.Interfaces;
using Application.Contracts;

namespace Application.Services;

// Coordina las validaciones de aplicacion para Proveedor antes de delegar la persistencia.
public class ProveedorService : IProveedorService
{
    private readonly IProveedorRepository _repository;

    public ProveedorService(IProveedorRepository repository)
    {
        _repository = repository;
    }

    // Valida pais, moneda y datos de contacto antes de crear el proveedor.
    public Task<ServiceResult<ProveedorSelectDto>> CrearAsync(ProveedorCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<ProveedorSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateRelaciones(dto.PaisId, dto.MonedaId);
        return validation is not null ? Task.FromResult(validation) : _repository.CrearAsync(dto);
    }

    // Valida el identificador, pais, moneda y datos de contacto antes de actualizar el proveedor.
    public Task<ServiceResult<ProveedorSelectDto>> ActualizarAsync(ProveedorEditDto dto)
    {
        if (dto is null)
        {
            return Task.FromResult(ServiceResult<ProveedorSelectDto>.Fail("Los datos recibidos son requeridos."));
        }

        var validation = ServiceValidation.ValidateId<ProveedorSelectDto>(dto.Id, "proveedor") ??
            ServiceValidation.ValidateDto<ProveedorSelectDto>(dto);
        if (validation is not null)
        {
            return Task.FromResult(validation);
        }

        validation = ValidateRelaciones(dto.PaisId, dto.MonedaId);
        return validation is not null ? Task.FromResult(validation) : _repository.ActualizarAsync(dto);
    }

    // Valida que el proveedor solicitado sea valido antes de eliminarlo.
    public Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "proveedor");
        return validation is not null ? Task.FromResult(validation) : _repository.EliminarAsync(id);
    }

    // Valida que el proveedor solicitado sea valido antes de consultarlo.
    public Task<ServiceResult<ProveedorSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<ProveedorSelectDto>(id, "proveedor");
        return validation is not null ? Task.FromResult(validation) : _repository.ObtenerPorIdAsync(id);
    }

    public Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerActivosAsync() => _repository.ObtenerActivosAsync();
    public Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerTodosAsync() => _repository.ObtenerTodosAsync();

    // Valida las relaciones requeridas para crear o actualizar proveedores.
    private static ServiceResult<ProveedorSelectDto>? ValidateRelaciones(int paisId, int monedaId)
    {
        return ServiceValidation.ValidateId<ProveedorSelectDto>(paisId, "pais de origen") ??
            ServiceValidation.ValidateId<ProveedorSelectDto>(monedaId, "moneda principal");
    }
}

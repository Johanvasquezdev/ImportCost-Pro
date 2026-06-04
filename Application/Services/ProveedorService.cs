using Application.Contracts;
using Application.DTOs.Proveedores;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Application.Services;

// Coordina las reglas de negocio de proveedores y delega la persistencia al repositorio.
public class ProveedorService : IProveedorService
{
    private readonly IProveedorRepository _repository;
    private readonly IPaisRepository _paisRepository;
    private readonly IMonedaRepository _monedaRepository;

    public ProveedorService(IProveedorRepository repository, IPaisRepository paisRepository, IMonedaRepository monedaRepository)
    {
        _repository = repository;
        _paisRepository = paisRepository;
        _monedaRepository = monedaRepository;
    }

    public async Task<ServiceResult<ProveedorSelectDto>> CrearAsync(ProveedorCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<ProveedorSelectDto>(dto) ??
            ValidateProveedor(dto?.Nombre, dto?.PaisId ?? 0, dto?.MonedaId ?? 0, dto?.Contacto, dto?.Email, dto?.Telefono);
        if (validation is not null)
        {
            return validation;
        }

        validation = await ValidateRelationsAsync(dto!.PaisId, dto.MonedaId);
        if (validation is not null)
        {
            return validation;
        }

        var proveedor = new Proveedor
        {
            Nombre = dto.Nombre.Trim(),
            PaisId = dto.PaisId,
            MonedaId = dto.MonedaId,
            Contacto = dto.Contacto,
            Email = dto.Email,
            Telefono = dto.Telefono,
            Activo = dto.Activo
        };

        await _repository.AddAsync(proveedor);
        await _repository.SaveChangesAsync();
        proveedor = await _repository.GetByIdAsync(proveedor.Id) ?? proveedor;

        return ServiceResult<ProveedorSelectDto>.Ok(MapToDto(proveedor));
    }

    public async Task<ServiceResult<ProveedorSelectDto>> ActualizarAsync(ProveedorEditDto dto)
    {
        var validation = ServiceValidation.ValidateDto<ProveedorSelectDto>(dto) ??
            ServiceValidation.ValidateId<ProveedorSelectDto>(dto?.Id ?? 0, "proveedor") ??
            ValidateProveedor(dto?.Nombre, dto?.PaisId ?? 0, dto?.MonedaId ?? 0, dto?.Contacto, dto?.Email, dto?.Telefono);
        if (validation is not null)
        {
            return validation;
        }

        var proveedor = await _repository.GetByIdAsync(dto!.Id);
        if (proveedor is null)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("Proveedor no encontrado.");
        }

        var tieneOrdenes = await _repository.HasOrdersAsync(dto.Id);
        if (tieneOrdenes && dto.PaisId != proveedor.PaisId)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("No se puede cambiar el pais de un proveedor que ya tiene ordenes asociadas.");
        }

        if (tieneOrdenes && dto.MonedaId != proveedor.MonedaId)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("No se puede cambiar la moneda de un proveedor que ya tiene ordenes asociadas.");
        }

        validation = await ValidateRelationsAsync(dto.PaisId, dto.MonedaId);
        if (validation is not null)
        {
            return validation;
        }

        proveedor.Nombre = dto.Nombre.Trim();
        proveedor.PaisId = dto.PaisId;
        proveedor.MonedaId = dto.MonedaId;
        proveedor.Contacto = dto.Contacto;
        proveedor.Email = dto.Email;
        proveedor.Telefono = dto.Telefono;
        proveedor.Activo = dto.Activo;

        _repository.Update(proveedor);
        await _repository.SaveChangesAsync();
        proveedor = await _repository.GetByIdAsync(proveedor.Id) ?? proveedor;

        return ServiceResult<ProveedorSelectDto>.Ok(MapToDto(proveedor));
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "proveedor");
        if (validation is not null)
        {
            return validation;
        }

        var proveedor = await _repository.GetByIdAsync(id);
        if (proveedor is null)
        {
            return ServiceResult.Fail("Proveedor no encontrado.");
        }

        if (await _repository.HasOrdersAsync(id))
        {
            return ServiceResult.Fail("No se puede eliminar este proveedor porque tiene ordenes asociadas. Cambie su estado a inactivo.");
        }

        _repository.Remove(proveedor);
        await _repository.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<ProveedorSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<ProveedorSelectDto>(id, "proveedor");
        if (validation is not null)
        {
            return validation;
        }

        var proveedor = await _repository.GetByIdAsync(id);
        return proveedor is null
            ? ServiceResult<ProveedorSelectDto>.Fail("Proveedor no encontrado.")
            : ServiceResult<ProveedorSelectDto>.Ok(MapToDto(proveedor));
    }

    public async Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerActivosAsync() =>
        ServiceResult<IEnumerable<ProveedorSelectDto>>.Ok((await _repository.GetActiveAsync()).Select(MapToDto));

    public async Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerTodosAsync() =>
        ServiceResult<IEnumerable<ProveedorSelectDto>>.Ok((await _repository.GetAllAsync()).Select(MapToDto));

    private async Task<ServiceResult<ProveedorSelectDto>?> ValidateRelationsAsync(int paisId, int monedaId)
    {
        var pais = await _paisRepository.GetByIdAsync(paisId);
        if (pais is null || !pais.Activo)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("El pais seleccionado no existe o no esta activo.");
        }

        var moneda = await _monedaRepository.GetByIdAsync(monedaId);
        if (moneda is null || !moneda.Activa)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("La moneda seleccionada no existe o no esta activa.");
        }

        return null;
    }

    private static ServiceResult<ProveedorSelectDto>? ValidateProveedor(string? nombre, int paisId, int monedaId, string? contacto, string? email, string? telefono) =>
        ServiceValidation.ValidateRequiredString<ProveedorSelectDto>(nombre, "El nombre del proveedor") ??
        ServiceValidation.ValidateMaxLength<ProveedorSelectDto>(nombre, 150, "El nombre del proveedor") ??
        ServiceValidation.ValidateId<ProveedorSelectDto>(paisId, "pais de origen") ??
        ServiceValidation.ValidateId<ProveedorSelectDto>(monedaId, "moneda principal") ??
        ServiceValidation.ValidateMaxLength<ProveedorSelectDto>(contacto, 100, "El contacto") ??
        ServiceValidation.ValidateMaxLength<ProveedorSelectDto>(email, 150, "El email") ??
        ServiceValidation.ValidateEmail<ProveedorSelectDto>(email, "El email") ??
        ServiceValidation.ValidateMaxLength<ProveedorSelectDto>(telefono, 20, "El telefono");

    private static ProveedorSelectDto MapToDto(Proveedor proveedor) => new()
    {
        Id = proveedor.Id,
        Nombre = proveedor.Nombre,
        PaisId = proveedor.PaisId,
        PaisNombre = proveedor.Pais?.Nombre ?? string.Empty,
        MonedaId = proveedor.MonedaId,
        MonedaNombre = proveedor.Moneda?.Nombre ?? string.Empty,
        Contacto = proveedor.Contacto,
        Email = proveedor.Email,
        Telefono = proveedor.Telefono,
        Activo = proveedor.Activo
    };

    public async Task<bool> TieneOrdenesAsociadasAsync(int id)
    {
        return await _repository.HasOrdersAsync(id);
    }
}

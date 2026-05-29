using Application.Common;
using Persistence.Common;
using Application.DTOs.Proveedores;
using Microsoft.EntityFrameworkCore;
using Persistence.Interfaces;
using Persistence.Entities;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar Proveedor y coordinar su persistencia.
public class ProveedorApplicationRepository : Application.Contracts.Persistence.IProveedorRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public ProveedorApplicationRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Crea un nuevo registro despues de validar duplicados y reglas del negocio.
    public async Task<ServiceResult<ProveedorSelectDto>> CrearAsync(ProveedorCreateDto dto)
    {
        var pais = await _unitOfWork.Paises.Query(true).FirstOrDefaultAsync(p => p.Id == dto.PaisId);
        if (pais is null || !pais.Activo)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("El país de origen seleccionado no está activo.");
        }

        var moneda = await _unitOfWork.Monedas.Query(true).FirstOrDefaultAsync(m => m.Id == dto.MonedaId);
        if (moneda is null || !moneda.Activa)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("La moneda principal seleccionada no está activa.");
        }

        var proveedor = new Proveedor
        {
            Nombre = dto.Nombre,
            PaisId = dto.PaisId,
            MonedaId = dto.MonedaId,
            Contacto = dto.Contacto,
            Email = dto.Email,
            Telefono = dto.Telefono,
            Activo = dto.Activo
        };

        await _unitOfWork.Proveedores.AddAsync(proveedor);
        await _unitOfWork.SaveChangesAsync();

        var proveedorConPais = await _unitOfWork.Proveedores.Query(true)
            .Include(p => p.Pais)
            .FirstAsync(p => p.Id == proveedor.Id);

        return ServiceResult<ProveedorSelectDto>.Ok(MapToSelectDto(proveedorConPais));
    }

    // Actualiza un registro existente cuidando las reglas que protegen datos historicos.
    public async Task<ServiceResult<ProveedorSelectDto>> ActualizarAsync(ProveedorEditDto dto)
    {
        var proveedor = await _unitOfWork.Proveedores.Query(true).FirstOrDefaultAsync(p => p.Id == dto.Id);
        if (proveedor is null)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("Proveedor no encontrado.");
        }

        var tieneOrdenes = await _unitOfWork.OrdenesImportacion.Query(true).AnyAsync(o => o.ProveedorId == dto.Id);

        if (tieneOrdenes && dto.PaisId != proveedor.PaisId)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("No se puede cambiar el país de un proveedor que ya tiene órdenes asociadas.");
        }

        if (tieneOrdenes && dto.MonedaId != proveedor.MonedaId)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("No se puede cambiar la moneda de un proveedor que ya tiene órdenes asociadas.");
        }

        if (!tieneOrdenes)
        {
            var pais = await _unitOfWork.Paises.Query(true).FirstOrDefaultAsync(p => p.Id == dto.PaisId);
            if (pais is null || !pais.Activo)
            {
                return ServiceResult<ProveedorSelectDto>.Fail("El país de origen seleccionado no está activo.");
            }

            var moneda = await _unitOfWork.Monedas.Query(true).FirstOrDefaultAsync(m => m.Id == dto.MonedaId);
            if (moneda is null || !moneda.Activa)
            {
                return ServiceResult<ProveedorSelectDto>.Fail("La moneda principal seleccionada no está activa.");
            }
        }

        proveedor.Nombre = dto.Nombre;
        proveedor.PaisId = dto.PaisId;
        proveedor.MonedaId = dto.MonedaId;
        proveedor.Contacto = dto.Contacto;
        proveedor.Email = dto.Email;
        proveedor.Telefono = dto.Telefono;
        proveedor.Activo = dto.Activo;

        await _unitOfWork.SaveChangesAsync();

        var proveedorConPais = await _unitOfWork.Proveedores.Query(true)
            .Include(p => p.Pais)
            .FirstAsync(p => p.Id == proveedor.Id);

        return ServiceResult<ProveedorSelectDto>.Ok(MapToSelectDto(proveedorConPais));
    }

    // Desactiva el registro mediante soft delete cuando no tiene dependencias bloqueantes.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var proveedor = await _unitOfWork.Proveedores.Query(true).FirstOrDefaultAsync(p => p.Id == id);
        if (proveedor is null)
        {
            return ServiceResult.Fail("Proveedor no encontrado.");
        }

        var tieneOrdenes = await _unitOfWork.OrdenesImportacion.Query(true).AnyAsync(o => o.ProveedorId == id);
        if (tieneOrdenes)
        {
            return ServiceResult.Fail("No se puede eliminar este proveedor porque tiene órdenes de importación asociadas.");
        }

        _unitOfWork.Proveedores.Remove(proveedor);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Busca un registro por su identificador y lo devuelve como DTO para la capa web.
    public async Task<ServiceResult<ProveedorSelectDto>> ObtenerPorIdAsync(int id)
    {
        var proveedor = await _unitOfWork.Proveedores.Query(true)
            .Include(p => p.Pais)
            .Include(p => p.Moneda)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (proveedor is null)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("Proveedor no encontrado.");
        }

        return ServiceResult<ProveedorSelectDto>.Ok(MapToSelectDto(proveedor));
    }

    // Devuelve solo los registros activos que pueden usarse en nuevas operaciones.
    public async Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerActivosAsync()
    {
        var proveedores = await _unitOfWork.Proveedores.Query(true)
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .Select(p => new ProveedorSelectDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                PaisNombre = p.Pais != null ? p.Pais.Nombre : string.Empty
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<ProveedorSelectDto>>.Ok(proveedores);
    }

    // Devuelve todos los registros para consultas administrativas, incluyendo estados no activos cuando aplica.
    public async Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerTodosAsync()
    {
        var proveedores = await _unitOfWork.Proveedores.Query(true)
            .Include(p => p.Pais)
            .Include(p => p.Moneda)
            .OrderBy(p => p.Nombre)
            .Select(p => new ProveedorSelectDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                PaisNombre = p.Pais != null ? p.Pais.Nombre : string.Empty
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<ProveedorSelectDto>>.Ok(proveedores);
    }

    // Convierte la entidad del dominio al DTO que se entrega a la capa web.
    private static ProveedorSelectDto MapToSelectDto(Proveedor proveedor)
    {
        return new ProveedorSelectDto
        {
            Id = proveedor.Id,
            Nombre = proveedor.Nombre,
            PaisNombre = proveedor.Pais?.Nombre ?? string.Empty
        };
    }
}

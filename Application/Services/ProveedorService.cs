using Application.Common;
using Application.contracts;
using Application.DTOs.Proveedores;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;

namespace Application.Services;

// Define la clase ProveedorService y agrupa su comportamiento principal.
public class ProveedorService : IProveedorService
{
    private readonly AppDbContext _context;

    public ProveedorService(AppDbContext context)
    {
        _context = context;
    }

    // Ejecuta la operacion CrearAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<ProveedorSelectDto>> CrearAsync(ProveedorCreateDto dto)
    {
        var pais = await _context.Paises.FirstOrDefaultAsync(p => p.Id == dto.PaisId);
        if (pais is null || !pais.Activo)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("El país de origen seleccionado no está activo.");
        }

        var moneda = await _context.Monedas.FirstOrDefaultAsync(m => m.Id == dto.MonedaId);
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

        _context.Proveedores.Add(proveedor);
        await _context.SaveChangesAsync();

        var proveedorConPais = await _context.Proveedores
            .Include(p => p.Pais)
            .FirstAsync(p => p.Id == proveedor.Id);

        return ServiceResult<ProveedorSelectDto>.Ok(MapToSelectDto(proveedorConPais));
    }

    // Ejecuta la operacion ActualizarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<ProveedorSelectDto>> ActualizarAsync(ProveedorEditDto dto)
    {
        var proveedor = await _context.Proveedores.FirstOrDefaultAsync(p => p.Id == dto.Id);
        if (proveedor is null)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("Proveedor no encontrado.");
        }

        var tieneOrdenes = await _context.OrdenesImportacion.AnyAsync(o => o.ProveedorId == dto.Id);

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
            var pais = await _context.Paises.FirstOrDefaultAsync(p => p.Id == dto.PaisId);
            if (pais is null || !pais.Activo)
            {
                return ServiceResult<ProveedorSelectDto>.Fail("El país de origen seleccionado no está activo.");
            }

            var moneda = await _context.Monedas.FirstOrDefaultAsync(m => m.Id == dto.MonedaId);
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

        await _context.SaveChangesAsync();

        var proveedorConPais = await _context.Proveedores
            .Include(p => p.Pais)
            .FirstAsync(p => p.Id == proveedor.Id);

        return ServiceResult<ProveedorSelectDto>.Ok(MapToSelectDto(proveedorConPais));
    }

    // Ejecuta la operacion EliminarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var proveedor = await _context.Proveedores.FirstOrDefaultAsync(p => p.Id == id);
        if (proveedor is null)
        {
            return ServiceResult.Fail("Proveedor no encontrado.");
        }

        var tieneOrdenes = await _context.OrdenesImportacion.AnyAsync(o => o.ProveedorId == id);
        if (tieneOrdenes)
        {
            return ServiceResult.Fail("No se puede eliminar este proveedor porque tiene órdenes de importación asociadas.");
        }

        _context.Proveedores.Remove(proveedor);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Ejecuta la operacion ObtenerPorIdAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<ProveedorSelectDto>> ObtenerPorIdAsync(int id)
    {
        var proveedor = await _context.Proveedores
            .Include(p => p.Pais)
            .Include(p => p.Moneda)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (proveedor is null)
        {
            return ServiceResult<ProveedorSelectDto>.Fail("Proveedor no encontrado.");
        }

        return ServiceResult<ProveedorSelectDto>.Ok(MapToSelectDto(proveedor));
    }

    // Ejecuta la operacion ObtenerActivosAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerActivosAsync()
    {
        var proveedores = await _context.Proveedores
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

    // Ejecuta la operacion ObtenerTodosAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<ProveedorSelectDto>>> ObtenerTodosAsync()
    {
        var proveedores = await _context.Proveedores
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

    // Ejecuta la operacion MapToSelectDto y devuelve el resultado correspondiente.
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

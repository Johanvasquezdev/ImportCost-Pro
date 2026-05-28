using Application.Common;
using Application.contracts;
using Application.DTOs.Paises;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;

namespace Application.Services;

// Define la clase PaisService y agrupa su comportamiento principal.
public class PaisService : IPaisService
{
    private readonly AppDbContext _context;

    public PaisService(AppDbContext context)
    {
        _context = context;
    }

    // Ejecuta la operacion CrearAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<PaisSelectDto>> CrearAsync(PaisCreateDto dto)
    {
        var codigoISO = dto.CodigoISO.Trim().ToUpper();

        var existe = await _context.Paises.AnyAsync(p => p.CodigoISO == codigoISO);
        if (existe)
        {
            return ServiceResult<PaisSelectDto>.Fail("Ya existe un país registrado con este código ISO.");
        }

        var pais = new Pais
        {
            Nombre = dto.Nombre,
            CodigoISO = codigoISO,
            Activo = dto.Activo
        };

        _context.Paises.Add(pais);
        await _context.SaveChangesAsync();

        return ServiceResult<PaisSelectDto>.Ok(MapToSelectDto(pais));
    }

    // Ejecuta la operacion ActualizarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<PaisSelectDto>> ActualizarAsync(PaisEditDto dto)
    {
        var pais = await _context.Paises.FirstOrDefaultAsync(p => p.Id == dto.Id);
        if (pais is null)
        {
            return ServiceResult<PaisSelectDto>.Fail("País no encontrado.");
        }

        var codigoISO = dto.CodigoISO.Trim().ToUpper();
        var existe = await _context.Paises.AnyAsync(p => p.Id != dto.Id && p.CodigoISO == codigoISO);
        if (existe)
        {
            return ServiceResult<PaisSelectDto>.Fail("Ya existe un país registrado con este código ISO.");
        }

        pais.Nombre = dto.Nombre;
        pais.CodigoISO = codigoISO;
        pais.Activo = dto.Activo;

        await _context.SaveChangesAsync();

        return ServiceResult<PaisSelectDto>.Ok(MapToSelectDto(pais));
    }

    // Ejecuta la operacion EliminarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var pais = await _context.Paises.FirstOrDefaultAsync(p => p.Id == id);
        if (pais is null)
        {
            return ServiceResult.Fail("País no encontrado.");
        }

        var tieneProveedores = await _context.Proveedores.AnyAsync(p => p.PaisId == id);
        bool tieneImportadores;
        try
        {
            tieneImportadores = await _context.Importadores.AnyAsync(i => EF.Property<int>(i, "PaisId") == id);
        }
        catch (InvalidOperationException)
        {
            return ServiceResult.Fail("No se puede validar la relación de país con importadores porque la propiedad PaisId no está configurada en el modelo.");
        }
        var tieneProductos = await _context.Productos.AnyAsync(p => p.PaisId == id);
        var tieneOrdenes = await _context.OrdenesImportacion.AnyAsync(o => o.PaisOrigenId == id);

        if (tieneProveedores || tieneImportadores || tieneProductos || tieneOrdenes)
        {
            return ServiceResult.Fail("No se puede eliminar este país porque está asociado a otros registros del sistema.");
        }

        _context.Paises.Remove(pais);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Ejecuta la operacion ObtenerPorIdAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<PaisSelectDto>> ObtenerPorIdAsync(int id)
    {
        var pais = await _context.Paises.FirstOrDefaultAsync(p => p.Id == id);
        if (pais is null)
        {
            return ServiceResult<PaisSelectDto>.Fail("País no encontrado.");
        }

        return ServiceResult<PaisSelectDto>.Ok(MapToSelectDto(pais));
    }

    // Ejecuta la operacion ObtenerActivosAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerActivosAsync()
    {
        var paises = await _context.Paises
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .Select(p => new PaisSelectDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                CodigoISO = p.CodigoISO,
                Activo = p.Activo
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<PaisSelectDto>>.Ok(paises);
    }

    // Ejecuta la operacion ObtenerTodosAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<PaisSelectDto>>> ObtenerTodosAsync()
    {
        var paises = await _context.Paises
            .OrderBy(p => p.Nombre)
            .Select(p => new PaisSelectDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                CodigoISO = p.CodigoISO,
                Activo = p.Activo
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<PaisSelectDto>>.Ok(paises);
    }

    // Ejecuta la operacion MapToSelectDto y devuelve el resultado correspondiente.
    private static PaisSelectDto MapToSelectDto(Pais pais)
    {
        return new PaisSelectDto
        {
            Id = pais.Id,
            Nombre = pais.Nombre,
            CodigoISO = pais.CodigoISO,
            Activo = pais.Activo
        };
    }
}

using Application.Common;
using Application.contracts;
using Application.DTOs.Importadores;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;

namespace Application.Services;

// Define la clase ImportadorService y agrupa su comportamiento principal.
public class ImportadorService : IImportadorService
{
    private readonly AppDbContext _context;

    public ImportadorService(AppDbContext context)
    {
        _context = context;
    }

    // Ejecuta la operacion CrearAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<ImportadorSelectDto>> CrearAsync(ImportadorCreateDto dto)
    {
        var rnc = dto.RNC.Trim();

        var existe = await _context.Importadores.AnyAsync(i => i.RNC == rnc);
        if (existe)
        {
            return ServiceResult<ImportadorSelectDto>.Fail("Ya existe un importador registrado con este RNC o identificación fiscal.");
        }

        var importador = new Importador
        {
            Nombre = dto.Nombre,
            RNC = rnc,
            Telefono = dto.Telefono,
            Email = dto.Email,
            Direccion = dto.Direccion,
            Activo = dto.Activo
        };

        _context.Importadores.Add(importador);
        await _context.SaveChangesAsync();

        return ServiceResult<ImportadorSelectDto>.Ok(MapToSelectDto(importador));
    }

    // Ejecuta la operacion ActualizarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<ImportadorSelectDto>> ActualizarAsync(ImportadorEditDto dto)
    {
        var importador = await _context.Importadores.FirstOrDefaultAsync(i => i.Id == dto.Id);
        if (importador is null)
        {
            return ServiceResult<ImportadorSelectDto>.Fail("Importador no encontrado.");
        }

        var rnc = dto.RNC.Trim();
        var existe = await _context.Importadores.AnyAsync(i => i.Id != dto.Id && i.RNC == rnc);
        if (existe)
        {
            return ServiceResult<ImportadorSelectDto>.Fail("Ya existe un importador registrado con este RNC o identificación fiscal.");
        }

        importador.Nombre = dto.Nombre;
        importador.RNC = rnc;
        importador.Telefono = dto.Telefono;
        importador.Email = dto.Email;
        importador.Direccion = dto.Direccion;
        importador.Activo = dto.Activo;

        await _context.SaveChangesAsync();

        return ServiceResult<ImportadorSelectDto>.Ok(MapToSelectDto(importador));
    }

    // Ejecuta la operacion EliminarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var importador = await _context.Importadores.FirstOrDefaultAsync(i => i.Id == id);
        if (importador is null)
        {
            return ServiceResult.Fail("Importador no encontrado.");
        }

        var tieneOrdenes = await _context.OrdenesImportacion.AnyAsync(o => o.ImportadorId == id);
        if (tieneOrdenes)
        {
            return ServiceResult.Fail("No se puede eliminar este importador porque tiene órdenes de importación asociadas.");
        }

        _context.Importadores.Remove(importador);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Ejecuta la operacion ObtenerPorIdAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<ImportadorSelectDto>> ObtenerPorIdAsync(int id)
    {
        var importador = await _context.Importadores.FirstOrDefaultAsync(i => i.Id == id);
        if (importador is null)
        {
            return ServiceResult<ImportadorSelectDto>.Fail("Importador no encontrado.");
        }

        return ServiceResult<ImportadorSelectDto>.Ok(MapToSelectDto(importador));
    }

    // Ejecuta la operacion ObtenerActivosAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerActivosAsync()
    {
        var importadores = await _context.Importadores
            .Where(i => i.Activo)
            .OrderBy(i => i.Nombre)
            .Select(i => new ImportadorSelectDto
            {
                Id = i.Id,
                Nombre = i.Nombre,
                RNC = i.RNC
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<ImportadorSelectDto>>.Ok(importadores);
    }

    // Ejecuta la operacion ObtenerTodosAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<ImportadorSelectDto>>> ObtenerTodosAsync()
    {
        var importadores = await _context.Importadores
            .OrderBy(i => i.Nombre)
            .Select(i => new ImportadorSelectDto
            {
                Id = i.Id,
                Nombre = i.Nombre,
                RNC = i.RNC
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<ImportadorSelectDto>>.Ok(importadores);
    }

    // Ejecuta la operacion MapToSelectDto y devuelve el resultado correspondiente.
    private static ImportadorSelectDto MapToSelectDto(Importador importador)
    {
        return new ImportadorSelectDto
        {
            Id = importador.Id,
            Nombre = importador.Nombre,
            RNC = importador.RNC
        };
    }
}

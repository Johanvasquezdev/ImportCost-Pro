using Application.Common;
using Application.contracts;
using Application.DTOs.CategoriasArancelarias;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;

namespace Application.Services;

// Define la clase CategoriaArancelariaService y agrupa su comportamiento principal.
public class CategoriaArancelariaService : ICategoriaArancelariaService
{
    private readonly AppDbContext _context;

    public CategoriaArancelariaService(AppDbContext context)
    {
        _context = context;
    }

    // Ejecuta la operacion CrearAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<CategoriaArancelariaSelectDto>> CrearAsync(CategoriaArancelariaCreateDto dto)
    {
        var categoria = new CategoriaArancelaria
        {
            Nombre = dto.Nombre,
            Codigo = dto.Codigo,
            PorcentajeArancel = dto.PorcentajeArancel,
            AplicaITBIS = dto.AplicaITBIS,
            PorcentajeITBIS = dto.PorcentajeITBIS,
            AplicaImpuestoSelectivo = dto.AplicaImpuestoSelectivo,
            PorcentajeImpuestoSelectivo = dto.PorcentajeImpuestoSelectivo,
            Activa = dto.Activa
        };

        _context.CategoriasArancelarias.Add(categoria);
        await _context.SaveChangesAsync();

        return ServiceResult<CategoriaArancelariaSelectDto>.Ok(MapToSelectDto(categoria));
    }

    // Ejecuta la operacion ActualizarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<CategoriaArancelariaSelectDto>> ActualizarAsync(CategoriaArancelariaEditDto dto)
    {
        var categoria = await _context.CategoriasArancelarias.FirstOrDefaultAsync(c => c.Id == dto.Id);
        if (categoria is null)
        {
            return ServiceResult<CategoriaArancelariaSelectDto>.Fail("Categoría arancelaria no encontrada.");
        }

        var estaEnUso = await _context.Productos.AnyAsync(p => p.CategoriaArancelariaId == dto.Id);

        var cambioFiscal =
            categoria.PorcentajeArancel != dto.PorcentajeArancel ||
            categoria.AplicaITBIS != dto.AplicaITBIS ||
            categoria.PorcentajeITBIS != dto.PorcentajeITBIS ||
            categoria.AplicaImpuestoSelectivo != dto.AplicaImpuestoSelectivo ||
            categoria.PorcentajeImpuestoSelectivo != dto.PorcentajeImpuestoSelectivo;

        if (estaEnUso && cambioFiscal)
        {
            return ServiceResult<CategoriaArancelariaSelectDto>.Fail("No se pueden modificar los campos fiscales de una categoría que está siendo utilizada por productos.");
        }

        categoria.Nombre = dto.Nombre;
        categoria.Codigo = dto.Codigo;
        categoria.Activa = dto.Activa;

        if (!estaEnUso)
        {
            categoria.PorcentajeArancel = dto.PorcentajeArancel;
            categoria.AplicaITBIS = dto.AplicaITBIS;
            categoria.PorcentajeITBIS = dto.PorcentajeITBIS;
            categoria.AplicaImpuestoSelectivo = dto.AplicaImpuestoSelectivo;
            categoria.PorcentajeImpuestoSelectivo = dto.PorcentajeImpuestoSelectivo;
        }

        await _context.SaveChangesAsync();

        return ServiceResult<CategoriaArancelariaSelectDto>.Ok(MapToSelectDto(categoria));
    }

    // Ejecuta la operacion EliminarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var categoria = await _context.CategoriasArancelarias.FirstOrDefaultAsync(c => c.Id == id);
        if (categoria is null)
        {
            return ServiceResult.Fail("Categoría arancelaria no encontrada.");
        }

        var tieneProductos = await _context.Productos.AnyAsync(p => p.CategoriaArancelariaId == id);
        if (tieneProductos)
        {
            return ServiceResult.Fail("No se puede eliminar esta categoría porque está asociada a productos.");
        }

        _context.CategoriasArancelarias.Remove(categoria);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Ejecuta la operacion ObtenerPorIdAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<CategoriaArancelariaSelectDto>> ObtenerPorIdAsync(int id)
    {
        var categoria = await _context.CategoriasArancelarias.FirstOrDefaultAsync(c => c.Id == id);
        if (categoria is null)
        {
            return ServiceResult<CategoriaArancelariaSelectDto>.Fail("Categoría arancelaria no encontrada.");
        }

        return ServiceResult<CategoriaArancelariaSelectDto>.Ok(MapToSelectDto(categoria));
    }

    // Ejecuta la operacion ObtenerActivasAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerActivasAsync()
    {
        var categorias = await _context.CategoriasArancelarias
            .Where(c => c.Activa)
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaArancelariaSelectDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Codigo = c.Codigo,
                PorcentajeArancel = c.PorcentajeArancel,
                AplicaITBIS = c.AplicaITBIS,
                PorcentajeITBIS = c.PorcentajeITBIS,
                AplicaImpuestoSelectivo = c.AplicaImpuestoSelectivo,
                PorcentajeImpuestoSelectivo = c.PorcentajeImpuestoSelectivo
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>.Ok(categorias);
    }

    // Ejecuta la operacion ObtenerTodasAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>> ObtenerTodasAsync()
    {
        var categorias = await _context.CategoriasArancelarias
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaArancelariaSelectDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Codigo = c.Codigo,
                PorcentajeArancel = c.PorcentajeArancel,
                AplicaITBIS = c.AplicaITBIS,
                PorcentajeITBIS = c.PorcentajeITBIS,
                AplicaImpuestoSelectivo = c.AplicaImpuestoSelectivo,
                PorcentajeImpuestoSelectivo = c.PorcentajeImpuestoSelectivo
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<CategoriaArancelariaSelectDto>>.Ok(categorias);
    }

    // Ejecuta la operacion MapToSelectDto y devuelve el resultado correspondiente.
    private static CategoriaArancelariaSelectDto MapToSelectDto(CategoriaArancelaria categoria)
    {
        return new CategoriaArancelariaSelectDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            Codigo = categoria.Codigo,
            PorcentajeArancel = categoria.PorcentajeArancel,
            AplicaITBIS = categoria.AplicaITBIS,
            PorcentajeITBIS = categoria.PorcentajeITBIS,
            AplicaImpuestoSelectivo = categoria.AplicaImpuestoSelectivo,
            PorcentajeImpuestoSelectivo = categoria.PorcentajeImpuestoSelectivo
        };
    }
}

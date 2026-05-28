using Application.Common;
using Application.contracts;
using Application.DTOs.Productos;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;

namespace Application.Services;

// Define la clase ProductoService y agrupa su comportamiento principal.
public class ProductoService : IProductoService
{
    private readonly AppDbContext _context;

    public ProductoService(AppDbContext context)
    {
        _context = context;
    }

    // Ejecuta la operacion CrearAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<ProductoSelectDto>> CrearAsync(ProductoCreateDto dto)
    {
        var codigo = dto.Codigo.Trim();

        var existe = await _context.Productos.AnyAsync(p => p.Codigo == codigo);
        if (existe)
        {
            return ServiceResult<ProductoSelectDto>.Fail("Ya existe un producto registrado con este código o referencia.");
        }

        var producto = new Producto
        {
            Nombre = dto.Nombre,
            Codigo = codigo,
            Descripcion = dto.Descripcion,
            CategoriaArancelariaId = dto.CategoriaArancelariaId,
            UnidadMedida = dto.UnidadMedida,
            Peso = dto.Peso,
            Largo = dto.Largo,
            Ancho = dto.Ancho,
            Alto = dto.Alto,
            Activo = dto.Activo
        };

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();

        return ServiceResult<ProductoSelectDto>.Ok(MapToSelectDto(producto));
    }

    // Ejecuta la operacion ActualizarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<ProductoSelectDto>> ActualizarAsync(ProductoEditDto dto)
    {
        var producto = await _context.Productos.FirstOrDefaultAsync(p => p.Id == dto.Id);
        if (producto is null)
        {
            return ServiceResult<ProductoSelectDto>.Fail("Producto no encontrado.");
        }

        var codigo = dto.Codigo.Trim();

        var existe = await _context.Productos.AnyAsync(p => p.Id != dto.Id && p.Codigo == codigo);
        if (existe)
        {
            return ServiceResult<ProductoSelectDto>.Fail("Ya existe un producto registrado con este código o referencia.");
        }

        producto.Nombre = dto.Nombre;
        producto.Codigo = codigo;
        producto.Descripcion = dto.Descripcion;
        producto.CategoriaArancelariaId = dto.CategoriaArancelariaId;
        producto.UnidadMedida = dto.UnidadMedida;
        producto.Peso = dto.Peso;
        producto.Largo = dto.Largo;
        producto.Ancho = dto.Ancho;
        producto.Alto = dto.Alto;
        producto.Activo = dto.Activo;

        await _context.SaveChangesAsync();

        return ServiceResult<ProductoSelectDto>.Ok(MapToSelectDto(producto));
    }

    // Ejecuta la operacion EliminarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var producto = await _context.Productos.FirstOrDefaultAsync(p => p.Id == id);
        if (producto is null)
        {
            return ServiceResult.Fail("Producto no encontrado.");
        }

        var tieneDetalles = await _context.DetallesProducto.AnyAsync(d => d.ProductoId == id);
        if (tieneDetalles)
        {
            return ServiceResult.Fail("No se puede eliminar este producto porque está asociado a órdenes de importación.");
        }

        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Ejecuta la operacion ObtenerPorIdAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<ProductoSelectDto>> ObtenerPorIdAsync(int id)
    {
        var producto = await _context.Productos
            .Include(p => p.CategoriaArancelaria)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return ServiceResult<ProductoSelectDto>.Fail("Producto no encontrado.");
        }

        return ServiceResult<ProductoSelectDto>.Ok(MapToSelectDto(producto));
    }

    // Ejecuta la operacion ObtenerActivosAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerActivosAsync()
    {
        var productos = await _context.Productos
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoSelectDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Codigo = p.Codigo,
                Peso = p.Peso,
                Largo = p.Largo,
                Ancho = p.Ancho,
                Alto = p.Alto,
                UnidadMedida = p.UnidadMedida
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<ProductoSelectDto>>.Ok(productos);
    }

    // Ejecuta la operacion ObtenerTodosAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerTodosAsync()
    {
        var productos = await _context.Productos
            .Include(p => p.CategoriaArancelaria)
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoSelectDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Codigo = p.Codigo,
                Peso = p.Peso,
                Largo = p.Largo,
                Ancho = p.Ancho,
                Alto = p.Alto,
                UnidadMedida = p.UnidadMedida
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<ProductoSelectDto>>.Ok(productos);
    }

    // Ejecuta la operacion MapToSelectDto y devuelve el resultado correspondiente.
    private static ProductoSelectDto MapToSelectDto(Producto producto)
    {
        return new ProductoSelectDto
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Codigo = producto.Codigo,
            Peso = producto.Peso,
            Largo = producto.Largo,
            Ancho = producto.Ancho,
            Alto = producto.Alto,
            UnidadMedida = producto.UnidadMedida
        };
    }
}

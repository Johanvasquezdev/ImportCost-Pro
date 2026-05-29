using Application.Common;
using Persistence.Common;
using Application.DTOs.Productos;
using Microsoft.EntityFrameworkCore;
using Persistence.Interfaces;
using Persistence.Entities;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar Producto y coordinar su persistencia.
public class ProductoApplicationRepository : Application.Contracts.Persistence.IProductoRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductoApplicationRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Crea un nuevo registro despues de validar duplicados y reglas del negocio.
    public async Task<ServiceResult<ProductoSelectDto>> CrearAsync(ProductoCreateDto dto)
    {
        var codigo = dto.Codigo.Trim();

        var existe = await _unitOfWork.Productos.Query(true).AnyAsync(p => p.Codigo == codigo);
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

        await _unitOfWork.Productos.AddAsync(producto);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<ProductoSelectDto>.Ok(MapToSelectDto(producto));
    }

    // Actualiza un registro existente cuidando las reglas que protegen datos historicos.
    public async Task<ServiceResult<ProductoSelectDto>> ActualizarAsync(ProductoEditDto dto)
    {
        var producto = await _unitOfWork.Productos.Query(true).FirstOrDefaultAsync(p => p.Id == dto.Id);
        if (producto is null)
        {
            return ServiceResult<ProductoSelectDto>.Fail("Producto no encontrado.");
        }

        var codigo = dto.Codigo.Trim();

        var existe = await _unitOfWork.Productos.Query(true).AnyAsync(p => p.Id != dto.Id && p.Codigo == codigo);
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

        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<ProductoSelectDto>.Ok(MapToSelectDto(producto));
    }

    // Desactiva el registro mediante soft delete cuando no tiene dependencias bloqueantes.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var producto = await _unitOfWork.Productos.Query(true).FirstOrDefaultAsync(p => p.Id == id);
        if (producto is null)
        {
            return ServiceResult.Fail("Producto no encontrado.");
        }

        var tieneDetalles = await _unitOfWork.DetallesProducto.Query(true).AnyAsync(d => d.ProductoId == id);
        if (tieneDetalles)
        {
            return ServiceResult.Fail("No se puede eliminar este producto porque está asociado a órdenes de importación.");
        }

        _unitOfWork.Productos.Remove(producto);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Busca un registro por su identificador y lo devuelve como DTO para la capa web.
    public async Task<ServiceResult<ProductoSelectDto>> ObtenerPorIdAsync(int id)
    {
        var producto = await _unitOfWork.Productos.Query(true)
            .Include(p => p.CategoriaArancelaria)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto is null)
        {
            return ServiceResult<ProductoSelectDto>.Fail("Producto no encontrado.");
        }

        return ServiceResult<ProductoSelectDto>.Ok(MapToSelectDto(producto));
    }

    // Devuelve solo los registros activos que pueden usarse en nuevas operaciones.
    public async Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerActivosAsync()
    {
        var productos = await _unitOfWork.Productos.Query(true)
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

    // Devuelve todos los registros para consultas administrativas, incluyendo estados no activos cuando aplica.
    public async Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerTodosAsync()
    {
        var productos = await _unitOfWork.Productos.Query(true)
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

    // Convierte la entidad del dominio al DTO que se entrega a la capa web.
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

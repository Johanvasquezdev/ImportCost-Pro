using Application.Common;
using Application.contracts;
using Application.DTOs.DetalleProductos;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;

namespace Application.Services;

public class DetalleProductoService : IDetalleProductoService
{
    private readonly AppDbContext _context;

    public DetalleProductoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<DetalleProductoSelectDto>> AgregarAsync(int ordenId, DetalleProductoCreateDto dto)
    {
        var orden = await _context.OrdenesImportacion.FirstOrDefaultAsync(o => o.Id == ordenId);
        if (orden is null)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("Orden no encontrada.");
        }

        if (orden.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("No se pueden agregar productos a una orden que no está en estado Abierta.");
        }

        var producto = await _context.Productos.FirstOrDefaultAsync(p => p.Id == dto.ProductoId);
        if (producto is null || !producto.Activo)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("El producto seleccionado no existe o no está activo.");
        }

        var existeEnOrden = await _context.DetallesProducto.AnyAsync(d => d.OrdenImportacionId == ordenId && d.ProductoId == dto.ProductoId);
        if (existeEnOrden)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("Este producto ya fue agregado a la orden. Si desea modificar la cantidad, precio o margen, debe editar el producto ya agregado.");
        }

        var detalle = new DetalleProducto
        {
            OrdenImportacionId = ordenId,
            ProductoId = dto.ProductoId,
            Cantidad = dto.Cantidad,
            PrecioUnitarioFOB = dto.PrecioUnitarioFOB,
            MargenDeseado = dto.MargenDeseado,
            FOBSubtotal = dto.Cantidad * dto.PrecioUnitarioFOB
        };

        _context.DetallesProducto.Add(detalle);
        await _context.SaveChangesAsync();

        await RecalcularFOBOrdenAsync(ordenId);
        await _context.SaveChangesAsync();

        var detalleCreado = await _context.DetallesProducto
            .Include(d => d.Producto)
            .FirstAsync(d => d.Id == detalle.Id);

        return ServiceResult<DetalleProductoSelectDto>.Ok(MapToSelectDto(detalleCreado));
    }

    public async Task<ServiceResult<DetalleProductoSelectDto>> ActualizarAsync(DetalleProductoEditDto dto)
    {
        var detalle = await _context.DetallesProducto
            .Include(d => d.OrdenImportacion)
            .Include(d => d.Producto)
            .FirstOrDefaultAsync(d => d.Id == dto.Id);

        if (detalle is null)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("Detalle no encontrado.");
        }

        if (detalle.OrdenImportacion is null || detalle.OrdenImportacion.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("No se pueden editar productos de una orden que no está en estado Abierta.");
        }

        detalle.Cantidad = dto.Cantidad;
        detalle.PrecioUnitarioFOB = dto.PrecioUnitarioFOB;
        detalle.MargenDeseado = dto.MargenDeseado;
        detalle.FOBSubtotal = dto.Cantidad * dto.PrecioUnitarioFOB;

        await RecalcularFOBOrdenAsync(detalle.OrdenImportacionId);
        await _context.SaveChangesAsync();

        return ServiceResult<DetalleProductoSelectDto>.Ok(MapToSelectDto(detalle));
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var detalle = await _context.DetallesProducto
            .Include(d => d.OrdenImportacion)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (detalle is null)
        {
            return ServiceResult.Fail("Detalle no encontrado.");
        }

        if (detalle.OrdenImportacion is null || detalle.OrdenImportacion.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult.Fail("No se puede eliminar este producto porque la orden ya fue calculada, cerrada o cancelada.");
        }

        var ordenId = detalle.OrdenImportacionId;
        _context.DetallesProducto.Remove(detalle);

        await RecalcularFOBOrdenAsync(ordenId);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult<IEnumerable<DetalleProductoSelectDto>>> ObtenerPorOrdenAsync(int ordenId)
    {
        var detalles = await _context.DetallesProducto
            .Include(d => d.Producto)
            .Where(d => d.OrdenImportacionId == ordenId)
            .OrderBy(d => d.Id)
            .Select(d => new DetalleProductoSelectDto
            {
                Id = d.Id,
                ProductoId = d.ProductoId,
                ProductoNombre = d.Producto != null ? d.Producto.Nombre : string.Empty,
                Cantidad = d.Cantidad,
                PrecioUnitarioFOB = d.PrecioUnitarioFOB,
                MargenDeseado = d.MargenDeseado,
                FOBSubtotal = d.FOBSubtotal
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<DetalleProductoSelectDto>>.Ok(detalles);
    }

    private async Task RecalcularFOBOrdenAsync(int ordenId)
    {
        var orden = await _context.OrdenesImportacion.FirstOrDefaultAsync(o => o.Id == ordenId);
        if (orden is null)
        {
            return;
        }

        var total = await _context.DetallesProducto
            .Where(d => d.OrdenImportacionId == ordenId)
            .Select(d => d.Cantidad * d.PrecioUnitarioFOB)
            .DefaultIfEmpty(0m)
            .SumAsync();

        orden.FOBTotal = total;
    }

    private static DetalleProductoSelectDto MapToSelectDto(DetalleProducto detalle)
    {
        return new DetalleProductoSelectDto
        {
            Id = detalle.Id,
            ProductoId = detalle.ProductoId,
            ProductoNombre = detalle.Producto?.Nombre ?? string.Empty,
            Cantidad = detalle.Cantidad,
            PrecioUnitarioFOB = detalle.PrecioUnitarioFOB,
            MargenDeseado = detalle.MargenDeseado,
            FOBSubtotal = detalle.FOBSubtotal
        };
    }
}

using Application.Common;
using Persistence.Common;
using Application.DTOs.DetalleProductos;
using Microsoft.EntityFrameworkCore;
using Persistence.Interfaces;
using Persistence.Entities;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar DetalleProducto y coordinar su persistencia.
public class DetalleProductoApplicationRepository : Application.Contracts.Persistence.IDetalleProductoRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public DetalleProductoApplicationRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Agrega una linea o gasto a la orden validando que la orden permita modificaciones.
    public async Task<ServiceResult<DetalleProductoSelectDto>> AgregarAsync(int ordenId, DetalleProductoCreateDto dto)
    {
        var orden = await _unitOfWork.OrdenesImportacion.Query(true).FirstOrDefaultAsync(o => o.Id == ordenId);
        if (orden is null)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("Orden no encontrada.");
        }

        if (orden.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("No se pueden agregar productos a una orden que no está en estado Abierta.");
        }

        var producto = await _unitOfWork.Productos.Query(true).FirstOrDefaultAsync(p => p.Id == dto.ProductoId);
        if (producto is null || !producto.Activo)
        {
            return ServiceResult<DetalleProductoSelectDto>.Fail("El producto seleccionado no existe o no está activo.");
        }

        var existeEnOrden = await _unitOfWork.DetallesProducto.Query(true).AnyAsync(d => d.OrdenImportacionId == ordenId && d.ProductoId == dto.ProductoId);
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

        await _unitOfWork.DetallesProducto.AddAsync(detalle);
        await _unitOfWork.SaveChangesAsync();

        await RecalcularFOBOrdenAsync(ordenId);
        await _unitOfWork.SaveChangesAsync();

        var detalleCreado = await _unitOfWork.DetallesProducto.Query(true)
            .Include(d => d.Producto)
            .FirstAsync(d => d.Id == detalle.Id);

        return ServiceResult<DetalleProductoSelectDto>.Ok(MapToSelectDto(detalleCreado));
    }

    // Actualiza un registro existente cuidando las reglas que protegen datos historicos.
    public async Task<ServiceResult<DetalleProductoSelectDto>> ActualizarAsync(DetalleProductoEditDto dto)
    {
        var detalle = await _unitOfWork.DetallesProducto.Query(true)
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
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<DetalleProductoSelectDto>.Ok(MapToSelectDto(detalle));
    }

    // Desactiva el registro mediante soft delete cuando no tiene dependencias bloqueantes.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var detalle = await _unitOfWork.DetallesProducto.Query(true)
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
        _unitOfWork.DetallesProducto.Remove(detalle);

        await RecalcularFOBOrdenAsync(ordenId);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Devuelve los registros asociados a una orden de importacion especifica.
    public async Task<ServiceResult<IEnumerable<DetalleProductoSelectDto>>> ObtenerPorOrdenAsync(int ordenId)
    {
        var detalles = await _unitOfWork.DetallesProducto.Query(true)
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

    // Recalcula el valor FOB total de la orden a partir de sus productos.
    private async Task RecalcularFOBOrdenAsync(int ordenId)
    {
        var orden = await _unitOfWork.OrdenesImportacion.Query(true).FirstOrDefaultAsync(o => o.Id == ordenId);
        if (orden is null)
        {
            return;
        }

        var total = await _unitOfWork.DetallesProducto.Query(true)
            .Where(d => d.OrdenImportacionId == ordenId)
            .Select(d => d.Cantidad * d.PrecioUnitarioFOB)
            .DefaultIfEmpty(0m)
            .SumAsync();

        orden.FOBTotal = total;
    }

    // Convierte la entidad del dominio al DTO que se entrega a la capa web.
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

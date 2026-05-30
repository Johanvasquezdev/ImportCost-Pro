using Microsoft.EntityFrameworkCore;
using Persistence.Common;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica de productos agregados a ordenes.
public class DetalleProductoRepository : IDetalleProductoRepository
{
    private readonly AppDbContext _context;

    public DetalleProductoRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<DetalleProducto?> GetByIdAsync(int id) =>
        _context.DetallesProducto.Include(d => d.OrdenImportacion).Include(d => d.Producto).FirstOrDefaultAsync(d => d.Id == id);

    public async Task<IReadOnlyList<DetalleProducto>> GetByOrderAsync(int ordenId) =>
        await _context.DetallesProducto.Include(d => d.Producto).Where(d => d.OrdenImportacionId == ordenId).OrderBy(d => d.Id).ToListAsync();

    public Task<EstadoOrden?> GetOrderStateByDetailAsync(int id) =>
        _context.DetallesProducto.Where(d => d.Id == id).Select(d => (EstadoOrden?)d.OrdenImportacion!.Estado).FirstOrDefaultAsync();

    public Task<bool> ExistsProductInOrderAsync(int ordenId, int productoId) =>
        _context.DetallesProducto.AnyAsync(d => d.OrdenImportacionId == ordenId && d.ProductoId == productoId);

    public Task AddAsync(DetalleProducto entity) => _context.DetallesProducto.AddAsync(entity).AsTask();

    public void Update(DetalleProducto entity) => _context.DetallesProducto.Update(entity);

    public void Remove(DetalleProducto entity) => _context.DetallesProducto.Remove(entity);

    public async Task RecalculateOrderFobAsync(int ordenId)
    {
        var orden = await _context.OrdenesImportacion.FirstOrDefaultAsync(o => o.Id == ordenId);
        if (orden is null)
        {
            return;
        }

        orden.FOBTotal = await _context.DetallesProducto
            .Where(d => d.OrdenImportacionId == ordenId)
            .Select(d => d.FOBSubtotal)
            .DefaultIfEmpty(0m)
            .SumAsync();
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

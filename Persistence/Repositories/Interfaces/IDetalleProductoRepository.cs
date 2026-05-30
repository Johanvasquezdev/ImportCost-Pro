using Persistence.Common;
using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

// Define consultas y persistencia para productos agregados a ordenes.
public interface IDetalleProductoRepository
{
    Task<DetalleProducto?> GetByIdAsync(int id);
    Task<IReadOnlyList<DetalleProducto>> GetByOrderAsync(int ordenId);
    Task<EstadoOrden?> GetOrderStateByDetailAsync(int id);
    Task<bool> ExistsProductInOrderAsync(int ordenId, int productoId);
    Task AddAsync(DetalleProducto entity);
    void Update(DetalleProducto entity);
    void Remove(DetalleProducto entity);
    Task RecalculateOrderFobAsync(int ordenId);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

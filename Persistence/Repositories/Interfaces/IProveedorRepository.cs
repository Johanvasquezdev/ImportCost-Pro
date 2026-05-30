using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

// Define consultas y persistencia para proveedores.
public interface IProveedorRepository
{
    Task<Proveedor?> GetByIdAsync(int id);
    Task<IReadOnlyList<Proveedor>> GetAllAsync();
    Task<IReadOnlyList<Proveedor>> GetActiveAsync();
    Task<bool> HasOrdersAsync(int id);
    Task AddAsync(Proveedor entity);
    void Update(Proveedor entity);
    void Remove(Proveedor entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

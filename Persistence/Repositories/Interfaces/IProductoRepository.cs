using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

public interface IProductoRepository
{
    Task<Producto?> GetByIdAsync(int id);
    Task<IReadOnlyList<Producto>> GetAllAsync();
    Task<IReadOnlyList<Producto>> GetActiveAsync();
    Task<bool> ExistsCodigoAsync(string codigo, int? excludeId = null);
    Task<bool> HasOrderDetailsAsync(int id);
    Task AddAsync(Producto entity);
    void Update(Producto entity);
    void Remove(Producto entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

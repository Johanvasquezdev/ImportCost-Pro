using Persistence.Common;
using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

// Define consultas y persistencia para gastos de importacion.
public interface IGastoImportacionRepository
{
    Task<GastoImportacion?> GetByIdAsync(int id);
    Task<IReadOnlyList<GastoImportacion>> GetAllAsync();
    Task<IReadOnlyList<GastoImportacion>> GetByOrderAsync(int ordenId);
    Task<EstadoOrden?> GetOrderStateByExpenseAsync(int id);
    Task<bool> ExistsTypeInOrderAsync(int ordenId, TipoGasto tipo);
    Task AddAsync(GastoImportacion entity);
    void Update(GastoImportacion entity);
    void Remove(GastoImportacion entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

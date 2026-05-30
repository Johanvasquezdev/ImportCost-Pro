using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

// Define consultas y persistencia para ordenes de importacion.
public interface IOrdenImportacionRepository
{
    Task<OrdenImportacion?> GetByIdAsync(int id);
    Task<IReadOnlyList<OrdenImportacion>> GetAllAsync();
    Task<bool> ExistsNumeroOrdenAsync(string numeroOrden, int? excludeId = null);
    Task<bool> HasOfficialCalculationAsync(int id);
    Task<bool> HasProductsAsync(int id);
    Task<decimal?> GetOfficialImportCostTotalAsync(int id);
    Task AddAsync(OrdenImportacion entity);
    void Update(OrdenImportacion entity);
    void Remove(OrdenImportacion entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

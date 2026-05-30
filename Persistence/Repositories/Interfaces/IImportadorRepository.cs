using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

// Define consultas y persistencia para importadores.
public interface IImportadorRepository
{
    Task<Importador?> GetByIdAsync(int id);
    Task<IReadOnlyList<Importador>> GetAllAsync();
    Task<IReadOnlyList<Importador>> GetActiveAsync();
    Task<bool> ExistsRncAsync(string rnc, int? excludeId = null);
    Task<bool> HasOrdersAsync(int id);
    Task AddAsync(Importador entity);
    void Update(Importador entity);
    void Remove(Importador entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

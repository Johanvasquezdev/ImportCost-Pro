using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

public interface IConfiguracionImpuestosRepository
{
    Task<ConfiguracionImpuestos?> GetCurrentAsync();
    Task<IReadOnlyList<ConfiguracionImpuestos>> GetAllAsync();
    Task AddAsync(ConfiguracionImpuestos entity);
    void Update(ConfiguracionImpuestos entity);
    void UpdateRange(IEnumerable<ConfiguracionImpuestos> entities);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

// Define consultas y persistencia para configuraciones fiscales.
public interface IConfiguracionImpuestosRepository
{
    Task<ConfiguracionImpuestos?> GetCurrentAsync();
    Task<IReadOnlyList<ConfiguracionImpuestos>> GetAllAsync();
    Task AddAsync(ConfiguracionImpuestos entity);
    void Update(ConfiguracionImpuestos entity);
    void RemoveRange(IEnumerable<ConfiguracionImpuestos> entities);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

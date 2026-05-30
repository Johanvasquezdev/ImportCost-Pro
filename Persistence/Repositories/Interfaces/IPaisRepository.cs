using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

// Define consultas y persistencia para el catalogo de paises.
public interface IPaisRepository
{
    Task<Pais?> GetByIdAsync(int id);
    Task<IReadOnlyList<Pais>> GetAllAsync();
    Task<IReadOnlyList<Pais>> GetActiveAsync();
    Task<bool> ExistsCodigoIsoAsync(string codigoIso, int? excludeId = null);
    Task<bool> IsInUseAsync(int id);
    Task AddAsync(Pais entity);
    void Update(Pais entity);
    void Remove(Pais entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

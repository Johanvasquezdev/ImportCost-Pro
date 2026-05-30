using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

// Define consultas y persistencia para monedas y moneda local.
public interface IMonedaRepository
{
    Task<Moneda?> GetByIdAsync(int id);
    Task<IReadOnlyList<Moneda>> GetAllAsync();
    Task<IReadOnlyList<Moneda>> GetActiveAsync();
    Task<Moneda?> GetLocalCurrencyAsync();
    Task<bool> ExistsCodigoIsoAsync(string codigoIso, int? excludeId = null);
    Task<bool> ExistsLocalCurrencyAsync(int? excludeId = null);
    Task<bool> IsInUseAsync(int id);
    Task AddAsync(Moneda entity);
    void Update(Moneda entity);
    void Remove(Moneda entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

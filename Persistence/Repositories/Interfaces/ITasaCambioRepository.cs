using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

// Define consultas y persistencia para tasas de cambio.
public interface ITasaCambioRepository
{
    Task<TasaCambio?> GetByIdAsync(int id);
    Task<IReadOnlyList<TasaCambio>> GetAllAsync();
    Task<IReadOnlyList<TasaCambio>> GetActiveAsync();
    Task<TasaCambio?> GetCurrentRateAsync(int monedaOrigenId, int monedaDestinoId, DateTime fecha);
    Task AddAsync(TasaCambio entity);
    void Update(TasaCambio entity);
    void Remove(TasaCambio entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

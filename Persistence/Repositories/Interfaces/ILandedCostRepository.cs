using Persistence.Entities;

namespace Persistence.Repositories.Interfaces;

public interface ILandedCostRepository
{
    Task<OrdenImportacion?> GetOrderForCalculationAsync(int ordenId);
    Task<Moneda?> GetActiveLocalCurrencyAsync();
    Task<ConfiguracionImpuestos?> GetActiveTaxConfigurationAsync();
    Task<bool> ExistsOfficialCalculationAsync(int ordenId);
    Task<LandedCostResultado?> GetOfficialCalculationAsync(int ordenId);
    Task AddOfficialCalculationAsync(LandedCostResultado resultado);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

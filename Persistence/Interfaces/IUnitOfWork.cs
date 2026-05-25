using Microsoft.EntityFrameworkCore.Storage;
using Persistence.Common;
using Persistence.Entities;

namespace Persistence.Interfaces;

public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    IGenericRepository<Country> Countries { get; }
    IGenericRepository<Currency> Currencies { get; }
    IGenericRepository<ExchangeRate> ExchangeRates { get; }
    IGenericRepository<Importer> Importers { get; }
    IGenericRepository<Supplier> Suppliers { get; }
    IGenericRepository<TariffCategory> TariffCategories { get; }
    IGenericRepository<Product> Products { get; }
    IGenericRepository<ImportOrder> ImportOrders { get; }
    IGenericRepository<OrderDetail> OrderDetails { get; }
    IGenericRepository<ImportExpense> ImportExpenses { get; }
    IGenericRepository<TaxConfiguration> TaxConfigurations { get; }
    IGenericRepository<LandedCostResult> LandedCostResults { get; }

    IGenericRepository<T> Repository<T>() where T : BaseEntity;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}

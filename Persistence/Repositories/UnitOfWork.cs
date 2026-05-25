using Microsoft.EntityFrameworkCore.Storage;
using Persistence.Common;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ImportCostDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();

    public UnitOfWork(ImportCostDbContext context)
    {
        _context = context;
    }

    public IGenericRepository<Country> Countries => Repository<Country>();
    public IGenericRepository<Currency> Currencies => Repository<Currency>();
    public IGenericRepository<ExchangeRate> ExchangeRates => Repository<ExchangeRate>();
    public IGenericRepository<Importer> Importers => Repository<Importer>();
    public IGenericRepository<Supplier> Suppliers => Repository<Supplier>();
    public IGenericRepository<TariffCategory> TariffCategories => Repository<TariffCategory>();
    public IGenericRepository<Product> Products => Repository<Product>();
    public IGenericRepository<ImportOrder> ImportOrders => Repository<ImportOrder>();
    public IGenericRepository<OrderDetail> OrderDetails => Repository<OrderDetail>();
    public IGenericRepository<ImportExpense> ImportExpenses => Repository<ImportExpense>();
    public IGenericRepository<TaxConfiguration> TaxConfigurations => Repository<TaxConfiguration>();
    public IGenericRepository<LandedCostResult> LandedCostResults => Repository<LandedCostResult>();

    public IGenericRepository<T> Repository<T>() where T : BaseEntity
    {
        var entityType = typeof(T);

        if (!_repositories.ContainsKey(entityType))
        {
            _repositories[entityType] = new GenericRepository<T>(_context);
        }

        return (IGenericRepository<T>)_repositories[entityType];
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}

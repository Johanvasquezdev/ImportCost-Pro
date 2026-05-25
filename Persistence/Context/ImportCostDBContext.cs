using Microsoft.EntityFrameworkCore;
using Persistence.Entities;

namespace Persistence.Context;

public class ImportCostDbContext : DbContext
{
    public ImportCostDbContext(DbContextOptions<ImportCostDbContext> options)
        : base(options)
    {
    }

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();
    public DbSet<Importer> Importers => Set<Importer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<TariffCategory> TariffCategories => Set<TariffCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ImportOrder> ImportOrders => Set<ImportOrder>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<ImportExpense> ImportExpenses => Set<ImportExpense>();
    public DbSet<TaxConfiguration> TaxConfigurations => Set<TaxConfiguration>();
    public DbSet<LandedCostResult> LandedCostResults => Set<LandedCostResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ImportCostDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}

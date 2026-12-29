using Microsoft.EntityFrameworkCore;
using Persistence.Entities;
using Persistence.Common;
using Persistence.Security;
using System.Collections;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Persistence.Context;

public class AppDbContext : DbContext
{
    private readonly WorkspaceScope _scope;
    public AppDbContext(DbContextOptions<AppDbContext> options, WorkspaceScope? scope = null) : base(options)
    {
        _scope = scope ?? new WorkspaceScope();
    }

    // Instance property is parameterized by EF for each DbContext; no tenant ID is cached in the model.
    public Guid CurrentWorkspaceId => _scope.HasAccess ? _scope.Id : Guid.Empty;

    public Task AddOwnedAsync<TEntity>(TEntity entity) where TEntity : class
    {
        if (!_scope.CanWrite || entity is not BaseEntity root)
            throw new InvalidOperationException("Workspace write access required.");
        // Stamp newly constructed aggregates before EF tracks alternate keys.
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        void Stamp(BaseEntity e)
        {
            if (!seen.Add(e)) return;
            if (e.Id != 0)
            {
                if (e.WorkspaceId != _scope.Id) throw new InvalidOperationException("Cross-workspace reference.");
                return;
            }
            if (e.WorkspaceId != Guid.Empty && e.WorkspaceId != _scope.Id) throw new InvalidOperationException("Cross-workspace reference.");
            e.WorkspaceId = _scope.Id;
            foreach (var property in e.GetType().GetProperties())
            {
                var value = property.GetValue(e);
                if (value is BaseEntity child) Stamp(child);
                else if (value is IEnumerable collection && value is not string)
                    foreach (var item in collection) if (item is BaseEntity nested) Stamp(nested);
            }
        }
        Stamp(root);
        return Set<TEntity>().AddAsync(entity).AsTask();
    }

    private void GuardWrites()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>().Where(e =>
                     e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
        {
            if (!_scope.CanWrite || entry.Entity.WorkspaceId != _scope.Id)
                throw new InvalidOperationException("Workspace write access required.");
            if (entry.State != EntityState.Added && entry.Property(e => e.WorkspaceId).OriginalValue != _scope.Id)
                throw new InvalidOperationException("Cross-workspace write.");
        }
    }
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        GuardWrites();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }
    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        GuardWrites();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void Scope<TEntity>(ModelBuilder builder) where TEntity : BaseEntity
    {
        var entity = builder.Entity<TEntity>();
        // WorkspaceId is both a composite FK key and a concurrency token: even detached updates include it in WHERE.
        entity.HasAlternateKey(e => new { e.WorkspaceId, e.Id });
        entity.Property(e => e.WorkspaceId).IsConcurrencyToken();
        entity.HasQueryFilter(e => CurrentWorkspaceId != Guid.Empty && e.WorkspaceId == CurrentWorkspaceId);
    }

    public DbSet<Pais> Paises => Set<Pais>();
    public DbSet<Moneda> Monedas => Set<Moneda>();
    public DbSet<Importador> Importadores => Set<Importador>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<CategoriaArancelaria> CategoriasArancelarias => Set<CategoriaArancelaria>();
    public DbSet<TasaCambio> TasasCambio => Set<TasaCambio>();
    public DbSet<OrdenImportacion> OrdenesImportacion => Set<OrdenImportacion>();
    public DbSet<DetalleProducto> DetallesProducto => Set<DetalleProducto>();
    public DbSet<GastoImportacion> GastosImportacion => Set<GastoImportacion>();
    public DbSet<ConfiguracionImpuestos> ConfiguracionesImpuestos => Set<ConfiguracionImpuestos>();
    public DbSet<LandedCostResultado> LandedCostResultados => Set<LandedCostResultado>();
    public DbSet<LandedCostDetalle> LandedCostDetalles => Set<LandedCostDetalle>();
    public DbSet<LandedCostGastoDetalle> LandedCostGastosDetalles => Set<LandedCostGastoDetalle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
        Scope<Pais>(modelBuilder);
        Scope<Moneda>(modelBuilder);
        Scope<Importador>(modelBuilder);
        Scope<Proveedor>(modelBuilder);
        Scope<Producto>(modelBuilder);
        Scope<CategoriaArancelaria>(modelBuilder);
        Scope<TasaCambio>(modelBuilder);
        Scope<OrdenImportacion>(modelBuilder);
        Scope<DetalleProducto>(modelBuilder);
        Scope<GastoImportacion>(modelBuilder);
        Scope<ConfiguracionImpuestos>(modelBuilder);
        Scope<LandedCostResultado>(modelBuilder);
        Scope<LandedCostDetalle>(modelBuilder);
        Scope<LandedCostGastoDetalle>(modelBuilder);

        var dbProvider = Database.ProviderName!;
        ConfiguracionesComunes(modelBuilder);

        if (dbProvider.Contains("MySql"))
        {
            ConfiguracionMysql(modelBuilder);
        }
        else if (dbProvider.Contains("SqlServer"))
        {
            ConfiguracionSqlServer(modelBuilder);
        }
    }

        #region private methods
        private void ConfiguracionesComunes(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ConfiguracionImpuestos>().HasKey(x => x.Id);
        }

        private void ConfiguracionMysql(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ConfiguracionImpuestos>()
                .Property(x => x.UltimaActualizacion)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

            modelBuilder.Entity<OrdenImportacion>()
                .Property(x => x.FechaCreacion)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        }

        private void ConfiguracionSqlServer(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ConfiguracionImpuestos>()
                .Property(x => x.UltimaActualizacion)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("now() at time zone 'utc'");

            modelBuilder.Entity<OrdenImportacion>()
                .Property(x => x.FechaCreacion)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("now() at time zone 'utc'");
        }
        #endregion
}

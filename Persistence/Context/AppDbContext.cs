using Microsoft.EntityFrameworkCore;
using Persistence.Entities;

namespace Persistence.Context;

// Coordina el modelo de datos de ImportCost Pro y expone las tablas que Entity Framework persiste en SQL Server.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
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

        var dbProvider = Database.ProviderName!;
        ConfiguracionesComunes(modelBuilder);

        if (dbProvider.Contains("MySql"))
        {
            ConfiguracionMysql(modelBuilder);
            modelBuilder.HasDefaultSchema("ImportCostProMysql");
        }
        else if (dbProvider.Contains("SqlServer"))
        {
            ConfiguracionSqlServer(modelBuilder);
            modelBuilder.HasDefaultSchema("ImportCostProSqlServer");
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
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<OrdenImportacion>()
                .Property(x => x.FechaCreacion)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETUTCDATE()");
        }
        #endregion
}
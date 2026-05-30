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
    }
}

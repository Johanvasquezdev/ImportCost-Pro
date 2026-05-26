using Microsoft.EntityFrameworkCore;
using Persistence.Entities;

namespace Persistence.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Pais> Paises { get; set; }
    public DbSet<Moneda> Monedas { get; set; }
    public DbSet<Importador> Importadores { get; set; }
    public DbSet<Proveedor> Proveedores { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<CategoriaArancelaria> CategoriasArancelarias { get; set; }
    public DbSet<TasaCambio> TasasCambio { get; set; }
    public DbSet<OrdenImportacion> OrdenesImportacion { get; set; }
    public DbSet<DetalleProducto> DetallesProducto { get; set; }
    public DbSet<GastoImportacion> GastosImportacion { get; set; }
    public DbSet<ConfiguracionImpuestos> ConfiguracionesImpuestos { get; set; }
    public DbSet<LandedCostResultado> LandedCostResultados { get; set; }
    public DbSet<LandedCostDetalle> LandedCostDetalles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de Pais
        modelBuilder.Entity<Pais>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CodigoISO).IsRequired().HasMaxLength(3);
            entity.HasIndex(e => e.CodigoISO).IsUnique();
        });

        // Configuración de Moneda
        modelBuilder.Entity<Moneda>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CodigoISO).IsRequired().HasMaxLength(3);
            entity.Property(e => e.Simbolo).IsRequired().HasMaxLength(10);
            entity.HasIndex(e => e.CodigoISO).IsUnique();
        });

        // Configuración de Importador
        modelBuilder.Entity<Importador>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
            entity.Property(e => e.RNC).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Telefono).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.HasIndex(e => e.RNC).IsUnique();
        });

        // Configuración de Proveedor
        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Contacto).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Telefono).HasMaxLength(20);

            entity.HasOne(e => e.Pais)
                .WithMany(p => p.Proveedores)
                .HasForeignKey(e => e.PaisId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Moneda)
                .WithMany(m => m.Proveedores)
                .HasForeignKey(e => e.MonedaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de CategoriaArancelaria
        modelBuilder.Entity<CategoriaArancelaria>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Codigo).IsRequired().HasMaxLength(30);
            entity.Property(e => e.PorcentajeArancel).HasPrecision(10, 4);
            entity.Property(e => e.PorcentajeITBIS).HasPrecision(10, 4);
            entity.Property(e => e.PorcentajeImpuestoSelectivo).HasPrecision(10, 4);
        });

        // Configuración de Producto
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Codigo).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Peso).HasPrecision(15, 4);
            entity.Property(e => e.Largo).HasPrecision(15, 4);
            entity.Property(e => e.Ancho).HasPrecision(15, 4);
            entity.Property(e => e.Alto).HasPrecision(15, 4);
            entity.HasIndex(e => e.Codigo).IsUnique();

            entity.HasOne(e => e.CategoriaArancelaria)
                .WithMany(c => c.Productos)
                .HasForeignKey(e => e.CategoriaArancelariaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Pais)
                .WithMany(p => p.Productos)
                .HasForeignKey(e => e.PaisId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
        });

        // Configuración de TasaCambio
        modelBuilder.Entity<TasaCambio>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Tasa).HasPrecision(15, 6);
            entity.Property(e => e.FechaVigencia).HasColumnType("date");

            entity.HasOne(e => e.MonedaOrigen)
                .WithMany(m => m.TasasCambioOrigen)
                .HasForeignKey(e => e.MonedaOrigenId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.MonedaDestino)
                .WithMany(m => m.TasasCambioDestino)
                .HasForeignKey(e => e.MonedaDestinoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de OrdenImportacion
        modelBuilder.Entity<OrdenImportacion>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NumeroOrden).IsRequired().HasMaxLength(50);
            entity.Property(e => e.FOBTotal).HasPrecision(18, 4);
            entity.Property(e => e.Observaciones).HasMaxLength(500);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("GETUTCDATE()");
            entity.HasIndex(e => e.NumeroOrden).IsUnique();

            entity.HasOne(e => e.Importador)
                .WithMany(i => i.OrdenesImportacion)
                .HasForeignKey(e => e.ImportadorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Proveedor)
                .WithMany(p => p.OrdenesImportacion)
                .HasForeignKey(e => e.ProveedorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.PaisOrigen)
                .WithMany(p => p.OrdenesImportacion)
                .HasForeignKey(e => e.PaisOrigenId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Moneda)
                .WithMany(m => m.OrdenesImportacion)
                .HasForeignKey(e => e.MonedaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de DetalleProducto
        modelBuilder.Entity<DetalleProducto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Cantidad).HasPrecision(18, 4);
            entity.Property(e => e.PrecioUnitarioFOB).HasPrecision(18, 4);
            entity.Property(e => e.MargenDeseado).HasPrecision(10, 4);
            entity.Property(e => e.FOBSubtotal).HasPrecision(18, 4);

            entity.HasOne(e => e.OrdenImportacion)
                .WithMany(o => o.DetallesProducto)
                .HasForeignKey(e => e.OrdenImportacionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Producto)
                .WithMany(p => p.DetallesOrden)
                .HasForeignKey(e => e.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de GastoImportacion
        modelBuilder.Entity<GastoImportacion>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Monto).HasPrecision(18, 4);

            entity.HasOne(e => e.OrdenImportacion)
                .WithMany(o => o.GastosImportacion)
                .HasForeignKey(e => e.OrdenImportacionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Moneda)
                .WithMany(m => m.GastosImportacion)
                .HasForeignKey(e => e.MonedaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de ConfiguracionImpuestos
        modelBuilder.Entity<ConfiguracionImpuestos>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PorcentajeTasaServicioAduanal).HasPrecision(10, 4);
            entity.Property(e => e.PorcentajeITBISDefecto).HasPrecision(10, 4);
            entity.Property(e => e.PorcentajeArancelDefecto).HasPrecision(10, 4);
        });

        // Configuración de LandedCostResultado
        modelBuilder.Entity<LandedCostResultado>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FOBTotalLocal).HasPrecision(18, 4);
            entity.Property(e => e.FleteTotalLocal).HasPrecision(18, 4);
            entity.Property(e => e.SeguroTotalLocal).HasPrecision(18, 4);
            entity.Property(e => e.ArancelTotal).HasPrecision(18, 4);
            entity.Property(e => e.ImpuestoSelectivoTotal).HasPrecision(18, 4);
            entity.Property(e => e.TasaServicioAduanalTotal).HasPrecision(18, 4);
            entity.Property(e => e.ITBISTotal).HasPrecision(18, 4);
            entity.Property(e => e.GastosLocalesTotal).HasPrecision(18, 4);
            entity.Property(e => e.CostoTotalImportacion).HasPrecision(18, 4);

            entity.HasOne(e => e.OrdenImportacion)
                .WithOne(o => o.LandedCostResultado)
                .HasForeignKey<LandedCostResultado>(e => e.OrdenImportacionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.MonedaLocal)
                .WithMany()
                .HasForeignKey(e => e.MonedaLocalId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de LandedCostDetalle
        modelBuilder.Entity<LandedCostDetalle>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Cantidad).HasPrecision(18, 4);
            entity.Property(e => e.PrecioUnitarioFOB).HasPrecision(18, 4);
            entity.Property(e => e.FOBLocal).HasPrecision(18, 4);
            entity.Property(e => e.FleteAsignado).HasPrecision(18, 4);
            entity.Property(e => e.SeguroAsignado).HasPrecision(18, 4);
            entity.Property(e => e.CIF).HasPrecision(18, 4);
            entity.Property(e => e.Arancel).HasPrecision(18, 4);
            entity.Property(e => e.ImpuestoSelectivo).HasPrecision(18, 4);
            entity.Property(e => e.TasaServicioAduanal).HasPrecision(18, 4);
            entity.Property(e => e.ITBIS).HasPrecision(18, 4);
            entity.Property(e => e.GastosLocalesAsignados).HasPrecision(18, 4);
            entity.Property(e => e.CostoTotal).HasPrecision(18, 4);
            entity.Property(e => e.CostoUnitario).HasPrecision(18, 4);
            entity.Property(e => e.PrecioSugerido).HasPrecision(18, 4);
            entity.Property(e => e.MargenDeseado).HasPrecision(10, 4);

            entity.HasOne(e => e.LandedCostResultado)
                .WithMany(l => l.Detalles)
                .HasForeignKey(e => e.LandedCostResultadoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Producto)
                .WithMany()
                .HasForeignKey(e => e.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

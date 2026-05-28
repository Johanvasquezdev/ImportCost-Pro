using Application.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Contracts.Persistence;

// Expone las colecciones persistibles que Application necesita sin depender del DbContext concreto de Persistence.
public interface IImportCostDbContext
{
    DbSet<Pais> Paises { get; }
    DbSet<Moneda> Monedas { get; }
    DbSet<Importador> Importadores { get; }
    DbSet<Proveedor> Proveedores { get; }
    DbSet<Producto> Productos { get; }
    DbSet<CategoriaArancelaria> CategoriasArancelarias { get; }
    DbSet<TasaCambio> TasasCambio { get; }
    DbSet<OrdenImportacion> OrdenesImportacion { get; }
    DbSet<DetalleProducto> DetallesProducto { get; }
    DbSet<GastoImportacion> GastosImportacion { get; }
    DbSet<ConfiguracionImpuestos> ConfiguracionesImpuestos { get; }
    DbSet<LandedCostResultado> LandedCostResultados { get; }
    DbSet<LandedCostDetalle> LandedCostDetalles { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

using Microsoft.EntityFrameworkCore.Storage;
using Persistence.Common;
using Persistence.Entities;

namespace Persistence.Interfaces;

// Define el contrato para coordinar repositorios, guardado de cambios y transacciones.
public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    IGenericRepository<Pais> Paises { get; }
    IGenericRepository<Moneda> Monedas { get; }
    IGenericRepository<Importador> Importadores { get; }
    IGenericRepository<Proveedor> Proveedores { get; }
    IGenericRepository<Producto> Productos { get; }
    IGenericRepository<CategoriaArancelaria> CategoriasArancelarias { get; }
    IGenericRepository<TasaCambio> TasasCambio { get; }
    IGenericRepository<OrdenImportacion> OrdenesImportacion { get; }
    IGenericRepository<DetalleProducto> DetallesProducto { get; }
    IGenericRepository<GastoImportacion> GastosImportacion { get; }
    IGenericRepository<ConfiguracionImpuestos> ConfiguracionesImpuestos { get; }
    IGenericRepository<LandedCostResultado> LandedCostResultados { get; }
    IGenericRepository<LandedCostDetalle> LandedCostDetalles { get; }

    IGenericRepository<T> Repository<T>() where T : BaseEntity;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}

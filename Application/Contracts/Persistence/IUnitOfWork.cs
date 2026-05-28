using Microsoft.EntityFrameworkCore.Storage;
using Application.Common;
using Application.Entities;

namespace Application.Contracts.Persistence;

// Define el contrato para coordinar repositorios, guardado de cambios y transacciones.
public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    IPaisRepository Paises { get; }
    IMonedaRepository Monedas { get; }
    IImportadorRepository Importadores { get; }
    IProveedorRepository Proveedores { get; }
    IProductoRepository Productos { get; }
    ICategoriaArancelariaRepository CategoriasArancelarias { get; }
    ITasaCambioRepository TasasCambio { get; }
    IOrdenImportacionRepository OrdenesImportacion { get; }
    IDetalleProductoRepository DetallesProducto { get; }
    IGastoImportacionRepository GastosImportacion { get; }
    IConfiguracionImpuestosRepository ConfiguracionesImpuestos { get; }
    ILandedCostResultadoRepository LandedCostResultados { get; }
    ILandedCostDetalleRepository LandedCostDetalles { get; }

    IGenericRepository<T> Repository<T>() where T : BaseEntity;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}

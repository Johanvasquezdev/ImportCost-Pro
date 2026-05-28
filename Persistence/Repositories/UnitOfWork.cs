using Microsoft.EntityFrameworkCore.Storage;
using Application.Common;
using Application.Contracts.Persistence;
using Persistence.Context;
using Application.Entities;

namespace Persistence.Repositories;

// Agrupa repositorios y transacciones para confirmar cambios de persistencia de forma consistente.
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IPaisRepository Paises => Repository<PaisRepository, Pais, IPaisRepository>();
    public IMonedaRepository Monedas => Repository<MonedaRepository, Moneda, IMonedaRepository>();
    public IImportadorRepository Importadores => Repository<ImportadorRepository, Importador, IImportadorRepository>();
    public IProveedorRepository Proveedores => Repository<ProveedorRepository, Proveedor, IProveedorRepository>();
    public IProductoRepository Productos => Repository<ProductoRepository, Producto, IProductoRepository>();
    public ICategoriaArancelariaRepository CategoriasArancelarias => Repository<CategoriaArancelariaRepository, CategoriaArancelaria, ICategoriaArancelariaRepository>();
    public ITasaCambioRepository TasasCambio => Repository<TasaCambioRepository, TasaCambio, ITasaCambioRepository>();
    public IOrdenImportacionRepository OrdenesImportacion => Repository<OrdenImportacionRepository, OrdenImportacion, IOrdenImportacionRepository>();
    public IDetalleProductoRepository DetallesProducto => Repository<DetalleProductoRepository, DetalleProducto, IDetalleProductoRepository>();
    public IGastoImportacionRepository GastosImportacion => Repository<GastoImportacionRepository, GastoImportacion, IGastoImportacionRepository>();
    public IConfiguracionImpuestosRepository ConfiguracionesImpuestos => Repository<ConfiguracionImpuestosRepository, ConfiguracionImpuestos, IConfiguracionImpuestosRepository>();
    public ILandedCostResultadoRepository LandedCostResultados => Repository<LandedCostResultadoRepository, LandedCostResultado, ILandedCostResultadoRepository>();
    public ILandedCostDetalleRepository LandedCostDetalles => Repository<LandedCostDetalleRepository, LandedCostDetalle, ILandedCostDetalleRepository>();

    public IGenericRepository<T> Repository<T>() where T : BaseEntity
    {
        var entityType = typeof(T);

        if (!_repositories.ContainsKey(entityType))
        {
            _repositories[entityType] = new GenericRepository<T>(_context);
        }

        return (IGenericRepository<T>)_repositories[entityType];
    }

    // Obtiene una implementacion concreta de repositorio especifico para una entidad.
    private TInterface Repository<TRepository, TEntity, TInterface>()
        where TEntity : BaseEntity
        where TRepository : TInterface
    {
        var entityType = typeof(TInterface);

        if (!_repositories.ContainsKey(entityType))
        {
            _repositories[entityType] = Activator.CreateInstance(typeof(TRepository), _context)!;
        }

        return (TInterface)_repositories[entityType];
    }

    // Confirma en la base de datos los cambios acumulados en la unidad de trabajo.
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    // Inicia una transaccion para agrupar cambios que deben confirmarse juntos.
    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return _context.Database.BeginTransactionAsync(cancellationToken);
    }

    // Libera los recursos usados por el contexto y la unidad de trabajo.
    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }

    // Libera de forma asincronica los recursos usados por el contexto.
    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}

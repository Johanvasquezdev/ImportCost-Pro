using Microsoft.EntityFrameworkCore.Storage;
using Persistence.Common;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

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

    public IGenericRepository<Pais> Paises => Repository<Pais>();
    public IGenericRepository<Moneda> Monedas => Repository<Moneda>();
    public IGenericRepository<Importador> Importadores => Repository<Importador>();
    public IGenericRepository<Proveedor> Proveedores => Repository<Proveedor>();
    public IGenericRepository<Producto> Productos => Repository<Producto>();
    public IGenericRepository<CategoriaArancelaria> CategoriasArancelarias => Repository<CategoriaArancelaria>();
    public IGenericRepository<TasaCambio> TasasCambio => Repository<TasaCambio>();
    public IGenericRepository<OrdenImportacion> OrdenesImportacion => Repository<OrdenImportacion>();
    public IGenericRepository<DetalleProducto> DetallesProducto => Repository<DetalleProducto>();
    public IGenericRepository<GastoImportacion> GastosImportacion => Repository<GastoImportacion>();
    public IGenericRepository<ConfiguracionImpuestos> ConfiguracionesImpuestos => Repository<ConfiguracionImpuestos>();
    public IGenericRepository<LandedCostResultado> LandedCostResultados => Repository<LandedCostResultado>();
    public IGenericRepository<LandedCostDetalle> LandedCostDetalles => Repository<LandedCostDetalle>();

    public IGenericRepository<T> Repository<T>() where T : BaseEntity
    {
        var entityType = typeof(T);

        if (!_repositories.ContainsKey(entityType))
        {
            _repositories[entityType] = new GenericRepository<T>(_context);
        }

        return (IGenericRepository<T>)_repositories[entityType];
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

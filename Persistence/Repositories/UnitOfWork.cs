using Persistence.Context;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Coordina repositorios genericos y confirma los cambios del DbContext como una unidad.
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    // Devuelve un repositorio generico cacheado para la entidad solicitada.
    public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
    {
        var entityType = typeof(TEntity);
        if (_repositories.TryGetValue(entityType, out var repository))
        {
            return (IGenericRepository<TEntity>)repository;
        }

        var genericRepository = new GenericRepository<TEntity>(_context);
        _repositories[entityType] = genericRepository;

        return genericRepository;
    }

    // Persiste en base de datos todos los cambios pendientes del contexto.
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

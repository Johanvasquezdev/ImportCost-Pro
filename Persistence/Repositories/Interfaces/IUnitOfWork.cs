namespace Persistence.Repositories.Interfaces;

// Coordina la confirmacion atomica de cambios realizados por repositorios.
public interface IUnitOfWork
{
    IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

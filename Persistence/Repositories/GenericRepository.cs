using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Persistence.Common;
using Persistence.Context;
using Persistence.Interfaces;

namespace Persistence.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly DbSet<T> _dbSet;

    public GenericRepository(ImportCostDbContext context)
    {
        _dbSet = context.Set<T>();
    }

    public IQueryable<T> Query(bool includeInactive = false)
    {
        IQueryable<T> query = _dbSet;
        return includeInactive ? query : query.Where(entity => entity.EstaActivo);
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        return await Query(includeInactive).ToListAsync(cancellationToken);
    }

    public async Task<T?> GetByIdAsync(Guid id, bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        return await Query(includeInactive).FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        return await Query(includeInactive).Where(predicate).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(entities, cancellationToken);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void SoftDelete(T entity)
    {
        entity.EstaActivo = false;
        _dbSet.Update(entity);
    }
}

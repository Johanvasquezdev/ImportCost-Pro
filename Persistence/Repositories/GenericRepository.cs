using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Persistence.Common;
using Persistence.Context;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Define la clase GenericRepository y agrupa su comportamiento principal.
public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _dbSet = context.Set<T>();
    }

    // Ejecuta la operacion Query y devuelve el resultado correspondiente.
    public IQueryable<T> Query(bool includeInactive = false)
    {
        IQueryable<T> query = _dbSet;
        return includeInactive ? query : query.Where(entity => entity.Activo);
    }

    // Ejecuta la operacion GetAllAsync y devuelve el resultado correspondiente.
    public async Task<IReadOnlyList<T>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        return await Query(includeInactive).ToListAsync(cancellationToken);
    }

    // Ejecuta la operacion GetByIdAsync y devuelve el resultado correspondiente.
    public async Task<T?> GetByIdAsync(int id, bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        return await Query(includeInactive).FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    // Ejecuta la operacion FindAsync y devuelve el resultado correspondiente.
    public async Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        return await Query(includeInactive).Where(predicate).ToListAsync(cancellationToken);
    }

    // Ejecuta la operacion AddAsync y devuelve el resultado correspondiente.
    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    // Ejecuta la operacion AddRangeAsync y devuelve el resultado correspondiente.
    public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(entities, cancellationToken);
    }

    // Ejecuta la operacion Update y devuelve el resultado correspondiente.
    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    // Ejecuta la operacion SoftDelete y devuelve el resultado correspondiente.
    public void SoftDelete(T entity)
    {
        entity.Activo = false;
        _dbSet.Update(entity);
    }
}

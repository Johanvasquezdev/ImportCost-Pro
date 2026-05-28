using System.Linq.Expressions;
using Application.Common;

namespace Application.Contracts.Persistence;

// Define las operaciones basicas que cualquier repositorio de entidad debe ofrecer.
public interface IGenericRepository<T> where T : BaseEntity
{
    IQueryable<T> Query(bool includeInactive = false);
    Task<IReadOnlyList<T>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default);
    Task<T?> GetByIdAsync(int id, bool includeInactive = false, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, bool includeInactive = false, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);
    void SoftDelete(T entity);
}

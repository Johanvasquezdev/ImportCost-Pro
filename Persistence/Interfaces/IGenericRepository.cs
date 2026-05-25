using System.Linq.Expressions;
using Persistence.Common;

namespace Persistence.Interfaces;

public interface IGenericRepository<T> where T : BaseEntity
{
    IQueryable<T> Query(bool includeInactive = false);
    Task<IReadOnlyList<T>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default);
    Task<T?> GetByIdAsync(Guid id, bool includeInactive = false, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, bool includeInactive = false, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
    void Update(T entity);
    void SoftDelete(T entity);
}

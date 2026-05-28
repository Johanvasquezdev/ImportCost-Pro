using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Application.Common;
using Application.Contracts.Persistence;
using Persistence.Context;

namespace Persistence.Repositories;

// Implementa operaciones comunes de lectura, escritura y soft delete para cualquier entidad del dominio.
public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _dbSet = context.Set<T>();
    }

    // Construye una consulta base aplicando el filtro de activos cuando corresponde.
    public IQueryable<T> Query(bool includeInactive = false)
    {
        IQueryable<T> query = _dbSet;
        return includeInactive ? query : query.Where(entity => entity.Activo);
    }

    // Obtiene de forma asincronica todos los registros del repositorio.
    public async Task<IReadOnlyList<T>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        return await Query(includeInactive).ToListAsync(cancellationToken);
    }

    // Obtiene de forma asincronica una entidad por su identificador.
    public async Task<T?> GetByIdAsync(int id, bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        return await Query(includeInactive).FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    // Busca entidades que cumplan una condicion especifica.
    public async Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        return await Query(includeInactive).Where(predicate).ToListAsync(cancellationToken);
    }

    // Agrega una nueva entidad al contexto para persistirla al guardar cambios.
    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    // Agrega varias entidades al contexto para persistirlas en una misma unidad de trabajo.
    public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(entities, cancellationToken);
    }

    // Marca una entidad modificada para que Entity Framework actualice sus datos.
    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    // Elimina fisicamente una entidad cuando las reglas del negocio lo permiten.
    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }

    // Elimina fisicamente varias entidades dentro de una misma unidad de trabajo.
    public void RemoveRange(IEnumerable<T> entities)
    {
        _dbSet.RemoveRange(entities);
    }

    // Desactiva una entidad sin eliminarla fisicamente de la base de datos.
    public void SoftDelete(T entity)
    {
        entity.Activo = false;
        _dbSet.Update(entity);
    }
}

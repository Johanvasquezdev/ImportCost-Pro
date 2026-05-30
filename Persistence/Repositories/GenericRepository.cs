using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa operaciones basicas de acceso a datos reutilizables para entidades EF Core.
public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<TEntity> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    // Busca una entidad por su identificador primario.
    public async Task<TEntity?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    // Obtiene todas las entidades del conjunto consultado.
    public async Task<IReadOnlyList<TEntity>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    // Agrega una entidad al contexto sin confirmar cambios inmediatamente.
    public async Task AddAsync(TEntity entity)
    {
        await _dbSet.AddAsync(entity);
    }

    // Marca una entidad como modificada dentro del contexto.
    public void Update(TEntity entity)
    {
        _dbSet.Update(entity);
    }

    // Marca una entidad para eliminacion dentro del contexto.
    public void Remove(TEntity entity)
    {
        _dbSet.Remove(entity);
    }
}

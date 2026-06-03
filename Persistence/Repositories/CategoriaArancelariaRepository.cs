using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica de categorias arancelarias.
public class CategoriaArancelariaRepository : ICategoriaArancelariaRepository
{
    private readonly AppDbContext _context;

    public CategoriaArancelariaRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<CategoriaArancelaria?> GetByIdAsync(int id) =>
        _context.CategoriasArancelarias.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IReadOnlyList<CategoriaArancelaria>> GetAllAsync() =>
        await _context.CategoriasArancelarias.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync();

    public async Task<IReadOnlyList<CategoriaArancelaria>> GetActiveAsync() =>
        await _context.CategoriasArancelarias.AsNoTracking().Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync();

    public Task<bool> ExistsCodigoAsync(string codigo, int? excludeId = null) =>
        _context.CategoriasArancelarias.AnyAsync(c => c.Codigo == codigo && (!excludeId.HasValue || c.Id != excludeId.Value));

    public Task<bool> HasProductsAsync(int id) =>
        _context.Productos.AnyAsync(p => p.CategoriaArancelariaId == id);

    public Task AddAsync(CategoriaArancelaria entity) => _context.CategoriasArancelarias.AddAsync(entity).AsTask();

    public void Update(CategoriaArancelaria entity) => _context.CategoriasArancelarias.Update(entity);

    public void Remove(CategoriaArancelaria entity) => _context.CategoriasArancelarias.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

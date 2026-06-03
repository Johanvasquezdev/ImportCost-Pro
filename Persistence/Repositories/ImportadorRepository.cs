using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica de importadores.
public class ImportadorRepository : IImportadorRepository
{
    private readonly AppDbContext _context;

    public ImportadorRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Importador?> GetByIdAsync(int id) => _context.Importadores.Include(i => i.Pais).AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);

    public async Task<IReadOnlyList<Importador>> GetAllAsync() =>
        await _context.Importadores.Include(i => i.Pais).OrderBy(i => i.Nombre).AsNoTracking().ToListAsync();

    public async Task<IReadOnlyList<Importador>> GetActiveAsync() =>
        await _context.Importadores.Where(i => i.Activo).OrderBy(i => i.Nombre).AsNoTracking().ToListAsync();

    public Task<bool> ExistsRncAsync(string rnc, int? excludeId = null) =>
        _context.Importadores.AnyAsync(i => i.RNC == rnc && (!excludeId.HasValue || i.Id != excludeId.Value));

    public Task<bool> HasOrdersAsync(int id) =>
        _context.OrdenesImportacion.AnyAsync(o => o.ImportadorId == id);

    public Task AddAsync(Importador entity) => _context.Importadores.AddAsync(entity).AsTask();

    public void Update(Importador entity)
    {
        _context.Entry(entity).State = EntityState.Detached;
        _context.Importadores.Update(entity);
    }

    public void Remove(Importador entity) => _context.Importadores.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

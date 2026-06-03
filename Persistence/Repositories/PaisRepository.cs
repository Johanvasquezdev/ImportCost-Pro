using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica del catalogo de paises.
public class PaisRepository : IPaisRepository
{
    private readonly AppDbContext _context;

    public PaisRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Pais?> GetByIdAsync(int id) => _context.Paises.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IReadOnlyList<Pais>> GetAllAsync() =>
        await _context.Paises.OrderBy(p => p.Nombre).AsNoTracking().ToListAsync();

    public async Task<IReadOnlyList<Pais>> GetActiveAsync() =>
        await _context.Paises.Where(p => p.Activo).OrderBy(p => p.Nombre).AsNoTracking().ToListAsync();

    public Task<bool> ExistsCodigoIsoAsync(string codigoIso, int? excludeId = null) =>
        _context.Paises.AnyAsync(p => p.CodigoISO == codigoIso && (!excludeId.HasValue || p.Id != excludeId.Value));

    public async Task<bool> IsInUseAsync(int id) =>
        await _context.Proveedores.AnyAsync(p => p.PaisId == id) ||
        await _context.Productos.AnyAsync(p => p.PaisId == id) ||
        await _context.OrdenesImportacion.AnyAsync(o => o.PaisOrigenId == id);

    public Task AddAsync(Pais entity) => _context.Paises.AddAsync(entity).AsTask();

    public void Update(Pais entity) => _context.Paises.Update(entity);

    public void Remove(Pais entity) => _context.Paises.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

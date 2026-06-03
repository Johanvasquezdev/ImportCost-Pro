using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica de proveedores.
public class ProveedorRepository : IProveedorRepository
{
    private readonly AppDbContext _context;

    public ProveedorRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Proveedor?> GetByIdAsync(int id) =>
        _context.Proveedores.Include(p => p.Pais).Include(p => p.Moneda).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IReadOnlyList<Proveedor>> GetAllAsync() =>
        await _context.Proveedores.AsNoTracking().Include(p => p.Pais).Include(p => p.Moneda).OrderBy(p => p.Nombre).ToListAsync();

    public async Task<IReadOnlyList<Proveedor>> GetActiveAsync() =>
        await _context.Proveedores.AsNoTracking().Include(p => p.Pais).Include(p => p.Moneda).Where(p => p.Activo).OrderBy(p => p.Nombre).ToListAsync();

    public Task<bool> HasOrdersAsync(int id) =>
        _context.OrdenesImportacion.AnyAsync(o => o.ProveedorId == id);

    public Task AddAsync(Proveedor entity) => _context.Proveedores.AddAsync(entity).AsTask();

    public void Update(Proveedor entity) => _context.Proveedores.Update(entity);

    public void Remove(Proveedor entity) => _context.Proveedores.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

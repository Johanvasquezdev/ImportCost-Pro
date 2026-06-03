using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Persistence.Repositories;

// Implementa consultas y persistencia basica de productos.
public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context;

    public ProductoRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Producto?> GetByIdAsync(int id) =>
        _context.Productos.Include(p => p.CategoriaArancelaria).Include(p => p.Pais).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IReadOnlyList<Producto>> GetAllAsync() =>
        await _context.Productos.AsNoTracking().Include(p => p.CategoriaArancelaria).Include(p => p.Pais).OrderBy(p => p.Nombre).ToListAsync();

    public async Task<IReadOnlyList<Producto>> GetActiveAsync() =>
        await _context.Productos.AsNoTracking().Include(p => p.CategoriaArancelaria).Include(p => p.Pais).Where(p => p.Activo).OrderBy(p => p.Nombre).ToListAsync();

    public Task<bool> ExistsCodigoAsync(string codigo, int? excludeId = null) =>
        _context.Productos.AnyAsync(p => p.Codigo == codigo && (!excludeId.HasValue || p.Id != excludeId.Value));

    public Task<bool> HasOrderDetailsAsync(int id) =>
        _context.DetallesProducto.AnyAsync(d => d.ProductoId == id);

    public Task AddAsync(Producto entity) => _context.Productos.AddAsync(entity).AsTask();

    public void Update(Producto entity) => _context.Productos.Update(entity);

    public void Remove(Producto entity) => _context.Productos.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

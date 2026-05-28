using Persistence.Context;
using Persistence.Entities;
using Persistence.Interfaces;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de DetalleProducto usando Entity Framework Core.
public class DetalleProductoRepository : GenericRepository<DetalleProducto>, IDetalleProductoRepository
{
    public DetalleProductoRepository(AppDbContext context) : base(context)
    {
    }
}


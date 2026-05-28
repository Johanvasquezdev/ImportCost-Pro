using Persistence.Entities;

namespace Persistence.Interfaces;

// Define el contrato especifico para consultar y persistir Producto.
public interface IProductoRepository : IGenericRepository<Producto>
{
}


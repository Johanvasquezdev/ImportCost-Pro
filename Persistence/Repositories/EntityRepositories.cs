using Application.Contracts.Persistence;
using Application.Entities;
using Persistence.Context;

namespace Persistence.Repositories;

// Implementa el repositorio concreto de paises usando Entity Framework Core.
public class PaisRepository : GenericRepository<Pais>, IPaisRepository
{
    public PaisRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de monedas usando Entity Framework Core.
public class MonedaRepository : GenericRepository<Moneda>, IMonedaRepository
{
    public MonedaRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de importadores usando Entity Framework Core.
public class ImportadorRepository : GenericRepository<Importador>, IImportadorRepository
{
    public ImportadorRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de proveedores usando Entity Framework Core.
public class ProveedorRepository : GenericRepository<Proveedor>, IProveedorRepository
{
    public ProveedorRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de productos usando Entity Framework Core.
public class ProductoRepository : GenericRepository<Producto>, IProductoRepository
{
    public ProductoRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de categorias arancelarias usando Entity Framework Core.
public class CategoriaArancelariaRepository : GenericRepository<CategoriaArancelaria>, ICategoriaArancelariaRepository
{
    public CategoriaArancelariaRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de tasas de cambio usando Entity Framework Core.
public class TasaCambioRepository : GenericRepository<TasaCambio>, ITasaCambioRepository
{
    public TasaCambioRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de ordenes de importacion usando Entity Framework Core.
public class OrdenImportacionRepository : GenericRepository<OrdenImportacion>, IOrdenImportacionRepository
{
    public OrdenImportacionRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de detalles de productos usando Entity Framework Core.
public class DetalleProductoRepository : GenericRepository<DetalleProducto>, IDetalleProductoRepository
{
    public DetalleProductoRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de gastos de importacion usando Entity Framework Core.
public class GastoImportacionRepository : GenericRepository<GastoImportacion>, IGastoImportacionRepository
{
    public GastoImportacionRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de configuraciones de impuestos usando Entity Framework Core.
public class ConfiguracionImpuestosRepository : GenericRepository<ConfiguracionImpuestos>, IConfiguracionImpuestosRepository
{
    public ConfiguracionImpuestosRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de resultados oficiales de landed cost usando Entity Framework Core.
public class LandedCostResultadoRepository : GenericRepository<LandedCostResultado>, ILandedCostResultadoRepository
{
    public LandedCostResultadoRepository(AppDbContext context) : base(context)
    {
    }
}

// Implementa el repositorio concreto de detalles oficiales de landed cost usando Entity Framework Core.
public class LandedCostDetalleRepository : GenericRepository<LandedCostDetalle>, ILandedCostDetalleRepository
{
    public LandedCostDetalleRepository(AppDbContext context) : base(context)
    {
    }
}

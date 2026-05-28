using Application.Entities;

namespace Application.Contracts.Persistence;

// Define el contrato especifico para consultar y persistir paises.
public interface IPaisRepository : IGenericRepository<Pais>
{
}

// Define el contrato especifico para consultar y persistir monedas.
public interface IMonedaRepository : IGenericRepository<Moneda>
{
}

// Define el contrato especifico para consultar y persistir importadores.
public interface IImportadorRepository : IGenericRepository<Importador>
{
}

// Define el contrato especifico para consultar y persistir proveedores.
public interface IProveedorRepository : IGenericRepository<Proveedor>
{
}

// Define el contrato especifico para consultar y persistir productos.
public interface IProductoRepository : IGenericRepository<Producto>
{
}

// Define el contrato especifico para consultar y persistir categorias arancelarias.
public interface ICategoriaArancelariaRepository : IGenericRepository<CategoriaArancelaria>
{
}

// Define el contrato especifico para consultar y persistir tasas de cambio.
public interface ITasaCambioRepository : IGenericRepository<TasaCambio>
{
}

// Define el contrato especifico para consultar y persistir ordenes de importacion.
public interface IOrdenImportacionRepository : IGenericRepository<OrdenImportacion>
{
}

// Define el contrato especifico para consultar y persistir detalles de productos de ordenes.
public interface IDetalleProductoRepository : IGenericRepository<DetalleProducto>
{
}

// Define el contrato especifico para consultar y persistir gastos de importacion.
public interface IGastoImportacionRepository : IGenericRepository<GastoImportacion>
{
}

// Define el contrato especifico para consultar y persistir configuraciones de impuestos.
public interface IConfiguracionImpuestosRepository : IGenericRepository<ConfiguracionImpuestos>
{
}

// Define el contrato especifico para consultar y persistir resultados oficiales de landed cost.
public interface ILandedCostResultadoRepository : IGenericRepository<LandedCostResultado>
{
}

// Define el contrato especifico para consultar y persistir detalles oficiales de landed cost.
public interface ILandedCostDetalleRepository : IGenericRepository<LandedCostDetalle>
{
}

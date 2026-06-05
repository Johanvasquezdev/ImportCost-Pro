using Application.DTOs.Monedas;
using Persistence.Common;

namespace Application.DTOs.LandedCost;

public class LandedCostCalculoDataDto
{
    public int OrdenId { get; set; }
    public string NumeroOrden { get; set; } = string.Empty;
    public int MonedaId { get; set; }
    public DateTime FechaOrden { get; set; }
    public EstadoOrden Estado { get; set; }
    public int? MonedaLocalId { get; set; }
    public string MonedaLocalNombre { get; set; } = string.Empty;
    public string MonedaLocalCodigoISO { get; set; } = string.Empty;
    public LandedCostConfiguracionImpuestosDto? ConfiguracionImpuestos { get; set; }
    public ICollection<LandedCostDetalleCalculoDto> DetallesProducto { get; set; } = new List<LandedCostDetalleCalculoDto>();
    public ICollection<LandedCostGastoCalculoDto> GastosImportacion { get; set; } = new List<LandedCostGastoCalculoDto>();
}

public class LandedCostConfiguracionImpuestosDto
{
    public decimal PorcentajeTasaServicioAduanal { get; set; }
    public decimal PorcentajeITBISDefecto { get; set; }
    public decimal PorcentajeArancelDefecto { get; set; }
}

public class LandedCostDetalleCalculoDto
{
    public int DetalleId { get; set; }
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitarioFOB { get; set; }
    public decimal MargenDeseado { get; set; }
    public decimal Peso { get; set; }
    public decimal? Largo { get; set; }
    public decimal? Ancho { get; set; }
    public decimal? Alto { get; set; }
    public LandedCostCategoriaArancelariaDto? CategoriaArancelaria { get; set; }
}

public class LandedCostCategoriaArancelariaDto
{
    public decimal PorcentajeArancel { get; set; }
    public bool AplicaITBIS { get; set; }
    public bool AplicaImpuestoSelectivo { get; set; }
    public decimal PorcentajeImpuestoSelectivo { get; set; }
}

public class LandedCostGastoCalculoDto
{
    public int Id { get; set; }
    public TipoGasto Tipo { get; set; }
    public int MonedaId { get; set; }
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public MetodoDistribucion MetodoDistribucion { get; set; }
}

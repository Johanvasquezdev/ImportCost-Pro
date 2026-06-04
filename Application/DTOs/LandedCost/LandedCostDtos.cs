using Application.DTOs.Monedas;
using Persistence.Common;

namespace Application.DTOs.LandedCost;

// Transporta el resumen del calculo de landed cost de una orden de importacion.
public class LandedCostResumenDto
{
    public int OrdenId { get; set; }
    public string NumeroOrden { get; set; } = string.Empty;
    public string MonedaLocal { get; set; } = string.Empty;
    public string MonedaIsoCode { get; set; } = string.Empty;
    public int MonedaLocalId { get; set; }
    public bool EsOficial { get; set; }

    public decimal FOBTotalLocal { get; set; }
    public decimal FleteTotalLocal { get; set; }
    public decimal SeguroTotalLocal { get; set; }
    public decimal ArancelTotal { get; set; }
    public decimal ImpuestoSelectivoTotal { get; set; }
    public decimal TasaServicioAduanalTotal { get; set; }
    public decimal ITBISTotal { get; set; }
    public decimal GastosLocalesTotal { get; set; }
    public decimal CostoTotalImportacion { get; set; }
    public decimal TasaCambioOrdenUsada { get; set; }
    public decimal PorcentajeTasaServicioAduanalAplicado { get; set; }
    public decimal PorcentajeITBISAplicado { get; set; }
    public decimal PorcentajeArancelDefectoAplicado { get; set; }
    public ICollection<LandedCostGastoAplicadoDto> Gastos { get; set; } = new List<LandedCostGastoAplicadoDto>();
    public ICollection<LandedCostDetalleProductoDto> Productos { get; set; } = new List<LandedCostDetalleProductoDto>();
}

// Transporta el snapshot de cada gasto utilizado en el calculo oficial.
public class LandedCostGastoAplicadoDto
{
    public int GastoImportacionId { get; set; }
    public TipoGasto Tipo { get; set; }
    public int MonedaId { get; set; }
    public decimal MontoOriginal { get; set; }
    public DateTime Fecha { get; set; }
    public MetodoDistribucion MetodoDistribucion { get; set; }
    public decimal TasaCambioUsada { get; set; }
    public decimal MontoLocal { get; set; }
}

// Transporta el detalle del costo calculado para cada producto incluido en el landed cost.
public class LandedCostDetalleProductoDto
{
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;

    public decimal Cantidad { get; set; }
    public decimal PrecioUnitarioFOB { get; set; }
    public decimal FOBLocal { get; set; }
    public decimal FleteAsignado { get; set; }
    public decimal SeguroAsignado { get; set; }
    public decimal CIF { get; set; }
    public decimal Arancel { get; set; }
    public decimal ImpuestoSelectivo { get; set; }
    public decimal TasaServicioAduanal { get; set; }
    public decimal ITBIS { get; set; }
    public decimal GastosLocalesAsignados { get; set; }
    public decimal CostoTotal { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal PrecioSugerido { get; set; }
    public decimal MargenDeseado { get; set; }
    public decimal PorcentajeArancelAplicado { get; set; }
    public decimal PorcentajeITBISAplicado { get; set; }
    public decimal PorcentajeImpuestoSelectivoAplicado { get; set; }
    public decimal PorcentajeTasaServicioAduanalAplicado { get; set; }
}

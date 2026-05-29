using Application.Common;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.LandedCost;

// Transporta el resumen del calculo de landed cost de una orden de importacion.
public class LandedCostResumenDto
{
    [Required(ErrorMessage = "El identificador de la orden es requerido.")]
    public int OrdenId { get; set; }

    [Required(ErrorMessage = "El número de orden es requerido.")]
    [StringLength(50, ErrorMessage = "El número de orden no puede superar 50 caracteres.")]
    public string NumeroOrden { get; set; } = string.Empty;

    [Required(ErrorMessage = "La moneda local es requerida.")]
    [StringLength(100, ErrorMessage = "El nombre de la moneda no puede superar 100 caracteres.")]
    public string MonedaLocal { get; set; } = string.Empty;
    public int MonedaLocalId { get; set; }

    [Required(ErrorMessage = "La bandera de oficialidad es requerida.")]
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

    [Required(ErrorMessage = "El detalle de productos es requerido.")]
    public ICollection<LandedCostDetalleProductoDto> Productos { get; set; } = new List<LandedCostDetalleProductoDto>();
}

// Transporta el detalle del costo calculado para cada producto incluido en el landed cost.
public class LandedCostDetalleProductoDto
{
    [Required(ErrorMessage = "El producto es requerido.")]
    public int ProductoId { get; set; }

    [Required(ErrorMessage = "El nombre del producto es requerido.")]
    [StringLength(200, ErrorMessage = "El nombre no puede superar 200 caracteres.")]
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

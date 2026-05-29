using Application.Common;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.LandedCost;

// Transporta el resumen del calculo de landed cost de una orden de importacion.
public class LandedCostResumenDto
{
    [Required(ErrorMessage = "El identificador de la orden es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador de la orden debe ser mayor que 0.")]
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

    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal FOBTotalLocal { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal FleteTotalLocal { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal SeguroTotalLocal { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal ArancelTotal { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal ImpuestoSelectivoTotal { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal TasaServicioAduanalTotal { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal ITBISTotal { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal GastosLocalesTotal { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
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
    [Range(1, int.MaxValue, ErrorMessage = "El identificador del producto debe ser mayor que 0.")]
    public int ProductoId { get; set; }

    [Required(ErrorMessage = "El nombre del producto es requerido.")]
    [StringLength(200, ErrorMessage = "El nombre no puede superar 200 caracteres.")]
    public string ProductoNombre { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")]
    public decimal Cantidad { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser mayor o igual que 0.")]
    public decimal PrecioUnitarioFOB { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal FOBLocal { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal FleteAsignado { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal SeguroAsignado { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal CIF { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal Arancel { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal ImpuestoSelectivo { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal TasaServicioAduanal { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal ITBIS { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal GastosLocalesAsignados { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal CostoTotal { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal CostoUnitario { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual que 0.")]
    public decimal PrecioSugerido { get; set; }
    [Range(0, 99.99, ErrorMessage = "El margen debe ser mayor o igual que 0 y menor que 100.")]
    public decimal MargenDeseado { get; set; }
    public decimal PorcentajeArancelAplicado { get; set; }
    public decimal PorcentajeITBISAplicado { get; set; }
    public decimal PorcentajeImpuestoSelectivoAplicado { get; set; }
    public decimal PorcentajeTasaServicioAduanalAplicado { get; set; }
}

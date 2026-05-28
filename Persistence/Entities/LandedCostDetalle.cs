using Persistence.Common;

namespace Persistence.Entities;

// Representa el desglose del landed cost calculado para cada producto de una orden.
public class LandedCostDetalle : BaseEntity
{
    public int LandedCostResultadoId { get; set; }
    public int ProductoId { get; set; }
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

    public LandedCostResultado? LandedCostResultado { get; set; }
    public Producto? Producto { get; set; }
}

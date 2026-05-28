using Persistence.Common;

namespace Persistence.Entities;

// Define la clase LandedCostResultado y agrupa su comportamiento principal.
public class LandedCostResultado : BaseEntity
{
    public int OrdenImportacionId { get; set; }
    public int MonedaLocalId { get; set; }
    public decimal FOBTotalLocal { get; set; }
    public decimal FleteTotalLocal { get; set; }
    public decimal SeguroTotalLocal { get; set; }
    public decimal ArancelTotal { get; set; }
    public decimal ImpuestoSelectivoTotal { get; set; }
    public decimal TasaServicioAduanalTotal { get; set; }
    public decimal ITBISTotal { get; set; }
    public decimal GastosLocalesTotal { get; set; }
    public decimal CostoTotalImportacion { get; set; }
    public DateTime FechaCalculo { get; set; }

    public OrdenImportacion? OrdenImportacion { get; set; }
    public Moneda? MonedaLocal { get; set; }
    public ICollection<LandedCostDetalle> Detalles { get; set; } = new List<LandedCostDetalle>();
}

// Define la clase LandedCostDetalle y agrupa su comportamiento principal.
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

    public LandedCostResultado? LandedCostResultado { get; set; }
    public Producto? Producto { get; set; }
}

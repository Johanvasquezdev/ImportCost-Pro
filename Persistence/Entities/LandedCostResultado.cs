using Persistence.Common;

namespace Persistence.Entities;

// Representa el resultado oficial del calculo de costo de importacion de una orden.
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
    public decimal TasaCambioOrdenUsada { get; set; }
    public decimal PorcentajeTasaServicioAduanalAplicado { get; set; }
    public decimal PorcentajeITBISAplicado { get; set; }
    public decimal PorcentajeArancelDefectoAplicado { get; set; }
    public DateTime FechaCalculo { get; set; }

    public OrdenImportacion? OrdenImportacion { get; set; }
    public Moneda? MonedaLocal { get; set; }
    public ICollection<LandedCostDetalle> Detalles { get; set; } = new List<LandedCostDetalle>();
    public ICollection<LandedCostGastoDetalle> Gastos { get; set; } = new List<LandedCostGastoDetalle>();
}

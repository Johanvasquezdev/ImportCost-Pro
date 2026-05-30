using Persistence.Common;

namespace Persistence.Entities;

// Representa el snapshot historico de cada gasto usado en un calculo oficial de landed cost.
public class LandedCostGastoDetalle : BaseEntity
{
    public int LandedCostResultadoId { get; set; }
    public int GastoImportacionId { get; set; }
    public TipoGasto Tipo { get; set; }
    public int MonedaId { get; set; }
    public decimal MontoOriginal { get; set; }
    public DateTime Fecha { get; set; }
    public MetodoDistribucion MetodoDistribucion { get; set; }
    public decimal TasaCambioUsada { get; set; }
    public decimal MontoLocal { get; set; }

    public LandedCostResultado? LandedCostResultado { get; set; }
    public Moneda? Moneda { get; set; }
}

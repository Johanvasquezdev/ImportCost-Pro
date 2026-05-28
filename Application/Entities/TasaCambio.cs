using Application.Common;

namespace Application.Entities;

// Representa una tasa de conversion entre dos monedas vigente para calculos de importacion.
public class TasaCambio : BaseEntity
{
    public int MonedaOrigenId { get; set; }
    public int MonedaDestinoId { get; set; }
    public decimal Tasa { get; set; }
    public DateTime FechaVigencia { get; set; }
    public bool Activa { get => Activo; set => Activo = value; }

    public Moneda? MonedaOrigen { get; set; }
    public Moneda? MonedaDestino { get; set; }
    public ICollection<LandedCostResultado> LandedCostResultados { get; set; } = new List<LandedCostResultado>();
}

using Application.Common;

namespace Persistence.Entities;

public class TasaCambio
{
    public int Id { get; set; }
    public int MonedaOrigenId { get; set; }
    public int MonedaDestinoId { get; set; }
    public decimal Tasa { get; set; }
    public DateTime FechaVigencia { get; set; }
    public bool Activa { get; set; }

    public Moneda? MonedaOrigen { get; set; }
    public Moneda? MonedaDestino { get; set; }
    public ICollection<LandedCostResultado> LandedCostResultados { get; set; } = new List<LandedCostResultado>();
}

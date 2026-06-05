using Persistence.Common;

namespace Persistence.Entities;

public class GastoImportacion : BaseEntity
{
    public int OrdenImportacionId { get; set; }
    public TipoGasto Tipo { get; set; }
    public int MonedaId { get; set; }
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public MetodoDistribucion MetodoDistribucion { get; set; }

    public OrdenImportacion? OrdenImportacion { get; set; }
    public Moneda? Moneda { get; set; }
}

using Persistence.Common;

namespace Persistence.Entities;

// Define la clase GastoImportacion y agrupa su comportamiento principal.
public class GastoImportacion : BaseEntity
{
    public int OrdenImportacionId { get; set; }
    public TipoGasto Tipo { get; set; }
    public int MonedaId { get; set; }
    public decimal Monto { get; set; }
    public MetodoDistribucion MetodoDistribucion { get; set; }

    public OrdenImportacion? OrdenImportacion { get; set; }
    public Moneda? Moneda { get; set; }
}

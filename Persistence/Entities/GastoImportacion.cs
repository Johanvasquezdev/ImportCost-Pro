using Application.Common;
using Persistence.Common;

namespace Persistence.Entities;

// Representa un gasto asociado a una orden, como flete, seguro, almacenaje o cargos aduanales.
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

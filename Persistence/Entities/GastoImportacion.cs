using Application.Common;

namespace Persistence.Entities;

public class GastoImportacion
{
    public int Id { get; set; }
    public int OrdenImportacionId { get; set; }
    public TipoGasto Tipo { get; set; }
    public int MonedaId { get; set; }
    public decimal Monto { get; set; }
    public MetodoDistribucion MetodoDistribucion { get; set; }

    public OrdenImportacion? OrdenImportacion { get; set; }
    public Moneda? Moneda { get; set; }
}

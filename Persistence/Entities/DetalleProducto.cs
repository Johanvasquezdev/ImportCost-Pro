using Persistence.Common;

namespace Persistence.Entities;

// Representa la linea de producto dentro de una orden y calcula cantidades, costos FOB y prorrateos.
public class DetalleProducto : BaseEntity
{
    public int OrdenImportacionId { get; set; }
    public int ProductoId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitarioFOB { get; set; }
    public decimal MargenDeseado { get; set; }
    public decimal FOBSubtotal { get; set; }

    public OrdenImportacion? OrdenImportacion { get; set; }
    public Producto? Producto { get; set; }
}

using Persistence.Common;

namespace Persistence.Entities;

// Representa una orden de importacion que agrupa proveedor, importador, productos, gastos y estado operativo.
public class OrdenImportacion : BaseEntity
{
    public string NumeroOrden { get; set; } = string.Empty;
    public int ImportadorId { get; set; }
    public int ProveedorId { get; set; }
    public int PaisOrigenId { get; set; }
    public int MonedaId { get; set; }
    public DateTime FechaOrden { get; set; }
    public string ModalidadTransporte { get; set; } = string.Empty;
    public decimal FOBTotal { get; set; }
    public EstadoOrden Estado { get; set; }
    public string? Observaciones { get; set; }
    public bool TieneCalculoOficial { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }

    public Importador? Importador { get; set; }
    public Proveedor? Proveedor { get; set; }
    public Pais? PaisOrigen { get; set; }
    public Moneda? Moneda { get; set; }
    public ICollection<DetalleProducto> DetallesProducto { get; set; } = new List<DetalleProducto>();
    public ICollection<GastoImportacion> GastosImportacion { get; set; } = new List<GastoImportacion>();
    public LandedCostResultado? LandedCostResultado { get; set; }
}

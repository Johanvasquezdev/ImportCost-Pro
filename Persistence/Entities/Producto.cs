using Persistence.Common;

namespace Persistence.Entities;

// Representa una mercancia importable con su referencia, costo FOB y categoria arancelaria.
public class Producto : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int CategoriaArancelariaId { get; set; }
    public int? PaisId { get; set; }
    public UnidadMedida UnidadMedida { get; set; }
    public decimal Peso { get; set; }
    public decimal? Largo { get; set; }
    public decimal? Ancho { get; set; }
    public decimal? Alto { get; set; }

    public CategoriaArancelaria? CategoriaArancelaria { get; set; }
    public Pais? Pais { get; set; }
    public ICollection<DetalleProducto> DetallesOrden { get; set; } = new List<DetalleProducto>();
    public ICollection<LandedCostDetalle> LandedCostDetalles { get; set; } = new List<LandedCostDetalle>();
}

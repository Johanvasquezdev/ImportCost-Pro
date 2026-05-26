using Application.Common;

namespace Persistence.Entities;

public class Producto
{
    public int Id { get; set; }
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
    public bool Activo { get; set; }

    public CategoriaArancelaria? CategoriaArancelaria { get; set; }
    public Pais? Pais { get; set; }
    public ICollection<DetalleProducto> DetallesOrden { get; set; } = new List<DetalleProducto>();
}

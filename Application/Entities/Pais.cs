using Application.Common;

namespace Application.Entities;

// Representa un pais usado como origen, destino o referencia dentro de las operaciones de importacion.
public class Pais : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;

    public ICollection<Proveedor> Proveedores { get; set; } = new List<Proveedor>();
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    public ICollection<OrdenImportacion> OrdenesImportacion { get; set; } = new List<OrdenImportacion>();
}

namespace Persistence.Entities;

public class Pais
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public bool Activo { get; set; }

    public ICollection<Proveedor> Proveedores { get; set; } = new List<Proveedor>();
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    public ICollection<OrdenImportacion> OrdenesImportacion { get; set; } = new List<OrdenImportacion>();
}

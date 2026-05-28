using Persistence.Common;

namespace Persistence.Entities;

// Define la clase Proveedor y agrupa su comportamiento principal.
public class Proveedor : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public int PaisId { get; set; }
    public int MonedaId { get; set; }
    public string? Contacto { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }

    public Pais? Pais { get; set; }
    public Moneda? Moneda { get; set; }
    public ICollection<OrdenImportacion> OrdenesImportacion { get; set; } = new List<OrdenImportacion>();
}

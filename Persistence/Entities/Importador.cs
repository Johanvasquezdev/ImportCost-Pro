using Persistence.Common;

namespace Persistence.Entities;

// Representa la empresa o persona que importa mercancias dentro del sistema aduanero.
public class Importador : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string RNC { get; set; } = string.Empty;
    public int PaisId { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }

    public Pais? Pais { get; set; }
    public ICollection<OrdenImportacion> OrdenesImportacion { get; set; } = new List<OrdenImportacion>();
}

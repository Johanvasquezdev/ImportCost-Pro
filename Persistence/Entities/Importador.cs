namespace Persistence.Entities;

public class Importador
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string RNC { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }
    public bool Activo { get; set; }

    public ICollection<OrdenImportacion> OrdenesImportacion { get; set; } = new List<OrdenImportacion>();
}

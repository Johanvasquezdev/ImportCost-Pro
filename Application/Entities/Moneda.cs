using Application.Common;

namespace Application.Entities;

// Representa una moneda del sistema, incluyendo su codigo ISO, simbolo y si es la moneda local.
public class Moneda : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public string Simbolo { get; set; } = string.Empty;
    public bool EsMonedaLocal { get; set; }
    public bool Activa { get => Activo; set => Activo = value; }

    public ICollection<Proveedor> Proveedores { get; set; } = new List<Proveedor>();
    public ICollection<OrdenImportacion> OrdenesImportacion { get; set; } = new List<OrdenImportacion>();
    public ICollection<GastoImportacion> GastosImportacion { get; set; } = new List<GastoImportacion>();
    public ICollection<TasaCambio> TasasCambioOrigen { get; set; } = new List<TasaCambio>();
    public ICollection<TasaCambio> TasasCambioDestino { get; set; } = new List<TasaCambio>();
}

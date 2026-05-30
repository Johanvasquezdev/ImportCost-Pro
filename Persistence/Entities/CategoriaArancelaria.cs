using Persistence.Common;

namespace Persistence.Entities;

// Representa la categoria fiscal que define aranceles e impuestos aplicables a productos importados.
public class CategoriaArancelaria : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public decimal PorcentajeArancel { get; set; }
    public bool AplicaITBIS { get; set; }
    public decimal PorcentajeITBIS { get; set; }
    public bool AplicaImpuestoSelectivo { get; set; }
    public decimal PorcentajeImpuestoSelectivo { get; set; }
    public bool Activa { get => Activo; set => Activo = value; }

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}

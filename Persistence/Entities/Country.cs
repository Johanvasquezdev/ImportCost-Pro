using Persistence.Common;

namespace Persistence.Entities;

public class Country : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string CodigoIso { get; set; } = string.Empty;

    public ICollection<Importer> Importers { get; set; } = new List<Importer>();
    public ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
    public ICollection<ImportOrder> ImportOrders { get; set; } = new List<ImportOrder>();
}

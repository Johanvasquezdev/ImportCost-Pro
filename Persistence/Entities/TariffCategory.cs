using Persistence.Common;

namespace Persistence.Entities;

public class TariffCategory : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal TariffPercentage { get; set; }
    public decimal ItbisPercentage { get; set; }
    public decimal SelectiveTaxPercentage { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}

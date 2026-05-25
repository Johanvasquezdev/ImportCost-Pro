using Persistence.Common;

namespace Persistence.Entities;

public class Supplier : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? TaxIdentification { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public Guid CountryId { get; set; }
    public Country? Country { get; set; }

    public Guid MainCurrencyId { get; set; }
    public Currency? MainCurrency { get; set; }

    public ICollection<ImportOrder> ImportOrders { get; set; } = new List<ImportOrder>();
}

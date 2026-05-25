using Persistence.Common;

namespace Persistence.Entities;

public class ImportOrder : BaseEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public DateOnly OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal InternationalFreight { get; set; }
    public decimal InternationalInsurance { get; set; }
    public decimal ProfitMarginPercentage { get; set; }

    public Guid ImporterId { get; set; }
    public Importer? Importer { get; set; }

    public Guid SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public Guid OriginCountryId { get; set; }
    public Country? OriginCountry { get; set; }

    public Guid CurrencyId { get; set; }
    public Currency? Currency { get; set; }

    public ICollection<OrderDetail> Details { get; set; } = new List<OrderDetail>();
    public ICollection<ImportExpense> Expenses { get; set; } = new List<ImportExpense>();
    public ICollection<LandedCostResult> LandedCostResults { get; set; } = new List<LandedCostResult>();
}

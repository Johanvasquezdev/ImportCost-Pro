using Persistence.Common;

namespace Persistence.Entities;

public class ImportExpense : BaseEntity
{
    public Guid ImportOrderId { get; set; }
    public ImportOrder? ImportOrder { get; set; }

    public string ExpenseType { get; set; } = string.Empty;
    public string DistributionMethod { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Amount { get; set; }
    public DateOnly ExpenseDate { get; set; }

    public Guid CurrencyId { get; set; }
    public Currency? Currency { get; set; }
}

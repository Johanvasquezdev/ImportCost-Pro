using Persistence.Common;

namespace Persistence.Entities;

public class Currency : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string CodigoIso { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public bool IsLocalCurrency { get; set; }

    public ICollection<ExchangeRate> OriginExchangeRates { get; set; } = new List<ExchangeRate>();
    public ICollection<ExchangeRate> DestinationExchangeRates { get; set; } = new List<ExchangeRate>();
    public ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
    public ICollection<ImportOrder> ImportOrders { get; set; } = new List<ImportOrder>();
    public ICollection<ImportExpense> ImportExpenses { get; set; } = new List<ImportExpense>();
}

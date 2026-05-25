using Persistence.Common;

namespace Persistence.Entities;

public class ExchangeRate : BaseEntity
{
    public Guid OriginCurrencyId { get; set; }
    public Currency? OriginCurrency { get; set; }

    public Guid DestinationCurrencyId { get; set; }
    public Currency? DestinationCurrency { get; set; }

    public DateOnly EffectiveDate { get; set; }
    public decimal Rate { get; set; }
}

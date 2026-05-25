using Persistence.Common;

namespace Persistence.Entities;

public class TaxConfiguration : BaseEntity
{
    public decimal GeneralItbisPercentage { get; set; }
    public decimal CustomsServiceFeePercentage { get; set; }
    public DateOnly EffectiveDate { get; set; }
}

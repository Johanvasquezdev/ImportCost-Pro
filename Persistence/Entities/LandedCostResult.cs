using Persistence.Common;

namespace Persistence.Entities;

public class LandedCostResult : BaseEntity
{
    public Guid ImportOrderId { get; set; }
    public ImportOrder? ImportOrder { get; set; }

    public Guid OrderDetailId { get; set; }
    public OrderDetail? OrderDetail { get; set; }

    public decimal FobLocalAmount { get; set; }
    public decimal AllocatedFreight { get; set; }
    public decimal AllocatedInsurance { get; set; }
    public decimal AllocatedExpenses { get; set; }
    public decimal CifAmount { get; set; }
    public decimal TariffAmount { get; set; }
    public decimal SelectiveTaxAmount { get; set; }
    public decimal CustomsServiceFeeAmount { get; set; }
    public decimal ItbisAmount { get; set; }
    public decimal TotalImportedCost { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SuggestedSalePrice { get; set; }
    public DateTime CalculatedAt { get; set; }
}

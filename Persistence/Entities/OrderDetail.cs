using Persistence.Common;

namespace Persistence.Entities;

public class OrderDetail : BaseEntity
{
    public Guid ImportOrderId { get; set; }
    public ImportOrder? ImportOrder { get; set; }

    public Guid ProductId { get; set; }
    public Product? Product { get; set; }

    public decimal Quantity { get; set; }
    public decimal UnitFobPrice { get; set; }
    public decimal TotalFob { get; set; }

    public LandedCostResult? LandedCostResult { get; set; }
}

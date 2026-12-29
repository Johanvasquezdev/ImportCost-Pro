using System.ComponentModel.DataAnnotations;

namespace ImportCost_Pro.Features.Accounts;

public sealed class QuoteInput
{
    [Required,StringLength(250)] public string Name {get;set;}="";
    [StringLength(250)] public string? Category {get;set;}
    [Required,RegularExpression("^[A-Z]{3}$")] public string PurchaseCurrency {get;set;}="";
    [Required,RegularExpression("^[A-Z]{3}$")] public string DestinationCurrency {get;set;}="";
    [Required,RegularExpression("^[A-Z]{2}$")] public string Destination {get;set;}="";
    [RegularExpression("^[A-Z]{2}$")] public string? Origin {get;set;}
    [Required,Range(typeof(decimal),"0","100000000")] public decimal? Price {get;set;}
    [Required,Range(typeof(decimal),"0.000000001","1000000000")] public decimal? Exchange {get;set;}
    [Range(typeof(decimal),"0","1000000000")] public decimal? DirectFreight {get;set;}
    [Range(typeof(decimal),"0","1000000000")] public decimal? DirectFees {get;set;}
    [Range(typeof(decimal),"0","1000000000")] public decimal? DirectTax {get;set;}
    [Range(typeof(decimal),"0.000001","1000000")] public decimal? Weight {get;set;}
    [Range(typeof(decimal),"1","1000000000")] public decimal? Divisor {get;set;}
    [Range(typeof(decimal),"0.01","10000")] public decimal? Length {get;set;}
    [Range(typeof(decimal),"0.01","10000")] public decimal? Width {get;set;}
    [Range(typeof(decimal),"0.01","10000")] public decimal? Height {get;set;}
    [Range(typeof(decimal),"0","1000000000")] public decimal? CourierRate {get;set;}
    [Range(typeof(decimal),"0","1000000000")] public decimal? CourierQuote {get;set;}
    [Range(typeof(decimal),"0","1000000000")] public decimal? CourierFees {get;set;}
    [Range(typeof(decimal),"0","1000000000")] public decimal? CourierTax {get;set;}

    public SavedQuote? Build(Guid userId)
    {
        if(Price is null || Exchange is null || string.IsNullOrWhiteSpace(Name)) return null;
        var rate=PurchaseCurrency==DestinationCurrency?1m:Exchange.Value;
        var dims=new decimal?[]{Length,Width,Height};
        decimal? billable=null;
        if(Weight.HasValue && (dims.All(x=>x==null)||dims.All(x=>x.HasValue)) && Divisor is >0)
            billable=dims[0]==null ? Weight.Value : Math.Max(Weight.Value,Length!.Value*Width!.Value*Height!.Value/Divisor.Value);
        var freight=CourierQuote ?? (billable.HasValue && CourierRate.HasValue?billable.Value*CourierRate.Value:null);
        var product=Price.Value*rate;
        decimal? subtotal(decimal? shipping,decimal? fees)=>shipping.HasValue&&fees.HasValue?product+shipping.Value+fees.Value:null;
        var direct=subtotal(DirectFreight,DirectFees);var courier=subtotal(freight,CourierFees);
        if((!direct.HasValue&&!courier.HasValue)||direct>1000000000000m||courier>1000000000000m||product>1000000000000m)return null;
        return new SavedQuote {
            UserId=userId,Name=Name.Trim(),Category=Category?.Trim(),PurchaseCurrency=PurchaseCurrency,DestinationCurrency=DestinationCurrency,Destination=Destination,Origin=Origin,
            Price=Price.Value,Exchange=rate,DirectFreight=DirectFreight,DirectFees=DirectFees,DirectTax=DirectTax,
            Weight=Weight,Divisor=Divisor,Length=Length,Width=Width,Height=Height,CourierRate=CourierRate,CourierQuote=CourierQuote,CourierFees=CourierFees,CourierTax=CourierTax,
            DirectTotal=direct.HasValue&&DirectTax.HasValue?direct+DirectTax:null,
            CourierTotal=courier.HasValue&&CourierTax.HasValue?courier+CourierTax:null
        };
    }
    public static QuoteInput FromSaved(SavedQuote q)=>new()
    {
        Name=q.Name,Category=q.Category,PurchaseCurrency=q.PurchaseCurrency,DestinationCurrency=q.DestinationCurrency,Destination=q.Destination,Origin=q.Origin,
        Price=q.Price,Exchange=q.Exchange,DirectFreight=q.DirectFreight,DirectFees=q.DirectFees,DirectTax=q.DirectTax,
        Weight=q.Weight,Divisor=q.Divisor,Length=q.Length,Width=q.Width,Height=q.Height,CourierRate=q.CourierRate,CourierQuote=q.CourierQuote,CourierFees=q.CourierFees,CourierTax=q.CourierTax
    };
}

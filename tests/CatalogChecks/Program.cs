using System.Net;
using System.Text;
using ImportCost_Pro.Features.PersonalImport;
using Microsoft.Extensions.Configuration;

void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
const string ebay="https://www.ebay.com/itm/synthetic/358491491783?mkcid=1";
const string amazon="https://www.amazon.com/synthetic/dp/B0GKSGYKXT?ref_=foo";
Check(CatalogIds.Parse(ebay)?.CanonicalUrl=="https://www.ebay.com/itm/358491491783","canonical exact eBay identifier");
Check(CatalogIds.Parse(amazon)?.Id=="B0GKSGYKXT","canonical exact Amazon identifier");
Check(CatalogIds.Parse(ebay+"&var=123456789012")?.Variation=="123456789012","explicit variation recognized");
foreach(var u in new[]{"https://www.amazon.com.evil.com/dp/B0GKSGYKXT","http://www.amazon.com/dp/B0GKSGYKXT","https://x@www.amazon.com/dp/B0GKSGYKXT","https://www.amazon.com:1234/dp/B0GKSGYKXT","https://www.amazon.com/s?k=B0GKSGYKXT","https://www.ebay.com/itm/358491491783?var=bad","https://www.ebay.com/itm/358491491783?var=123456789012&var=123456789013","https://a.co/d/foo"}) Check(CatalogIds.Parse(u)==null,"reject unsupported URL "+u);
var settings=new Dictionary<string,string?>{
 ["Catalog:eBay:Enabled"]="true",["Catalog:eBay:WrittenUseApproved"]="true",["Catalog:eBay:ClientId"]="synthetic",["Catalog:eBay:ClientSecret"]="synthetic",
 ["Catalog:Amazon:Enabled"]="true",["Catalog:Amazon:WrittenUseApproved"]="true",["Catalog:Amazon:ClientId"]="synthetic",["Catalog:Amazon:ClientSecret"]="synthetic",["Catalog:Amazon:CredentialVersion"]="3.1",["Catalog:Amazon:PartnerTag"]="synthetic-20"};
var config=new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
var handler=new Mock();
using var service=new CatalogAdapters(config,handler);
using var disabled=new CatalogAdapters(new ConfigurationBuilder().Build(),handler);
Check(await disabled.LookupAsync(ebay)==null && handler.Count==0,"disabled makes no HTTP requests");
var e=await service.LookupAsync(ebay);
Check(e?.Metadata.Price==27.5m&&e.Metadata.Currency=="USD"&&e.Metadata.WeightKg==null&&e.CurrencyProvenance!=null,"verified eBay fixed-price suggestion, missing weights null");
Check(handler.Count==2,"eBay token and item");
await service.LookupAsync(ebay);Check(handler.Count==3,"token cached");
handler.EbayPayload=handler.EbayPayload.Replace("|0","|123456789012");
Check(await service.LookupAsync(ebay)==null,"unselected variation refused");
var v=await service.LookupAsync(ebay+"&var=123456789012");Check(v?.Metadata.Price==27.5m,"explicit variation exact match");
handler.EbayPayload=handler.EbayPayload.Replace("FIXED_PRICE","AUCTION");
Check((await service.LookupAsync(ebay+"&var=123456789012"))?.Metadata.Price==null,"auction not fixed price");
var a=await service.LookupAsync(amazon);
Check(a?.Metadata.Price==19.99m&&a.Metadata.Currency=="USD"&&a.Metadata.HeightCm==null&&a.SourceUrl.Contains("tag=synthetic-20"),"Amazon exact ASIN, single explicit offer and approved link");
handler.AmazonPayload=handler.AmazonPayload.Replace("false","true");
Check((await service.LookupAsync(amazon))?.Metadata.Price==null,"MAP blocked");
handler.AmazonPayload=handler.AmazonPayload.Replace("B0GKSGYKXT","B000000000");
Check(await service.LookupAsync(amazon)==null,"wrong ASIN refused");
Check(await service.LookupAsync("https://www.aliexpress.com/item/1005001234567890.html")==null,"affiliate adapter not enabled");
handler.EbayPayload=new string('x',300000);
Check(await service.LookupAsync(ebay)==null,"oversize fails closed");
class Mock:HttpMessageHandler
{
 public int Count;
 public string EbayPayload="""{"itemId":"v1|358491491783|0","title":"Synthetic product","buyingOptions":["FIXED_PRICE"],"price":{"value":"27.50","currency":"USD"}}""";
 public string AmazonPayload="""{"itemResults":{"items":[{"asin":"B0GKSGYKXT","detailPageURL":"https://www.amazon.com/dp/B0GKSGYKXT?tag=synthetic-20","itemInfo":{"title":{"displayValue":"Synthetic item"}},"offersV2":{"listings":[{"violatesMAP":false,"availability":{"type":"IN_STOCK"},"price":{"money":{"amount":19.99,"currency":"USD"}}}]}}]}}""";
 protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req,CancellationToken ct)
 {
  Count++;var uri=req.RequestUri!.AbsoluteUri;string payload;
  if(uri=="https://api.ebay.com/identity/v1/oauth2/token"){
    if(req.Headers.Authorization?.Scheme!="Basic"||!(await req.Content!.ReadAsStringAsync(ct)).Contains("client_credentials"))throw new Exception("Wrong eBay OAuth");
    payload="""{"access_token":"ebay-synthetic","expires_in":7200}""";
  }else if(uri=="https://api.amazon.com/auth/o2/token"){
    if(!(await req.Content!.ReadAsStringAsync(ct)).Contains("creatorsapi::default"))throw new Exception("Wrong Amazon OAuth");
    payload="""{"access_token":"amazon-synthetic","expires_in":3600}""";
  }else if(uri.StartsWith("https://api.ebay.com/buy/browse/v1/item/get_item_by_legacy_id?legacy_item_id=358491491783")){
    if(req.Headers.Authorization?.Parameter!="ebay-synthetic")throw new Exception("Wrong eBay bearer");
    payload=EbayPayload;
  }else if(uri=="https://creatorsapi.amazon/catalog/v1/getItems"){
    if(req.Headers.Authorization?.Parameter!="amazon-synthetic"||!(await req.Content!.ReadAsStringAsync(ct)).Contains("B0GKSGYKXT"))throw new Exception("Wrong Amazon request");
    payload=AmazonPayload;
  }else throw new Exception("Unexpected HTTP endpoint "+uri);
  return new(HttpStatusCode.OK){Content=new StringContent(payload,Encoding.UTF8,"application/json")};
 }
}

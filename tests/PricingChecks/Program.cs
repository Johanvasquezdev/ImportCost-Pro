using ImportCost_Pro.Features.PersonalImport;
using Microsoft.Extensions.Configuration;

void Check(bool condition,string description){ if(!condition)throw new Exception(description); Console.WriteLine("PASS "+description); }
var today = DateOnly.FromDateTime(DateTime.UtcNow);
var dated=today.ToString("yyyy-MM-dd");
var xml=$"<root xmlns='http://www.ecb.int/vocabulary/2002-08-01/eurofxref'><Cube><Cube time='{dated}'><Cube currency='USD' rate='1.2'/><Cube currency='GBP' rate='0.8'/></Cube></Cube></root>";
var parsed=ExchangeReferences.ParseEcb(xml,today);
Check(parsed!=null&&parsed.Value.Rates["EUR"]==1m&&parsed.Value.Rates["USD"]==1.2m,"ECB parses valid observations; EUR base = 1");
Check(ExchangeReferences.ParseEcb(xml.Replace(dated,today.AddDays(-6).ToString("yyyy-MM-dd")),today)==null,"stale fails closed");
Check(ExchangeReferences.ParseEcb(xml.Replace(dated,today.AddDays(1).ToString("yyyy-MM-dd")),today)==null,"future fails closed");
Check(ExchangeReferences.ParseEcb(xml.Replace("1.2","0"),today)==null,"zero feed rate fails closed");
Check(ExchangeReferences.ParseEcb(xml.Replace("GBP","USD"),today)==null,"duplicates fail closed");
Check(ExchangeReferences.ParseEcb("<!DOCTYPE root [<!ENTITY xxe SYSTEM 'file:///etc/passwd'>]><root>&xxe;</root>",today)==null,"reject DTD");
var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{
    ["ExchangeReferences:DOP:Rate"]="60.125",
    ["ExchangeReferences:DOP:Date"]=dated,
    ["ExchangeReferences:CRC:Rate"]="510.12",
    ["ExchangeReferences:CRC:Date"]=today.AddDays(-6).ToString("yyyy-MM-dd")
}).Build();
using var provider=new ExchangeReferences(config);
var dop=await provider.Find("USD","DOP",default);
Check(dop?.Rate==60.125m&&dop.Date==today&&dop.Source==ExchangeReferences.BcrdSource,"manual snapshot requires valid date and rate");
Check(await provider.Find("USD","CRC",default)==null,"stale BCCR snapshot unavailable");
Check(await provider.Find("DOP","USD",default)==null,"do not invert a sell snapshot into a buy quote");
Check(await provider.Find("xxx","DOP",default)==null,"invalid code");
if(args.Contains("--live")){
 var usd=await provider.Find("EUR","USD",default);
 Check(usd!=null&&usd.Rate>0&&usd.Source==ExchangeReferences.EcbSource,"live ECB HTTPS feed");
 var inverse=await provider.Find("USD","EUR",default);
 Check(inverse!=null&&Math.Abs(inverse.Rate*usd!.Rate-1m)<0.000001m,"cached ECB inverse calculation");
}

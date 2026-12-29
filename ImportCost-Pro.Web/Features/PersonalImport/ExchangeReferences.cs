using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Extensions.Configuration;

namespace ImportCost_Pro.Features.PersonalImport;

public record FxReference(string From, string To, decimal Rate, DateOnly Date, string Authority, string Source);
public sealed class ExchangeReferences(IConfiguration configuration) : IDisposable
{
    public const string EcbSource = "https://www.ecb.europa.eu/stats/policy_and_exchange_rates/euro_reference_exchange_rates/html/index.en.html";
    public const string BcrdSource = "https://www.bancentral.gov.do/a/CustomView/2538-mercado-cambiario";
    public const string BccrSource = "https://sdd.bccr.fi.cr/es/IndicadoresEconomicos/Inicio/Submenu/5";
    const string Feed = "https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml";
    readonly HttpClient client = new(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }) { Timeout = TimeSpan.FromSeconds(8), MaxResponseContentBufferSize = 64 * 1024 };
    readonly SemaphoreSlim gate = new(1,1);
    DateTimeOffset nextAttempt = DateTimeOffset.MinValue;
    (DateOnly Date, Dictionary<string, decimal> Rates)? snapshot;
    public static bool Fresh(DateOnly date, DateOnly now) => date <= now && now.DayNumber-date.DayNumber <= 5;
    public static bool ValidCode(string? value) => value is {Length:3} && value.All(c=>c is >= 'A' and <= 'Z');
    static bool Positive(decimal v) => v >= 0.000000001m && v <= 1000000000m;

    public static (DateOnly Date, Dictionary<string,decimal> Rates)? ParseEcb(string xml, DateOnly now)
    {
        try
        {
            using var reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 65536 });
            XNamespace ns="http://www.ecb.int/vocabulary/2002-08-01/eurofxref";
            var doc = XDocument.Load(reader);
            var daily = doc.Descendants(ns+"Cube").SingleOrDefault(e=>e.Attribute("time")!=null);
            if(daily is null || !DateOnly.TryParseExact((string?)daily.Attribute("time"),"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var date) || !Fresh(date,now)) return null;
            var rates = new Dictionary<string,decimal> { ["EUR"] = 1 };
            foreach(var e in daily.Elements(ns+"Cube"))
            {
                var code=(string?)e.Attribute("currency");
                if(!ValidCode(code) || !decimal.TryParse((string?)e.Attribute("rate"),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out var rate) || !Positive(rate) || !rates.TryAdd(code!,rate)) return null;
            }
            return rates.ContainsKey("USD") ? (date,rates) : null;
        }
        catch(Exception e) when(e is XmlException or InvalidOperationException) { return null; }
    }
    public async Task<FxReference?> Find(string? from,string? to,CancellationToken cancellation)
    {
        if(!ValidCode(from)||!ValidCode(to)||from==to)return null;
        var today=DateOnly.FromDateTime(DateTime.UtcNow);
        if(from=="USD" && (to=="DOP"||to=="CRC"))
        {
            // Operator-reviewed, dated central bank sell-rate snapshot. Never claim live or infer buy rate.
            var section=configuration.GetSection("ExchangeReferences:"+to);
            if(decimal.TryParse(section["Rate"],NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out var rate) && Positive(rate)
                && DateOnly.TryParseExact(section["Date"],"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var date) && Fresh(date,today))
                return new(from,to,rate,date,to=="DOP"?"BCRD · venta USD (registro fechado)":"BCCR · venta USD (registro fechado)",to=="DOP"?BcrdSource:BccrSource);
            return null;
        }
        if(from is "DOP" or "CRC" || to is "DOP" or "CRC")return null;
        await gate.WaitAsync(cancellation);
        try
        {
            if(DateTimeOffset.UtcNow>=nextAttempt)
            {
                nextAttempt=DateTimeOffset.UtcNow.AddMinutes(10);
                try
                {
                    var body=await client.GetStringAsync(Feed,cancellation);
                    var parsed=ParseEcb(body,today);
                    if(parsed!=null){ snapshot=parsed; nextAttempt=DateTimeOffset.UtcNow.AddHours(1); }
                }
                catch(HttpRequestException) {}
                catch(OperationCanceledException) when(!cancellation.IsCancellationRequested) {}
            }
            if(snapshot is not { } data || !Fresh(data.Date,today) || !data.Rates.TryGetValue(from!,out var a)||!data.Rates.TryGetValue(to!,out var b))return null;
            var cross=decimal.Round(b/a,9,MidpointRounding.AwayFromZero);
            return Positive(cross)?new(from!,to!,cross,data.Date,"BCE · referencia informativa",EcbSource):null;
        }
        finally{gate.Release();}
    }
    public void Dispose(){client.Dispose();gate.Dispose();}
}

using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

namespace ImportCost_Pro.Features.PersonalImport;

public record CatalogIdentifier(string Retailer, string Id, string? Variation, string CanonicalUrl);
public record CatalogSuggestion(ProductMetadata Metadata, string Source, string SourceUrl, DateTimeOffset ObservedAtUtc, string? CurrencyProvenance);

public static class CatalogIds
{
    // Exact US storefronts, no shortened URLs, custom ports, credentials, or redirect parameters.
    public static CatalogIdentifier? Parse(string? url)
    {
        if(url is null || url.Length>2048 || !Uri.TryCreate(url,UriKind.Absolute,out var u) || u.Scheme!="https" || !u.IsDefaultPort || u.UserInfo.Length!=0) return null;
        var parts=u.AbsolutePath.Split('/',StringSplitOptions.RemoveEmptyEntries);
        if(u.IdnHost=="www.amazon.com" || u.IdnHost=="amazon.com")
        {
            string? asin=null;
            for(int i=0;i<parts.Length-1;i++)
            {
                if(parts[i]=="dp" || (parts[i]=="product"&&i>0&&parts[i-1]=="gp"))
                {
                    if(asin!=null)return null;
                    asin=parts[i+1];
                    if(i+2!=parts.Length)return null;
                }
            }
            if(asin is null || !Regex.IsMatch(asin,"^[A-Za-z0-9]{10}$"))return null;
            asin=asin.ToUpperInvariant();
            return new("Amazon",asin,null,"https://www.amazon.com/dp/"+asin);
        }
        if(u.IdnHost=="www.ebay.com" || u.IdnHost=="ebay.com")
        {
            if(parts.Length is <2 or >3 || parts[0]!="itm" || !Regex.IsMatch(parts[^1],"^[0-9]{12}$"))return null;
            var id=parts[^1]; string? variation=null;
            foreach(var pair in u.Query.TrimStart('?').Split('&',StringSplitOptions.RemoveEmptyEntries))
            {
                var kv=pair.Split('=',2);
                if(Uri.UnescapeDataString(kv[0]).Equals("var",StringComparison.OrdinalIgnoreCase))
                {
                    if(variation!=null || kv.Length!=2 || !Regex.IsMatch(kv[1],"^[0-9]{12}$"))return null;
                    variation=kv[1];
                }
            }
            return new("eBay",id,variation,"https://www.ebay.com/itm/"+id+(variation is null?"":"?var="+variation));
        }
        // Affiliate data access is pending official authorization and verification.
        if(u.IdnHost is "www.aliexpress.com" or "aliexpress.com" && parts.Length==2 && parts[0]=="item" && Regex.IsMatch(parts[1],"^[0-9]{10,20}\\.html$"))
            return new("AliExpress",parts[1][..^5],null,"https://www.aliexpress.com/item/"+parts[1]);
        return null;
    }
}

public sealed class CatalogAdapters : IDisposable
{
    readonly IConfiguration config;
    readonly HttpClient client;
    readonly SemaphoreSlim gate=new(1,1);
    readonly Dictionary<string,(string Token,DateTimeOffset Expiry)> tokens=new();
    public CatalogAdapters(IConfiguration configuration) : this(configuration,new SocketsHttpHandler{
        AllowAutoRedirect=false,UseProxy=false,UseCookies=false,ConnectTimeout=TimeSpan.FromSeconds(4),
        PooledConnectionLifetime=TimeSpan.FromMinutes(2),MaxConnectionsPerServer=2
    }){}
    // Internal constructor for deterministic mock HTTP testing.
    internal CatalogAdapters(IConfiguration configuration,HttpMessageHandler handler)
    {
        config=configuration;
        client=new(handler){Timeout=TimeSpan.FromSeconds(10),MaxResponseContentBufferSize=256*1024};
    }
    bool Enabled(string provider) => config["Catalog:"+provider+":Enabled"]=="true" && config["Catalog:"+provider+":WrittenUseApproved"]=="true";
    string? Setting(string provider,string key)=>config["Catalog:"+provider+":"+key];
    static bool Configured(string? value)=>!string.IsNullOrWhiteSpace(value)&&value.Length<=1024;
    public async Task<CatalogSuggestion?> LookupAsync(string? url,CancellationToken ct=default)
    {
        var id=CatalogIds.Parse(url);
        if(id is null || !Enabled(id.Retailer))return null;
        if(id.Retailer=="AliExpress")
        {
            using var limit=CancellationTokenSource.CreateLinkedTokenSource(ct);
            limit.CancelAfter(TimeSpan.FromSeconds(12));
            try{return await AliExpressAffiliate.Lookup(client,config,id,limit.Token);}
            catch(Exception e) when(e is HttpRequestException or OperationCanceledException or InvalidOperationException or FormatException){return null;}
        }
        if(!Configured(Setting(id.Retailer,"ClientId"))||!Configured(Setting(id.Retailer,"ClientSecret")))return null;
        if(id.Retailer=="Amazon" && (Setting("Amazon","CredentialVersion")!="3.1" || !Configured(Setting("Amazon","PartnerTag"))))return null;
        using var deadline=CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(TimeSpan.FromSeconds(12));
        try
        {
            var token=await GetToken(id.Retailer,deadline.Token);
            if(token is null)return null;
            using var request=id.Retailer=="eBay"?EbayRequest(id):AmazonRequest(id);
            request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",token);
            using var doc=await Send(request,deadline.Token);
            if(doc is null)return null;
            return id.Retailer=="eBay"?ParseEbay(id,doc.RootElement):ParseAmazon(id,doc.RootElement);
        }
        catch(Exception e) when(e is HttpRequestException or JsonException or OperationCanceledException or InvalidOperationException or FormatException){return null;}
    }
    async Task<JsonDocument?> Send(HttpRequestMessage request,CancellationToken ct)
    {
        using var response=await client.SendAsync(request,HttpCompletionOption.ResponseContentRead,ct);
        if(!response.IsSuccessStatusCode || response.Content.Headers.ContentType?.MediaType!="application/json")return null;
        var data=await response.Content.ReadAsByteArrayAsync(ct);
        return data.Length>0&&data.Length<=256*1024?JsonDocument.Parse(data,new JsonDocumentOptions{MaxDepth=24}):null;
    }
    async Task<string?> GetToken(string provider,CancellationToken ct)
    {
        await gate.WaitAsync(ct);
        try
        {
            if(tokens.TryGetValue(provider,out var saved)&&saved.Expiry>DateTimeOffset.UtcNow.AddMinutes(1))return saved.Token;
            var id=Setting(provider,"ClientId")!;var secret=Setting(provider,"ClientSecret")!;
            using var req=new HttpRequestMessage(HttpMethod.Post,provider=="eBay"?"https://api.ebay.com/identity/v1/oauth2/token":"https://api.amazon.com/auth/o2/token");
            if(provider=="eBay")
            {
                req.Headers.Authorization=new AuthenticationHeaderValue("Basic",Convert.ToBase64String(Encoding.UTF8.GetBytes(id+":"+secret)));
                req.Content=new FormUrlEncodedContent(new Dictionary<string,string>{{"grant_type","client_credentials"},{"scope","https://api.ebay.com/oauth/api_scope"}});
            }
            else req.Content=JsonContent.Create(new{grant_type="client_credentials",client_id=id,client_secret=secret,scope="creatorsapi::default"});
            using var result=await Send(req,ct);
            if(result is null)return null;
            var token=Text(result.RootElement,"access_token");
            var duration=Num(result.RootElement,"expires_in");
            if(token is null||token.Length is 0 or >8192||token.Any(char.IsControl)||token.Any(char.IsWhiteSpace)||duration is null or <120 or >86400)return null;
            tokens[provider]=(token,DateTimeOffset.UtcNow.AddSeconds((double)duration.Value));
            return token;
        }
        finally{gate.Release();}
    }
    static HttpRequestMessage EbayRequest(CatalogIdentifier id)
    {
        var req=new HttpRequestMessage(HttpMethod.Get,"https://api.ebay.com/buy/browse/v1/item/get_item_by_legacy_id?legacy_item_id="+id.Id+(id.Variation is null?"":"&legacy_variation_id="+id.Variation));
        req.Headers.Add("X-EBAY-C-MARKETPLACE-ID","EBAY_US");return req;
    }
    HttpRequestMessage AmazonRequest(CatalogIdentifier id)
    {
        var req=new HttpRequestMessage(HttpMethod.Post,"https://creatorsapi.amazon/catalog/v1/getItems");
        req.Headers.Add("x-marketplace","www.amazon.com");
        req.Content=JsonContent.Create(new {itemIds=new[]{id.Id},itemIdType="ASIN",marketplace="www.amazon.com",partnerTag=Setting("Amazon","PartnerTag"),resources=new[]{"itemInfo.title","offersV2.listings.price","offersV2.listings.availability","offersV2.listings.type","offersV2.listings.dealDetails"}});
        return req;
    }
    static JsonElement Get(JsonElement e,string k)=>e.ValueKind==JsonValueKind.Object&&e.TryGetProperty(k,out var value)?value:default;
    static string? Text(JsonElement e,string k)=>Get(e,k).ValueKind==JsonValueKind.String?Get(e,k).GetString():null;
    static decimal? Num(JsonElement e,string k)
    {
        var value=Get(e,k);
        if(value.ValueKind==JsonValueKind.Number&&value.TryGetDecimal(out var n))return n;
        if(value.ValueKind==JsonValueKind.String&&decimal.TryParse(value.GetString(),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out n))return n;
        return null;
    }
    static string? Title(string? title)
    {
        if(string.IsNullOrWhiteSpace(title))return null;
        var cleaned=new string(title.Where(c=>!char.IsControl(c)).Take(250).ToArray()).Trim();
        return cleaned.Length==0?null:cleaned;
    }
    static CatalogSuggestion? Suggest(string? title,JsonElement money,string priceKey,string source,string sourceUrl)
    {
        title=Title(title);if(title is null)return null;
        decimal? price=Num(money,priceKey);var currency=Text(money,"currency");
        if(price is null or <=0 or >100000000 || currency!="USD"){price=null;currency=null;}
        return new(new(title,price,currency,null,null,null,null,null),source,sourceUrl,DateTimeOffset.UtcNow,
            currency is null?null:"Explicit "+source+" offer currency; US marketplace, confirm displayed price and shipping.");
    }
    static CatalogSuggestion? ParseEbay(CatalogIdentifier id,JsonElement result)
    {
        // Parent IDs never become a random variation; exact REST item identity is required.
        var returned=Text(result,"itemId");
        if(returned!="v1|"+id.Id+"|"+(id.Variation??"0"))return null;
        var options=Get(result,"buyingOptions");
        var fixedPrice=options.ValueKind==JsonValueKind.Array&&options.EnumerateArray().Any(o=>o.ValueKind==JsonValueKind.String&&o.GetString()=="FIXED_PRICE");
        return Suggest(Text(result,"title"),fixedPrice?Get(result,"price"):default,"value","eBay Browse",id.CanonicalUrl);
    }
    CatalogSuggestion? ParseAmazon(CatalogIdentifier id,JsonElement result)
    {
        var primary=Get(result,"itemResults");var alternate=Get(result,"itemsResult");
        if(primary.ValueKind!=JsonValueKind.Undefined && alternate.ValueKind!=JsonValueKind.Undefined)return null;
        var items=Get(primary.ValueKind!=JsonValueKind.Undefined?primary:alternate,"items");
        if(items.ValueKind!=JsonValueKind.Array||items.GetArrayLength()!=1)return null;
        var item=items[0];
        if(Text(item,"asin")!=id.Id || Get(result,"errors").ValueKind==JsonValueKind.Array&&Get(result,"errors").GetArrayLength()>0)return null;
        // Use provider's approved detail page link only if it matches the exact original ASIN/host.
        var link=Text(item,"detailPageURL");
        if(link is null||CatalogIds.Parse(link)?.Id!=id.Id||CatalogIds.Parse(link)?.Retailer!="Amazon")return null;
        var tags=new Uri(link).Query.TrimStart('?').Split('&').Where(q=>q.StartsWith("tag=",StringComparison.Ordinal)).ToArray();
        if(tags.Length!=1||Uri.UnescapeDataString(tags[0][4..])!=Setting("Amazon","PartnerTag"))return null;
        var listings=Get(Get(item,"offersV2"),"listings");
        JsonElement money=default;
        if(listings.ValueKind==JsonValueKind.Array&&listings.GetArrayLength()==1)
        {
            var listing=listings[0];
            if(Get(listing,"violatesMAP").ValueKind==JsonValueKind.False&&Text(Get(listing,"availability"),"type")=="IN_STOCK"
                && Get(listing,"type").ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
                && Get(listing,"dealDetails").ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
                money=Get(Get(listing,"price"),"money");
        }
        return Suggest(Text(Get(Get(item,"itemInfo"),"title"),"displayValue"),money,"amount","Amazon Creators API",link);
    }
    public void Dispose(){client.Dispose();gate.Dispose();}
}

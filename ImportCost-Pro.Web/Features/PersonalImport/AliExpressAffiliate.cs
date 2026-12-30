using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Extensions.Configuration;

namespace ImportCost_Pro.Features.PersonalImport;

// Official TOP Affiliate product detail endpoint. No variant/SKU price is returned by this method.
internal static class AliExpressAffiliate
{
    internal static string Sign(IDictionary<string,string> parameters,string secret)
    {
        var data=string.Concat(parameters.Where(p=>p.Key!="sign").OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key+p.Value));
        // This named API supports hmac (HMAC-MD5) or md5; HMAC is as documented, used over TLS.
        return Convert.ToHexString(HMACMD5.HashData(Encoding.UTF8.GetBytes(secret),Encoding.UTF8.GetBytes(data)));
    }
    internal static async Task<CatalogSuggestion?> Lookup(HttpClient client,IConfiguration config,CatalogIdentifier id,CancellationToken ct)
    {
        string? appKey=config["Catalog:AliExpress:AppKey"],secret=config["Catalog:AliExpress:AppSecret"],tracking=config["Catalog:AliExpress:TrackingId"];
        static bool Has(string? value)=>!string.IsNullOrWhiteSpace(value)&&value.Length<=1024;
        if(!Has(appKey)||!Has(secret)||!Has(tracking))return null;
        var parameters=new Dictionary<string,string>{
            ["method"]="aliexpress.affiliate.productdetail.get",["app_key"]=appKey!,["sign_method"]="hmac",
            ["timestamp"]=DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(8)).ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture),
            ["format"]="xml",["v"]="2.0",["fields"]="product_id,product_title,product_detail_url",
            ["product_ids"]=id.Id,["target_currency"]="USD",["target_language"]="EN",["tracking_id"]=tracking!,["country"]="US"
        };
        parameters["sign"]=Sign(parameters,secret!);
        using var request=new HttpRequestMessage(HttpMethod.Post,"https://eco.taobao.com/router/rest"){Content=new FormUrlEncodedContent(parameters)};
        using var response=await client.SendAsync(request,HttpCompletionOption.ResponseContentRead,ct);
        if(!response.IsSuccessStatusCode || response.Content.Headers.ContentType?.MediaType is not ("application/xml" or "text/xml"))return null;
        var bytes=await response.Content.ReadAsByteArrayAsync(ct);
        if(bytes.Length is 0 or >262144)return null;
        try
        {
            using var reader=XmlReader.Create(new MemoryStream(bytes),new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=262144});
            var document=XDocument.Load(reader);
            var root=document.Root;
            if(root?.Name!="aliexpress_affiliate_productdetail_get_response")return null;
            var result=root.Element("resp_result");
            if(result?.Element("resp_code")?.Value!="200")return null;
            var products=result.Element("result")?.Element("products")?.Elements("product").Take(2).ToArray();
            if(products?.Length!=1)return null;
            var product=products[0];
            if(product.Element("product_id")?.Value!=id.Id)return null;
            var link=product.Element("product_detail_url")?.Value;
            var parsed=CatalogIds.Parse(link);
            if(parsed?.Retailer!="AliExpress"||parsed.Id!=id.Id)return null;
            var title=product.Element("product_title")?.Value;
            if(string.IsNullOrWhiteSpace(title))return null;
            title=new string(title.Where(c=>!char.IsControl(c)).Take(250).ToArray()).Trim();
            if(title.Length==0)return null;
            // A product-level affiliate sale price cannot identify the selected SKU. Never copy it.
            return new(new(title,null,null,null,null,null,null,null),"AliExpress Affiliate · product title only",id.CanonicalUrl,DateTimeOffset.UtcNow,null);
        }
        catch(XmlException){return null;}
    }
}

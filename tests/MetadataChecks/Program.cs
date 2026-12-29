using System.Net;
using ImportCost_Pro.Features.PersonalImport;

var tests = 0;
void Expect(bool condition, string name) {
    if (!condition) throw new Exception("Failed: " + name);
    Console.WriteLine("PASS " + name);
    tests++;
}
string Wrap(string json) => "<script type=\"application/ld+json\">" + json + "</script>";
var product = ProductMetadataParser.Parse(Wrap("""{"@graph":[{"@type":"Product","name":"Keyboard","category":"Electronics","offers":{"price":"27.50","priceCurrency":"USD"},"weight":{"value":2,"unitCode":"LBR"},"width":{"value":10,"unitCode":"INH"}}]}"""));
Expect(product?.Name == "Keyboard" && product.Price == 27.50m && product.Currency == "USD", "Product and explicit offer");
Expect(product?.WeightKg == 0.90718474m && product.WidthCm == 25.4m, "Unit conversion");
Expect(ProductMetadataParser.Parse(Wrap("""{"@type":"Product","name":"Widget","offers":{"lowPrice":50,"highPrice":80,"priceCurrency":"USD"}}"""))?.Price == null, "Price range does not become exact");
Expect(ProductMetadataParser.Parse(Wrap("""{"@type":"Product","name":"Widget","offers":[{"price":50,"priceCurrency":"USD"},{"price":80,"priceCurrency":"USD"}]}"""))?.Price == null, "Multiple offers do not become exact");
Expect(ProductMetadataParser.Parse(Wrap("""{"@type":"Product","name":"Widget","offers":{"price":50}}"""))?.Price == null, "Missing currency rejected");
Expect(ProductMetadataParser.Parse(Wrap("{not json")) == null, "Malformed metadata skipped");
foreach (var ip in new[]{"127.0.0.1","169.254.169.254","10.0.0.1","172.16.0.1","192.168.0.1","100.64.0.1","224.0.0.1","::1","192.0.2.1","198.51.100.10","203.0.113.7"})
    Expect(!ProductLookup.PublicIPv4(IPAddress.Parse(ip)), "Reject reserved address " + ip);
Expect(ProductLookup.PublicIPv4(IPAddress.Parse("8.8.8.8")), "Public IPv4 allowed");
using var lookup = new ProductLookup();
Expect(await lookup.Lookup("https://localhost/prod", CancellationToken.None) == null, "Reject localhost URL");
Expect(await lookup.Lookup("https://www.amazon.com.evil.example/product", CancellationToken.None) == null, "Reject suffix spoofing");
Expect(await lookup.Lookup("https://other.example@www.ebay.com/product", CancellationToken.None) == null, "Reject URL credentials");
Expect(await lookup.Lookup("http://www.amazon.com/product", CancellationToken.None) == null, "Reject plaintext HTTP");
Console.WriteLine($"{tests} metadata checks passed");

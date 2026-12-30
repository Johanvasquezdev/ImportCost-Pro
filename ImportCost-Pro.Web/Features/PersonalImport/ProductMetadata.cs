using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ImportCost_Pro.Features.PersonalImport;

public sealed record ProductMetadata(string? Name, decimal? Price, string? Currency, string? Category,
    decimal? WeightKg, decimal? LengthCm, decimal? WidthCm, decimal? HeightCm);

public static class ProductMetadataParser
{
    private static readonly Regex JsonLd = new(
        """<script\b[^>]*\btype\s*=\s*["']application/ld\+json["'][^>]*>(.*?)</script\s*>""",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(200));

    public static ProductMetadata? Parse(string html)
    {
        foreach (Match match in JsonLd.Matches(html))
        {
            try
            {
                using var doc = JsonDocument.Parse(match.Groups[1].Value, new JsonDocumentOptions { MaxDepth = 32 });
                foreach (var product in Products(doc.RootElement))
                {
                    var name = Text(product, "name");
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    decimal? price = null;
                    string? currency = null;
                    if (product.TryGetProperty("offers", out var offer))
                    {
                        if (offer.ValueKind == JsonValueKind.Array && offer.GetArrayLength() == 1) offer = offer[0];
                        if (offer.ValueKind == JsonValueKind.Object)
                        {
                            price = Number(offer, "price");
                            currency = Text(offer, "priceCurrency");
                        }
                    }
                    // Never treat a price range, variant price, or unknown currency as a quote.
                    if (price is null or < 0 or > 100000000 || currency is null ||
                        !Regex.IsMatch(currency, "^[A-Z]{3}$")) { price = null; currency = null; }
                    return new ProductMetadata(Limit(name), price, currency, Limit(Text(product, "category")),
                        Measure(product,"weight",true), Measure(product,"depth",false) ?? Measure(product,"length",false),
                        Measure(product,"width",false), Measure(product,"height",false));
                }
            }
            catch (JsonException) { /* skip malformed retailer metadata */ }
        }
        return null;
    }

    private static IEnumerable<JsonElement> Products(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Array)
            foreach (var item in element.EnumerateArray()) foreach (var p in Products(item)) yield return p;
        if (element.ValueKind != JsonValueKind.Object) yield break;
        if (element.TryGetProperty("@type", out var type) &&
            (type.ValueKind == JsonValueKind.String && type.GetString() == "Product" ||
             type.ValueKind == JsonValueKind.Array && type.EnumerateArray().Any(t => t.ValueKind == JsonValueKind.String && t.GetString() == "Product")))
            yield return element;
        if (element.TryGetProperty("@graph", out var graph))
            foreach (var p in Products(graph)) yield return p;
    }

    private static string? Limit(string? value) => value is null ? null : value[..Math.Min(value.Length, 250)];
    private static string? Text(JsonElement el, string key) =>
        el.ValueKind == JsonValueKind.Object && el.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
    private static decimal? Number(JsonElement el, string key)
    {
        if (el.ValueKind != JsonValueKind.Object || !el.TryGetProperty(key, out var v)) return null;
        if (v.ValueKind == JsonValueKind.Number && v.TryGetDecimal(out var literal)) return literal;
        if (v.ValueKind == JsonValueKind.String && decimal.TryParse(v.GetString(), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var parsed)) return parsed;
        return null;
    }
    private static decimal? Measure(JsonElement el, string key, bool mass)
    {
        if (!el.TryGetProperty(key, out var prop) || prop.ValueKind != JsonValueKind.Object) return null;
        var n = Number(prop, "value");
        if (n is null or <= 0 or > 100000) return null;
        var unit = (Text(prop, "unitCode") ?? Text(prop, "unitText") ?? "").Trim().ToUpperInvariant();
        return (mass, unit) switch {
            (true, "KGM" or "KG") => n, (true, "GRM" or "G") => n / 1000,
            (true, "LBR" or "LB" or "LBS") => n * 0.45359237m,
            (false, "CMT" or "CM") => n, (false, "MMT" or "MM") => n / 10,
            (false, "MTR" or "M") => n * 100, (false, "INH" or "IN") => n * 2.54m,
            _ => null
        };
    }
}

public sealed class ProductLookup : IDisposable
{
    // Exact hosts only, no wildcards. No user-provided headers, cookies, credentials or proxy.
    private readonly HashSet<string> _hosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "www.amazon.com", "www.ebay.com", "www.walmart.com", "www.aliexpress.com",
        "www.target.com", "www.bestbuy.com"
    };
    private readonly HttpClient _client;
    public ProductLookup()
    {
        var handler = new SocketsHttpHandler
        {
            AllowAutoRedirect = false, UseProxy = false, UseCookies = false,
            AutomaticDecompression = DecompressionMethods.None,
            ConnectTimeout = TimeSpan.FromSeconds(3),
            PooledConnectionLifetime = TimeSpan.FromMinutes(1),
            MaxConnectionsPerServer = 2,
            ConnectCallback = ConnectPublicAddress
        };
        _client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(7) };
        _client.DefaultRequestHeaders.UserAgent.ParseAdd("ImportCostPro/2.0 (public product metadata)");
        _client.DefaultRequestHeaders.Accept.ParseAdd("text/html");
    }

    private bool Valid(Uri uri) => uri.Scheme == Uri.UriSchemeHttps && uri.IsDefaultPort &&
        string.IsNullOrEmpty(uri.UserInfo) && _hosts.Contains(uri.IdnHost) &&
        uri.AbsoluteUri.Length <= 2048;
    // IPv4 only and reject special-use, private, multicast, documentation and reserved ranges.
    // The socket connects to the verified IP, not a second DNS lookup.
    internal static bool PublicIPv4(IPAddress ip)
    {
        if (ip.AddressFamily != AddressFamily.InterNetwork) return false;
        var b = ip.GetAddressBytes();
        return b[0] is > 0 and < 224 and not 10 and not 127 &&
            !(b[0] == 100 && b[1] is >= 64 and <= 127) &&
            !(b[0] == 169 && b[1] == 254) &&
            !(b[0] == 172 && b[1] is >= 16 and <= 31) &&
            !(b[0] == 192 && (b[1] == 168 || b[1] == 0 || b[1] == 88 && b[2] == 99)) &&
            !(b[0] == 198 && (b[1] is 18 or 19 || b[1] == 51 && b[2] == 100)) &&
            !(b[0] == 203 && b[1] == 0 && b[2] == 113);
    }
    private static async ValueTask<Stream> ConnectPublicAddress(SocketsHttpConnectionContext context, CancellationToken ct)
    {
        var ips = await Dns.GetHostAddressesAsync(context.DnsEndPoint.Host, ct);
        var ip = ips.FirstOrDefault(PublicIPv4) ?? throw new HttpRequestException("No public address");
        var socket = new Socket(ip.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        try { await socket.ConnectAsync(new IPEndPoint(ip, context.DnsEndPoint.Port), ct); return new NetworkStream(socket, ownsSocket:true); }
        catch { socket.Dispose(); throw; }
    }

    public async Task<ProductMetadata?> Lookup(string link, CancellationToken cancellationToken)
        => (await LookupDetailed(link,cancellationToken)).Metadata;

    public async Task<(ProductMetadata? Metadata,string Code)> LookupDetailed(string link, CancellationToken cancellationToken)
    {
        if (!Uri.TryCreate(link, UriKind.Absolute, out var uri) || !Valid(uri)) return (null,"unsupported-url");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));
        for (var i = 0; i < 3; i++)
        {
            using var response = await _client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
            if ((int)response.StatusCode is >= 300 and < 400 && response.Headers.Location is { } target)
            {
                var redirected = target.IsAbsoluteUri ? target : new Uri(uri, target);
                if (!Valid(redirected)) return (null,"unsupported-redirect");
                uri = redirected;
                continue;
            }
            if ((int)response.StatusCode is 401 or 403 or 429) return (null,"retailer-restricted");
            if ((int)response.StatusCode is >=500) return (null,"retailer-unavailable");
            if (!response.IsSuccessStatusCode || response.Content.Headers.ContentType?.MediaType != "text/html") return (null,"unreadable-response");
            const int max = 2 * 1024 * 1024;
            if (response.Content.Headers.ContentLength > max) return (null,"response-too-large");
            await using var body = await response.Content.ReadAsStreamAsync(timeout.Token);
            using var buffer = new MemoryStream();
            var bytes = new byte[8192];
            int n;
            while ((n = await body.ReadAsync(bytes, timeout.Token)) > 0)
            {
                if (buffer.Length + n > max) return (null,"response-too-large");
                buffer.Write(bytes, 0, n);
            }
            var metadata=ProductMetadataParser.Parse(System.Text.Encoding.UTF8.GetString(buffer.ToArray()));
            return (metadata,metadata is null?"no-metadata":"ok");
        }
        return (null,"redirect-limit");
    }

    public void Dispose() => _client.Dispose();
}

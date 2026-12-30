using ImportCost_Pro.Features.PersonalImport;
using ImportCost_Pro.Features.Accounts;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ImportCost_Pro.Controllers;

public sealed class PersonalImportController(ProductLookup lookup, AccountsDbContext db, AiProductExtraction ai, CatalogAdapters catalog, ILogger<PersonalImportController> logger) : Controller
{
    [ResponseCache(NoStore=true, Location=ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(Guid? quoteId=null)
    {
        if(User.Identity?.IsAuthenticated == true && Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var userId))
        {
            if(quoteId.HasValue)
            {
                var quote=await db.SavedQuotes.AsNoTracking().SingleOrDefaultAsync(q=>q.Id==quoteId && q.UserId==userId);
                if(quote is null) return NotFound();
                ViewBag.HasThumbnail=await db.SavedQuoteThumbnails.AsNoTracking().AnyAsync(t=>t.QuoteId==quote.Id&&t.Quote.UserId==userId);
                ViewBag.QuoteId=quote.Id;
                ViewBag.SavedInput=System.Text.Json.JsonSerializer.Serialize(QuoteInput.FromSaved(quote),new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
            }
            var preferences=await db.Users.AsNoTracking().Where(u=>u.Id==userId)
                .Select(u=>new {Country=u.PreferredCountry,Currency=u.PreferredCurrency,Courier=u.FavoriteCourier}).SingleOrDefaultAsync();
            ViewBag.Preferences=System.Text.Json.JsonSerializer.Serialize(preferences,new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
        }
        else if(quoteId.HasValue) return Challenge();
        ViewBag.AiEnabled=ai.Ready;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("product-lookup")]
    [RequestSizeLimit(2200000)]
    [RequestFormLimits(MultipartBodyLengthLimit=2200000,ValueLengthLimit=6000)]
    [ResponseCache(NoStore=true, Location=ResponseCacheLocation.None)]
    public async Task<IActionResult> Extract(string? text, IFormFile? image, bool consent, CancellationToken ct)
    {
        if(User.Identity?.IsAuthenticated!=true||!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id))return Unauthorized();
        if(!ai.Ready)return StatusCode(503,new {message="La extracción asistida aún no está disponible. Usa OCR local o texto."});
        if(!consent)return BadRequest(new {message="Confirma el envío al proveedor de IA."});
        text=(text??"").Trim();
        if(text.Length>AiProductExtraction.TextLimit||(text.Length==0&&image is null))return BadRequest(new {message="Introduce texto o una captura válida."});
        byte[]? png=null;
        if(image is not null){
            if(image.ContentType!="image/png"||image.Length<=0||image.Length>AiProductExtraction.ImageLimit)return BadRequest(new {message="Captura PNG demasiado grande o no válida."});
            using var stream=image.OpenReadStream();var bytes=new byte[(int)image.Length];await stream.ReadExactlyAsync(bytes,ct);
            png=ThumbnailPng.Sanitize(bytes,AiProductExtraction.ImageLimit,AiProductExtraction.ImageDimension);
            if(png is null)return BadRequest(new {message="Captura PNG no válida."});
        }
        try {
            if(!await ai.Reserve(db,id,ct))return StatusCode(429,new {message="Límite diario de IA alcanzado. Usa OCR local o texto."});
            var result=await ai.Extract(text,png,ct);
            return result is null?UnprocessableEntity(new {message="La IA no devolvió datos verificables. Usa OCR local o texto."}):Ok(result);
        }catch(HttpRequestException ex) when(ex.StatusCode.HasValue){
            logger.LogWarning("Product AI provider HTTP {ProviderStatus}; category {Category}",(int)ex.StatusCode.Value,ex is AiGatewayRejectedException denied?denied.Category:"unknown");
            return StatusCode(503,new {message="El proveedor de IA no está disponible. Usa OCR local o texto mientras se restablece el servicio."});
        }catch(Exception ex) when(ex is HttpRequestException or OperationCanceledException or Npgsql.NpgsqlException or Microsoft.EntityFrameworkCore.DbUpdateException){
            return StatusCode(503,new {message="La extracción asistida no está disponible; prueba OCR local o texto."});
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("product-lookup")]
    [RequestSizeLimit(8192)]
    public async Task<IActionResult> Lookup(string? url, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(url) || url.Length > 2048)
            return BadRequest(new { message = "Introduce un enlace HTTPS de producto válido." });
        try
        {
            var authorized=await catalog.LookupAsync(url,cancellationToken);
            if(authorized is not null)
                return Ok(new {metadata=authorized.Metadata,source=authorized.Source,sourceUrl=authorized.SourceUrl,observedAtUtc=authorized.ObservedAtUtc,currencyProvenance=authorized.CurrencyProvenance,displayOnly=authorized.Source.Contains("Amazon",StringComparison.OrdinalIgnoreCase)});
            var (product,code) = await lookup.LookupDetailed(url, cancellationToken);
            if(product is not null)return Ok(product);
            var category=code switch {
                "unsupported-url" or "unsupported-redirect"=>"El enlace o su redirección no pertenece a una tienda HTTPS compatible.",
                "retailer-restricted"=>"La tienda restringió explícitamente la consulta automática.",
                "retailer-unavailable"=>"La tienda devolvió un error temporal de servidor.",
                "response-too-large"=>"La respuesta excede el tamaño permitido.",
                _=>"La tienda no devolvió metadatos de producto legibles."
            };
            return UnprocessableEntity(new {code,message=category+" Pega los datos visibles de la ficha o usa OCR local; no intentaremos eludir bloqueos."});
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or System.Text.RegularExpressions.RegexMatchTimeoutException)
        {
            return UnprocessableEntity(new { message = "No pudimos leer el producto. No se intentará eludir bloqueos de la tienda; usa una captura o los campos manuales." });
        }
    }
}

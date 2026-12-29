using ImportCost_Pro.Features.PersonalImport;
using ImportCost_Pro.Features.Accounts;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ImportCost_Pro.Controllers;

public sealed class PersonalImportController(ProductLookup lookup, AccountsDbContext db) : Controller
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
        return View();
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
            var product = await lookup.Lookup(url, cancellationToken);
            return product is null
                ? UnprocessableEntity(new { message = "La tienda no devuelve metadatos de producto accesibles. Puedes usar una captura o rellenar los datos manualmente." })
                : Ok(product);
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or System.Text.RegularExpressions.RegexMatchTimeoutException)
        {
            return UnprocessableEntity(new { message = "No pudimos leer el producto. No se intentará eludir bloqueos de la tienda; usa una captura o los campos manuales." });
        }
    }
}

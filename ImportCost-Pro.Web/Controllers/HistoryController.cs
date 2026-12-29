using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using ImportCost_Pro.Features.Accounts;

namespace ImportCost_Pro.Controllers;

[Authorize]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class HistoryController(AccountsDbContext db) : Controller
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private IQueryable<SavedQuote> Mine => db.SavedQuotes.Where(q=>q.UserId==UserId);

    [HttpGet]
    public async Task<IActionResult> Index(bool favorites=false)
    {
        ViewBag.OnlyFavorites=favorites;
        var quotes=await Mine.AsNoTracking().Where(q=>!favorites||q.Favorite).OrderByDescending(q=>q.CreatedAt).Take(100).ToListAsync();
        var ids=quotes.Select(q=>q.Id).ToArray();
        var thumbnails=await db.SavedQuoteThumbnails.AsNoTracking().Where(t=>ids.Contains(t.QuoteId)&&t.Quote.UserId==UserId).Select(t=>t.QuoteId).ToListAsync();
        var available=thumbnails.ToHashSet();
        foreach(var quote in quotes)quote.HasThumbnail=available.Contains(quote.Id);
        return View(quotes);
    }
    [HttpGet]
    public async Task<IActionResult> Thumbnail(Guid id)
    {
        var png=await db.SavedQuoteThumbnails.AsNoTracking().Where(t=>t.QuoteId==id&&t.Quote.UserId==UserId).Select(t=>t.Png).SingleOrDefaultAsync();
        if(png is null)return NotFound();
        Response.Headers["X-Content-Type-Options"]="nosniff";
        Response.Headers["Cross-Origin-Resource-Policy"]="same-origin";
        return File(png,"image/png");
    }
    [HttpPost,EnableRateLimiting("account"),RequestSizeLimit(294912),RequestFormLimits(MultipartBodyLengthLimit=278528,ValueLengthLimit=4096,ValueCountLimit=40)]
    public async Task<IActionResult> Save(QuoteInput input,IFormFile? thumbnail,CancellationToken cancellationToken)
    {
        if(!ModelState.IsValid) return BadRequest(new{message="Confirma los valores y monedas del presupuesto."});
        if(await Mine.CountAsync()>=1000) return BadRequest(new{message="Límite de cotizaciones guardadas alcanzado."});
        var quote=input.Build(UserId);
        if(quote is null) return BadRequest(new{message="Completa al menos un escenario con precio, tipo de cambio, envío y comisiones."});
        if(thumbnail is not null)
        {
            var png=await ThumbnailPng.ReadAsync(thumbnail,cancellationToken);
            if(png is null)return BadRequest(new{message="La foto no cumple el formato o tamaño permitido. Selecciona otra imagen."});
            quote.Thumbnail=new SavedQuoteThumbnail{QuoteId=quote.Id,Png=png};
        }
        db.SavedQuotes.Add(quote);await db.SaveChangesAsync(cancellationToken);
        return Ok(new{message="Cotización guardada.",id=quote.Id});
    }
    [HttpPost]
    public async Task<IActionResult> Favorite(Guid id)
    {
        var quote=await Mine.SingleOrDefaultAsync(q=>q.Id==id);
        if(quote is null) return NotFound();
        quote.Favorite=!quote.Favorite;await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        var quote=await Mine.SingleOrDefaultAsync(q=>q.Id==id);
        if(quote is null) return NotFound();
        db.SavedQuotes.Remove(quote);await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

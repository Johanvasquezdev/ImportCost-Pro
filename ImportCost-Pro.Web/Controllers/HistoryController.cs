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
        return View(await Mine.AsNoTracking().Where(q=>!favorites||q.Favorite).OrderByDescending(q=>q.CreatedAt).Take(100).ToListAsync());
    }
    [HttpPost,EnableRateLimiting("account"),RequestSizeLimit(16384)]
    public async Task<IActionResult> Save(QuoteInput input)
    {
        if(!ModelState.IsValid) return BadRequest(new{message="Confirma los valores y monedas del presupuesto."});
        if(await Mine.CountAsync()>=1000) return BadRequest(new{message="Límite de cotizaciones guardadas alcanzado."});
        var quote=input.Build(UserId);
        if(quote is null) return BadRequest(new{message="Completa al menos un escenario con precio, tipo de cambio, envío y comisiones."});
        db.SavedQuotes.Add(quote);await db.SaveChangesAsync();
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

using ImportCost_Pro.Features.PersonalImport;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ImportCost_Pro.Controllers;

public sealed class PricingController(ExchangeReferences exchange) : Controller
{
    [HttpGet]
    [EnableRateLimiting("reference-rates")]
    [ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public async Task<IActionResult> Exchange(string? from,string? to,CancellationToken cancellationToken)
    {
        if(!ExchangeReferences.ValidCode(from)||!ExchangeReferences.ValidCode(to))return BadRequest(new {message="Confirma ambas monedas."});
        var rate=await exchange.Find(from,to,cancellationToken);
        return rate is null
            ? NotFound(new {message="No hay una referencia reciente disponible para estas monedas. Consulta tu banco o procesador e introduce la tasa manualmente."})
            : Ok(rate);
    }
}

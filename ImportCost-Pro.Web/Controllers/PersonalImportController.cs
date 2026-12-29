using ImportCost_Pro.Features.PersonalImport;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ImportCost_Pro.Controllers;

public sealed class PersonalImportController(ProductLookup lookup) : Controller
{
    public IActionResult Index() => View();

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

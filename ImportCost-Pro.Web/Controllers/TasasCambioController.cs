using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Controla la vista MVC donde se consultan y administran tasas de cambio.
public class TasasCambioController : Controller
{
    // Muestra la vista principal del modulo correspondiente.
    public IActionResult Index()
    {
        return View();
    }
}

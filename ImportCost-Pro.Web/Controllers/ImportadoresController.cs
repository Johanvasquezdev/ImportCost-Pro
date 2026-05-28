using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Controla la vista MVC donde se administran importadores registrados.
public class ImportadoresController : Controller
{
    // Muestra la vista principal del modulo correspondiente.
    public IActionResult Index()
    {
        return View();
    }
}

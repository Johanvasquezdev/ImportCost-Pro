using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Controla la vista MVC donde se registran gastos asociados a importaciones.
public class GastosImportacionController : Controller
{
    // Muestra la vista principal del modulo correspondiente.
    public IActionResult Index()
    {
        return View();
    }
}

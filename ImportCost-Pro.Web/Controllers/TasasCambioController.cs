using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Define la clase TasasCambioController y agrupa su comportamiento principal.
public class TasasCambioController : Controller
{
    // Ejecuta la operacion Index y devuelve el resultado correspondiente.
    public IActionResult Index()
    {
        return View();
    }
}

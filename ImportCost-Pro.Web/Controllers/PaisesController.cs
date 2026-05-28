using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Define la clase PaisesController y agrupa su comportamiento principal.
public class PaisesController : Controller
{
    // Ejecuta la operacion Index y devuelve el resultado correspondiente.
    public IActionResult Index()
    {
        return View();
    }
}

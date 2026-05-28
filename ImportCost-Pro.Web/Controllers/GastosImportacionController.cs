using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Define la clase GastosImportacionController y agrupa su comportamiento principal.
public class GastosImportacionController : Controller
{
    // Ejecuta la operacion Index y devuelve el resultado correspondiente.
    public IActionResult Index()
    {
        return View();
    }
}

using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Define la clase OrdenesController y agrupa su comportamiento principal.
public class OrdenesController : Controller
{
    // Ejecuta la operacion Index y devuelve el resultado correspondiente.
    public IActionResult Index()
    {
        return View();
    }

    // Ejecuta la operacion Create y devuelve el resultado correspondiente.
    public IActionResult Create()
    {
        return View();
    }

    // Ejecuta la operacion LandedCostResult y devuelve el resultado correspondiente.
    public IActionResult LandedCostResult()
    {
        return View();
    }
}

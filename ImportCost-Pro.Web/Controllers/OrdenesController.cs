using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Controla las vistas MVC para listar ordenes, crear importaciones y revisar el landed cost.
public class OrdenesController : Controller
{
    // Muestra la vista principal del modulo correspondiente.
    public IActionResult Index()
    {
        return View();
    }

    // Muestra la vista para registrar una nueva orden de importacion.
    public IActionResult Create()
    {
        return View();
    }

    // Muestra la vista con el resultado del calculo de landed cost.
    public IActionResult LandedCostResult()
    {
        return View();
    }
}

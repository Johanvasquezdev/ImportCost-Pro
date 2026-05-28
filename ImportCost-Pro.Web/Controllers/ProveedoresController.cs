using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Controla la vista MVC donde se administran los proveedores extranjeros del sistema.
public class ProveedoresController : Controller
{
    // Muestra el mantenimiento de proveedores con listado, filtros y formulario modal.
    public IActionResult Index()
    {
        return View();
    }
}

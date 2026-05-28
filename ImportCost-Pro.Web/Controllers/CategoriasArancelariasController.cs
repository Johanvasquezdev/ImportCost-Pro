using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Controla la vista MVC donde se administran las categorias arancelarias de productos importados.
public class CategoriasArancelariasController : Controller
{
    // Muestra el mantenimiento de categorias arancelarias con porcentajes fiscales y estado.
    public IActionResult Index()
    {
        return View();
    }
}

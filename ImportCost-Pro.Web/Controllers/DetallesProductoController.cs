using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Controla las vistas MVC para administrar los productos agregados a cada orden de importacion.
public class DetallesProductoController : Controller
{
    // Muestra el CRUD visual de detalles de productos de la orden pendiente de conectar a servicios y ViewModels.
    public IActionResult Index()
    {
        return View();
    }
}

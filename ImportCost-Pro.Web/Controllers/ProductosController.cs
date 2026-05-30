using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

public class ProductosController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}

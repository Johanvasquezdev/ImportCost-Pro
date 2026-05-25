using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

public class MonedasController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}

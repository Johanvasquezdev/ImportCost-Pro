using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

public class OrdenesController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Create()
    {
        return View();
    }

    public IActionResult LandedCostResult()
    {
        return View();
    }
}

using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

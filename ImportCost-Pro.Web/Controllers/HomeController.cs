using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers
{
    [ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

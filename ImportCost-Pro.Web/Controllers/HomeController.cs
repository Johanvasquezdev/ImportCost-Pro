using ImportCost_Pro.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ImportCost_Pro.Controllers
{
    // Define la clase HomeController y agrupa su comportamiento principal.
    public class HomeController : Controller
    {
        // Ejecuta la operacion Index y devuelve el resultado correspondiente.
        public IActionResult Index()
        {
            return View();
        }

        // Ejecuta la operacion Privacy y devuelve el resultado correspondiente.
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        // Ejecuta la operacion Error y devuelve el resultado correspondiente.
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

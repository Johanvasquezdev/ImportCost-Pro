using ImportCost_Pro.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ImportCost_Pro.Controllers
{
    // Controla las paginas generales del sitio, como el dashboard inicial y la pantalla de privacidad.
    public class HomeController : Controller
    {
        // Muestra la vista principal del modulo correspondiente.
        public IActionResult Index()
        {
            return View();
        }

        // Muestra la pagina de privacidad de la aplicacion web.
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        // Muestra la vista de error con el identificador de la solicitud actual.
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

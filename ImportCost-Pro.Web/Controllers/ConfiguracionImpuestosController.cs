using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

// Controla la vista MVC donde se configuran los parametros fiscales globales.
public class ConfiguracionImpuestosController : Controller
{
    // Muestra el panel de ajustes de ITBIS y tasa de servicio aduanal.
    public IActionResult Index()
    {
        return View();
    }
}

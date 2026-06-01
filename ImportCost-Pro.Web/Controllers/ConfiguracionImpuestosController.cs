using Application.Contracts;
using Application.DTOs.ConfiguracionImpuestos;
using Application.ViewModels.Configuracion;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

public class ConfiguracionController : Controller
{
    private readonly IConfiguracionImpuestosService _configuracionService;

    public ConfiguracionController(IConfiguracionImpuestosService configuracionService)
    {
        _configuracionService = configuracionService;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _configuracionService.ObtenerAsync();

        ConfiguracionImpuestosSelectDto configuracionActual = new();
        ConfiguracionImpuestosCreateDto configuracionDto = new();
        string ultimaActualizacion = string.Empty;

        if (result.Success && result.Data is not null)
        {
            configuracionActual = result.Data;
            configuracionDto = new ConfiguracionImpuestosCreateDto
            {
                PorcentajeITBISDefecto = result.Data.PorcentajeITBISDefecto,
                PorcentajeTasaServicioAduanal = result.Data.PorcentajeTasaServicioAduanal,
                PorcentajeArancelDefecto = result.Data.PorcentajeArancelDefecto
            };
            //ultimaActualizacion = result.Data.UltimaActualizacion;
        }

        var viewModel = new ConfiguracionImpuestosViewModel
        {
            ConfiguracionActual = configuracionActual,
            ConfiguracionDto = configuracionDto,
            UltimaActualizacion = ultimaActualizacion
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ConfiguracionImpuestosViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        var result = await _configuracionService.GuardarAsync(viewModel.ConfiguracionDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(viewModel);
        }

        TempData["Success"] = "Configuración de impuestos guardada exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}

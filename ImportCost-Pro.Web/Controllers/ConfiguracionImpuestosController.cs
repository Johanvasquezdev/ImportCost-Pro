using Microsoft.AspNetCore.Authorization;
using Application.Contracts;
using Application.DTOs.ConfiguracionImpuestos;
using Application.ViewModels.Configuracion;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

[Authorize(Policy="Enterprise")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class ConfiguracionImpuestosController(IConfiguracionImpuestosService configuracionService) : Controller
{
    private readonly IConfiguracionImpuestosService _configuracionService = configuracionService;

    public async Task<IActionResult> Index()
    {
        var result = await _configuracionService.ObtenerAsync();

        ConfiguracionImpuestosSelectDto configuracionActual = new();
        ConfiguracionImpuestosCreateDto configuracionDto = new();

        if (result.Success && result.Data is not null)
        {
            configuracionActual = result.Data;
            configuracionDto = new ConfiguracionImpuestosCreateDto
            {
                PorcentajeITBISDefecto = configuracionActual.PorcentajeITBISDefecto,
                PorcentajeTasaServicioAduanal = configuracionActual.PorcentajeTasaServicioAduanal,
                PorcentajeArancelDefecto = configuracionActual.PorcentajeArancelDefecto
            };
        }

        var viewModel = new ConfiguracionImpuestosViewModel
        {
            ConfiguracionActual = configuracionActual,
            ConfiguracionDto = configuracionDto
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

        TempData["Success"] = "Configuracion de impuestos guardada exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}

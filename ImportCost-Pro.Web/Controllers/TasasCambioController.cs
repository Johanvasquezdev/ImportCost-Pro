using Application.Contracts;
using Application.DTOs.TasasCambio;
using Application.ViewModels.TasasCambio;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

public class TasasCambioController(ITasaCambioService tasaService, IMonedaService monedaService) : Controller
{
    private readonly ITasaCambioService _tasaService = tasaService;
    private readonly IMonedaService _monedaService = monedaService;

    public async Task<IActionResult> Index()
    {
        var result = await _tasaService.ObtenerTodas();
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(new TasaCambioListViewModel());
        }

        var tasas = result.Data!;
        var viewModel = new TasaCambioListViewModel
        {
            Tasas = tasas,
            TotalTasas = tasas.Count(),
            TasasActivas = tasas.Count(t => t.Activo)
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Crear()
    {
        var monedas = await _monedaService.ObtenerActivas();
        var viewModel = new TasaCambioCreateViewModel
        {
            Monedas = monedas.Success ? monedas.Data! : []
        };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(TasaCambioCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        var result = await _tasaService.CrearAsync(viewModel.TasaDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        TempData["Success"] = "Tasa de cambio registrada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var result = await _tasaService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var tasa = result.Data!;
        var monedas = await _monedaService.ObtenerActivas();

        var viewModel = new TasaCambioEditViewModel
        {
            TasaDto = new TasaCambioEditDto
            {
                Id = tasa.Id,
                MonedaOrigenId = tasa.MonedaOrigenId,
                MonedaDestinoId = tasa.MonedaDestinoId,
                Tasa = tasa.Tasa,
                FechaVigencia = tasa.FechaVigencia,
                Activo = tasa.Activo
            },
            Monedas = monedas.Success ? monedas.Data! : []
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(TasaCambioEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        var result = await _tasaService.ActualizarAsync(viewModel.TasaDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        TempData["Success"] = "Tasa de cambio actualizada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Eliminar(int id)
    {
        var result = await _tasaService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data!);
    }

    [HttpPost, ActionName("Eliminar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
        var result = await _tasaService.EliminarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Eliminar), new { id });
        }

        TempData["Success"] = "Tasa de cambio eliminada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task RellenarListasAsync(TasaCambioCreateViewModel viewModel)
    {
        var monedas = await _monedaService.ObtenerActivas();
        viewModel.Monedas = monedas.Success ? monedas.Data! : [];
    }

    private async Task RellenarListasAsync(TasaCambioEditViewModel viewModel)
    {
        var monedas = await _monedaService.ObtenerActivas();
        viewModel.Monedas = monedas.Success ? monedas.Data! : [];
    }
}
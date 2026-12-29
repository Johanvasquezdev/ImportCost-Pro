using Microsoft.AspNetCore.Authorization;
using Application.Contracts;
using Application.DTOs.Monedas;
using Application.ViewModels.Monedas;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

[Authorize(Policy="Enterprise")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class MonedasController(IMonedaService monedaService) : Controller
{
    private readonly IMonedaService _monedaService = monedaService;

    public async Task<IActionResult> Index()
    {
        var result = await _monedaService.ObtenerTodas();
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(new MonedaListViewModel());
        }

        var monedas = result.Data!;
        var local = monedas.FirstOrDefault(m => m.EsMonedaLocal);

        var viewModel = new MonedaListViewModel
        {
            Monedas = monedas,
            TotalMonedas = monedas.Count(),
            MonedasActivas = monedas.Count(m => m.Activa),
            MonedaLocalNombre = local?.Nombre ?? string.Empty
        };

        return View(viewModel);
    }

    public IActionResult Create()
    {
        return View(new MonedaCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MonedaCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        var result = await _monedaService.CrearAsync(viewModel.MonedaDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(viewModel);
        }

        TempData["Success"] = "Moneda creada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result = await _monedaService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var moneda = result.Data!;
        var viewModel = new MonedaEditViewModel
        {
            MonedaDto = new MonedaEditDto
            {
                Id = moneda.Id,
                Nombre = moneda.Nombre,
                CodigoISO = moneda.CodigoISO,
                Simbolo = moneda.Simbolo,
                EsMonedaLocal = moneda.EsMonedaLocal,
                Activa = moneda.Activa
            }
        };

        return View(viewModel);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MonedaEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        var result = await _monedaService.ActualizarAsync(viewModel.MonedaDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(viewModel);
        }

        TempData["Success"] = "Moneda actualizada exitosamente.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        if (await _monedaService.TieneOrdenesAsociadasAsync(id))
        {
            TempData["Error"] = "No se puede eliminar esta moneda porque está siendo usada en órdenes existentes.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _monedaService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _monedaService.TieneOrdenesAsociadasAsync(id))
        {
            TempData["Error"] = "Operación bloqueada: Moneda en uso.";
            return RedirectToAction(nameof(Index));
        }
        var result = await _monedaService.EliminarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Success"] = "Moneda eliminada exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}

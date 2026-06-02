/*using Application.Contracts;
using Application.DTOs.GastosImportacion;
using Application.ViewModels.GastosImportacion;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

public class GastosImportacionController( IGastoImportacionService gastoService, IOrdenImportacionService ordenService, IMonedaService monedaService) : Controller
{
    private readonly IGastoImportacionService _gastoService = gastoService;
    private readonly IOrdenImportacionService _ordenService = ordenService;
    private readonly IMonedaService _monedaService = monedaService;

    public async Task<IActionResult> Index(int ordenId)
    {
        var ordenResult = await _ordenService.ObtenerPorIdAsync(ordenId);
        if (!ordenResult.Success)
        {
            TempData["Error"] = ordenResult.ErrorMessage;
            return RedirectToAction("Index", "OrdenesImportacion");
        }

        var gastosResult = await _gastoService.ObtenerPorOrdenAsync(ordenId);
        var gastos = gastosResult.Success ? gastosResult.Data! : [];

        var viewModel = new GastoImportacionListViewModel
        {
            Gastos = gastos,
            OrdenId = ordenId,
            OrdenNumero = ordenResult.Data!.NumeroOrden,
            MontoTotalFletes = gastos.Where(g => g.Tipo.ToString() == "FleteInternacional").Sum(g => g.Monto),
            MontoTotalSeguros = gastos.Where(g => g.Tipo.ToString() == "SeguroInternacional").Sum(g => g.Monto),
            MontoTotalGastos = gastos.Sum(g => g.Monto)
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Create(int ordenId)
    {
        var ordenResult = await _ordenService.ObtenerPorIdAsync(ordenId);
        if (!ordenResult.Success)
        {
            TempData["Error"] = ordenResult.ErrorMessage;
            return RedirectToAction("Detalle", "OrdenesImportacion", new { id = ordenId });
        }

        if (ordenResult.Data!.Estado.ToString() != "Abierta")
        {
            TempData["Error"] = "Solo se pueden registrar gastos en órdenes en estado Abierta.";
            return RedirectToAction("Detalle", "OrdenesImportacion", new { id = ordenId });
        }

        var monedasResult = await _monedaService.ObtenerActivas();

        var viewModel = new GastoImportacionCreateViewModel
        {
            GastoDto = new GastoImportacionCreateDto {  MonedaId = ordenId },
            Monedas = monedasResult.Success ? monedasResult.Data! : [],
            OrdenId = ordenId
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GastoImportacionCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            var monedasResult = await _monedaService.ObtenerActivas();
            viewModel.Monedas = monedasResult.Success ? monedasResult.Data! : [];
            return View(viewModel);
        }

        var result = await _gastoService.AgregarAsync(viewModel.OrdenId, viewModel.GastoDto);
        if (!result.Success)
        {
            ModelState.AddModelError("", result.ErrorMessage!);

            var monedasResult = await _monedaService.ObtenerActivas();
            viewModel.Monedas = monedasResult.Success ? monedasResult.Data! : [];
            return View(viewModel);
        }

        TempData["Success"] = "Gasto registrado exitosamente.";
        return RedirectToAction("Detalle", "OrdenesImportacion", new { id = viewModel.OrdenId });
    }

    public async Task<IActionResult> Edit(int id, int ordenId)
    {
        var ordenResult = await _ordenService.ObtenerPorIdAsync(ordenId);
        if (!ordenResult.Success)
        {
            TempData["Error"] = ordenResult.ErrorMessage;
            return RedirectToAction("Detalle", "OrdenesImportacion", new { id = ordenId });
        }

        if (ordenResult.Data!.Estado.ToString() != "Abierta")
        {
            TempData["Error"] = "No se puede editar un gasto de una orden que no está abierta.";
            return RedirectToAction("Detalle", "OrdenesImportacion", new { id = ordenId });
        }

        var result = await _gastoService.ObtenerPorIdAsync(id);
        if (!result.Success || result.Data == null)
        {
            TempData["Error"] = result.ErrorMessage ?? "No se encontró el gasto solicitado.";
            return RedirectToAction("Detalle", "OrdenesImportacion", new { id = ordenId });
        }

        var gasto = result.Data;
        var monedasResult = await _monedaService.ObtenerActivas();

        var viewModel = new GastoImportacionEditViewModel
        {
            GastoDto = new GastoImportacionEditDto
            {
                Id = gasto.Id,
                Tipo = gasto.Tipo,
                Monto = gasto.Monto,
                MonedaId = gasto.MonedaId,
                MetodoDistribucion = gasto.MetodoDistribucion,
                Fecha = gasto.Fecha
            },
            Monedas = monedasResult.Success ? monedasResult.Data! : [],
            OrdenId = ordenId
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(GastoImportacionEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            var monedasResult = await _monedaService.ObtenerActivas();
            viewModel.Monedas = monedasResult.Success ? monedasResult.Data! : [];
            return View(viewModel);
        }

        var result = await _gastoService.ActualizarAsync(viewModel.GastoDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);

            var monedasResult = await _monedaService.ObtenerActivas();
            viewModel.Monedas = monedasResult.Success ? monedasResult.Data! : [];
            return View(viewModel);
        }

        TempData["Success"] = "Gasto actualizado exitosamente.";
        return RedirectToAction("Detalle", "OrdenesImportacion", new { id = viewModel.OrdenId });
    }

    public async Task<IActionResult> Delete(int id, int ordenId)
    {
        var result = await _gastoService.ObtenerPorIdAsync(id);
        if (!result.Success || result.Data == null)
        {
            TempData["Error"] = result.ErrorMessage ?? "No se encontró el gasto.";
            return RedirectToAction("Detalle", "OrdenesImportacion", new { id = ordenId });
        }

        ViewBag.OrdenId = ordenId;
        return View(result.Data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int ordenId)
    {
        var result = await _gastoService.EliminarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage!;
            return RedirectToAction(nameof(Delete), new { id, ordenId });
        }

        TempData["Success"] = "Gasto eliminado exitosamente.";
        return RedirectToAction("Detalle", "OrdenesImportacion", new { id = ordenId });
    }
}
*/
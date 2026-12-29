using Microsoft.AspNetCore.Authorization;
using Application.Contracts;
using Application.DTOs.OrdenesImportacion;
using Application.ViewModels.Ordenes;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

[Authorize(Policy="Enterprise")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class OrdenesImportacionController( IOrdenImportacionService ordenService, IImportadorService importadorService, IProveedorService proveedorService, IPaisService paisService, 
    IMonedaService monedaService, IDetalleProductoService detalleService, IGastoImportacionService gastoService, ILandedCostService landedCostService) : Controller
{
    #region private fields
    private readonly IOrdenImportacionService _ordenService = ordenService;
    private readonly IImportadorService _importadorService = importadorService;
    private readonly IProveedorService _proveedorService = proveedorService;
    private readonly IPaisService _paisService = paisService;
    private readonly IMonedaService _monedaService = monedaService;
    private readonly IDetalleProductoService _detalleService = detalleService;
    private readonly IGastoImportacionService _gastoService = gastoService;
    private readonly ILandedCostService _landedCostService = landedCostService;
    #endregion

    public async Task<IActionResult> Index()
    {
        var result = await _ordenService.ObtenerTodas();
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(new OrdenImportacionListViewModel());
        }

        var ordenes = result.Data!;
        var viewModel = new OrdenImportacionListViewModel
        {
            Ordenes = ordenes,
            TotalOrdenes = ordenes.Count(),
            OrdenesAbiertas = ordenes.Count(o => o.Estado.ToString() == "Abierta"),
            OrdenesCalculadas = ordenes.Count(o => o.Estado.ToString() == "Calculada"),
            OrdenesCerradas = ordenes.Count(o => o.Estado.ToString() == "Cerrada"),
            OrdenesCanceladas = ordenes.Count(o => o.Estado.ToString() == "Cancelada")
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Detail(int id)
    {
        var ordenResult = await _ordenService.ObtenerPorIdAsync(id);
        if (!ordenResult.Success)
        {
            TempData["Error"] = ordenResult.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var orden = ordenResult.Data!;
        var productosResult = await _detalleService.ObtenerPorOrdenAsync(id);
        var gastosResult = await _gastoService.ObtenerPorOrdenAsync(id);

        var esAbierta = orden.Estado.ToString() == "Abierta";
        var esCalculada = orden.Estado.ToString() == "Calculada";

        var viewModel = new OrdenImportacionDetailViewModel
        {
            Orden = orden,
            Productos = productosResult.Success ? productosResult.Data! : [],
            Gastos = gastosResult.Success ? gastosResult.Data! : [],
            PuedeAgregarProductos = esAbierta,
            PuedeAgregarGastos = esAbierta,
            PuedeCalcular = esAbierta,
            PuedeGuardarCalculo = esAbierta,
            PuedeCerrar = esCalculada,
            PuedeCancelar = esAbierta
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Create()
    {
        var viewModel = new OrdenImportacionCreateViewModel();
        await RellenarListasAsync(viewModel);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrdenImportacionCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        var result = await _ordenService.CrearAsync(viewModel.OrdenDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        TempData["Success"] = "Orden de importacion creada exitosamente.";
        return RedirectToAction(nameof(Detail), new { id = result.Data!.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result = await _ordenService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var orden = result.Data!;

        if (orden.Estado.ToString() is "Cerrada" or "Cancelada")
        {
            TempData["Error"] = "No se puede editar esta orden porque está cerrada o cancelada.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        var viewModel = new OrdenImportacionEditViewModel
        {
            OrdenDto = new OrdenImportacionEditDto
            {
                Id = orden.Id,
                NumeroOrden = orden.NumeroOrden,
                ImportadorId = orden.ImportadorId,
                ProveedorId = orden.ProveedorId,
                PaisOrigenId = orden.PaisOrigenId,
                MonedaId = orden.MonedaId,
                FechaOrden = orden.FechaOrden,
                ModalidadTransporte = orden.ModalidadTransporte,
                Observaciones = orden.Observaciones
            }
        };

        await RellenarListasAsync(viewModel);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(OrdenImportacionEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        var result = await _ordenService.ActualizarAsync(viewModel.OrdenDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        TempData["Success"] = "Orden de importacion actualizada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (await _ordenService.TieneProductosAsync(id))
        {
            TempData["Error"] = "No se puede eliminar una orden con productos asociados.";
            return RedirectToAction(nameof(Index));
        }
        var result = await _ordenService.ObtenerPorIdAsync(id);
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
        if (await _ordenService.TieneProductosAsync(id))
        {
            TempData["Error"] = "Operación bloqueada: Orden con productos asociados.";
            return RedirectToAction(nameof(Index));
        }
        var result = await _ordenService.EliminarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Success"] = "Orden de importacion eliminada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Calculate(int id)
    {
        var result = await _landedCostService.CalcularAsync(id);
        var datos = result.Data!;
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Detail), new { id });
        }
        var ordenResult = await _ordenService.ObtenerPorIdAsync(id);
        var orden = ordenResult.Data!;
        if (orden.Estado.ToString() != "Abierta")
        {
            TempData["Error"] = "La orden no puede ser calculada en su estado actual.";
            return RedirectToAction(nameof(Detail), new { id });
        }
        return View("Calculate", result.Data);
    }

    [HttpPost, ActionName("Calculate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CalculateConfirmed(int id)
    {
        var result = await _landedCostService.GuardarCalculoOficialAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["Success"] = "Calculo oficial guardado.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    public async Task<IActionResult> Cancelled(int id)
    {
        var result = await _ordenService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }

    [HttpPost, ActionName("Cancelled")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelledConfirmed(int id)
    {
        var result = await _ordenService.CancelarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["Success"] = "Orden cancelada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Closed(int id)
    {
        var result = await _ordenService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        if (result.Data!.Estado.ToString() != "Calculada")
        {
            TempData["Error"] = "Solo se puede cerrar una orden en estado Calculada.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        return View(result.Data);
    }

    [HttpPost, ActionName("Closed")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClosedConfirmado(int id)
    {
        var result = await _ordenService.CerrarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["Success"] = "Orden cerrada exitosamente.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    public async Task<IActionResult> BillingDetails(int id)
    {
        var result = await _landedCostService.ObtenerCalculoOficialAsync(id);

        if (!result.Success)
        {
            TempData["Error"] = "No se encontro un calculo oficial para esta orden.";
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }

    #region private methods
    private async Task RellenarListasAsync(OrdenImportacionCreateViewModel viewModel)
    {
        var importadores = await _importadorService.ObtenerActivosAsync();
        var proveedores = await _proveedorService.ObtenerActivosAsync();
        var paises = await _paisService.ObtenerActivosAsync();
        var monedas = await _monedaService.ObtenerActivasAsync();

        viewModel.Importadores = importadores.Success ? importadores.Data! : [];
        viewModel.Proveedores = proveedores.Success ? proveedores.Data! : [];
        viewModel.Paises = paises.Success ? paises.Data! : [];
        viewModel.Monedas = monedas.Success ? monedas.Data! : [];
    }

    private async Task RellenarListasAsync(OrdenImportacionEditViewModel viewModel)
    {
        var importadores = await _importadorService.ObtenerActivosAsync();
        var proveedores = await _proveedorService.ObtenerActivosAsync();
        var paises = await _paisService.ObtenerActivosAsync();
        var monedas = await _monedaService.ObtenerActivasAsync();

        viewModel.Importadores = importadores.Success ? importadores.Data! : [];
        viewModel.Proveedores = proveedores.Success ? proveedores.Data! : [];
        viewModel.Paises = paises.Success ? paises.Data! : [];
        viewModel.Monedas = monedas.Success ? monedas.Data! : [];
    }
    #endregion
}

using Microsoft.AspNetCore.Authorization;
using Application.Contracts;
using Application.DTOs.DetalleProductos;
using Application.ViewModels.DetallesProducto;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

[Authorize(Policy="Enterprise")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class DetallesProductoController( IDetalleProductoService detalleService, IOrdenImportacionService ordenService, IProductoService productoService) : Controller
{
    private readonly IDetalleProductoService _detalleService = detalleService;
    private readonly IOrdenImportacionService _ordenService = ordenService;
    private readonly IProductoService _productoService = productoService;

    public async Task<IActionResult> Index(int ordenId)
    {
        var ordenResult = await _ordenService.ObtenerPorIdAsync(ordenId);
        if (!ordenResult.Success)
        {
            TempData["Error"] = ordenResult.ErrorMessage;
            return RedirectToAction("Index", "OrdenesImportacion");
        }

        var detallesResult = await _detalleService.ObtenerPorOrdenAsync(ordenId);
        var detalles = detallesResult.Success ? detallesResult.Data! : [];

        var viewModel = new DetalleProductoListViewModel
        {
            Detalles = detalles,
            OrdenId = ordenId,
            OrdenNumero = ordenResult.Data!.NumeroOrden,
            FOBTotal = detalles.Sum(d => d.FOBSubtotal),
            TotalProductos = detalles.Count()
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Create(int ordenId)
    {
        var ordenResult = await _ordenService.ObtenerPorIdAsync(ordenId);
        if (!ordenResult.Success)
        {
            TempData["Error"] = ordenResult.ErrorMessage;
            return RedirectToAction("Detail", "OrdenesImportacion", new { id = ordenId });
        }

        if (ordenResult.Data!.Estado.ToString() != "Abierta")
        {
            TempData["Error"] = "Solo se pueden agregar productos a Ordenes en estado Abierta.";
            return RedirectToAction("Detail", "OrdenesImportacion", new { id = ordenId });
        }

        var productosResult = await _productoService.ObtenerActivosAsync();

        var viewModel = new DetalleProductoCreateViewModel
        {
            DetalleDto = new DetalleProductoCreateDto { ProductoId = ordenId },
            Productos = productosResult.Success ? productosResult.Data! : [],
            OrdenId = ordenId
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DetalleProductoCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            var productosResult = await _productoService.ObtenerActivosAsync();
            viewModel.Productos = productosResult.Success ? productosResult.Data! : [];
            return View(viewModel);
        }

        var result = await _detalleService.AgregarAsync(viewModel.OrdenId, viewModel.DetalleDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            var productosResult = await _productoService.ObtenerActivosAsync();
            viewModel.Productos = productosResult.Success ? productosResult.Data! : [];
            return View(viewModel);
        }

        TempData["Success"] = "Producto agregado a la orden exitosamente.";
        return RedirectToAction("Detail", "OrdenesImportacion", new { id = viewModel.OrdenId });
    }

    public async Task<IActionResult> Edit(int id, int ordenId)
    {
        var ordenResult = await _ordenService.ObtenerPorIdAsync(ordenId);
        if (!ordenResult.Success)
        {
            TempData["Error"] = ordenResult.ErrorMessage;
            return RedirectToAction("Detail", "OrdenesImportacion", new { id = ordenId });
        }

        if (ordenResult.Data!.Estado.ToString() != "Abierta")
        {
            TempData["Error"] = "No se puede editar un producto en una orden que no esta abierta.";
            return RedirectToAction("Detail", "OrdenesImportacion", new { id = ordenId });
        }

        var result = await _detalleService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction("Detail", "OrdenesImportacion", new { id = ordenId });
        }

        var detalle = result.Data!;
        var viewModel = new DetalleProductoEditViewModel
        {
            DetalleDto = new DetalleProductoEditDto
            {
                Id = detalle.Id,
                Cantidad = detalle.Cantidad,
                PrecioUnitarioFOB = detalle.PrecioUnitarioFOB,
                MargenDeseado = detalle.MargenDeseado
            },
            OrdenId = ordenId,
            ProductoNombre = detalle.ProductoNombre
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DetalleProductoEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        var result = await _detalleService.ActualizarAsync(viewModel.DetalleDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(viewModel);
        }

        TempData["Success"] = "Producto actualizado exitosamente.";
        return RedirectToAction("Detail", "OrdenesImportacion", new { id = viewModel.OrdenId });
    }

    public async Task<IActionResult> Delete(int id, int ordenId)
    {
        var result = await _detalleService.ObtenerPorIdAsync(id); 
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction("Detail", "OrdenesImportacion", new { id = ordenId });
        }

        ViewBag.OrdenId = ordenId;
        return View(result.Data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int ordenId)
    {
        var result = await _detalleService.EliminarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Delete), new { id, ordenId });
        }

        TempData["Success"] = "Producto eliminado de la orden exitosamente.";
        return RedirectToAction("Detail", "OrdenesImportacion", new { id = ordenId });
    }
}

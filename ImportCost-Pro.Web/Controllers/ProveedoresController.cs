using Microsoft.AspNetCore.Authorization;
using Application.Contracts;
using Application.DTOs.Proveedores;
using Application.ViewModels.Proveedores;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

[Authorize(Policy="Enterprise")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class ProveedoresController(IProveedorService proveedorService, IPaisService paisService, IMonedaService monedaService) : Controller
{
    private readonly IProveedorService _proveedorService = proveedorService;
    private readonly IPaisService _paisService = paisService;
    private readonly IMonedaService _monedaService = monedaService;

    public async Task<IActionResult> Index()
    {
        var result = await _proveedorService.ObtenerTodosAsync();
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(new ProveedorListViewModel());
        }

        var proveedores = result.Data!;
        var viewModel = new ProveedorListViewModel
        {
            Proveedores = proveedores,
            TotalProveedores = proveedores.Count(),
            ProveedoresActivos = proveedores.Count(p => p.Activo)
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Create()
    {
        var paises = await _paisService.ObtenerActivosAsync();
        var monedas = await _monedaService.ObtenerActivas();

        var viewModel = new ProveedorCreateViewModel
        {
            Paises = paises.Success ? paises.Data! : [],
            Monedas = monedas.Success ? monedas.Data! : []
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProveedorCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            var paises = await _paisService.ObtenerActivosAsync();
            var monedas = await _monedaService.ObtenerActivas();
            viewModel.Paises = paises.Success ? paises.Data! : [];
            viewModel.Monedas = monedas.Success ? monedas.Data! : [];

            return View(viewModel);
        }

        var result = await _proveedorService.CrearAsync(viewModel.ProveedorDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);

            var paises = await _paisService.ObtenerActivosAsync();
            var monedas = await _monedaService.ObtenerActivas();
            viewModel.Paises = paises.Success ? paises.Data! : [];
            viewModel.Monedas = monedas.Success ? monedas.Data! : [];

            return View(viewModel);
        }

        TempData["Success"] = "Proveedor creado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result = await _proveedorService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var proveedor = result.Data!;
        var paises = await _paisService.ObtenerActivosAsync();
        var monedas = await _monedaService.ObtenerActivas();

        var viewModel = new ProveedorEditViewModel
        {
            ProveedorDto = new ProveedorEditDto
            {
                Id = proveedor.Id,
                Nombre = proveedor.Nombre,
                PaisId = proveedor.PaisId,
                MonedaId = proveedor.MonedaId,
                Contacto = proveedor.Contacto,
                Email = proveedor.Email,
                Telefono = proveedor.Telefono,
                Activo = proveedor.Activo
            },
            Paises = paises.Success ? paises.Data! : [],
            Monedas = monedas.Success ? monedas.Data! : []
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProveedorEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            var paises = await _paisService.ObtenerActivosAsync();
            var monedas = await _monedaService.ObtenerActivas();
            viewModel.Paises = paises.Success ? paises.Data! : [];
            viewModel.Monedas = monedas.Success ? monedas.Data! : [];

            return View(viewModel);
        }

        var result = await _proveedorService.ActualizarAsync(viewModel.ProveedorDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);

            var paises = await _paisService.ObtenerActivosAsync();
            var monedas = await _monedaService.ObtenerActivas();
            viewModel.Paises = paises.Success ? paises.Data! : [];
            viewModel.Monedas = monedas.Success ? monedas.Data! : [];

            return View(viewModel);
        }

        TempData["Success"] = "Proveedor actualizado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (await _proveedorService.TieneOrdenesAsociadasAsync(id))
        {
            TempData["Error"] = "No se puede eliminar este proveedor, esta siendo usado en ordenes existentes.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _proveedorService.ObtenerPorIdAsync(id);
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
        if (await _proveedorService.TieneOrdenesAsociadasAsync(id))
        {
            TempData["Error"] = "Operacion bloqueada: este proveedor tiene una orden activa.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _proveedorService.EliminarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Success"] = "Proveedor eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}

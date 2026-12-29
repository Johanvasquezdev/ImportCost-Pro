using Microsoft.AspNetCore.Authorization;
using Application.Contracts;
using Application.DTOs.Importadores;
using Application.ViewModels.Importadores;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

[Authorize(Policy="Enterprise")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class ImportadoresController(IImportadorService importadorService, IPaisService paisService) : Controller
{
    private readonly IImportadorService _importadorService = importadorService;
    private readonly IPaisService _paisService = paisService;

    public async Task<IActionResult> Index()
    {
        var result = await _importadorService.ObtenerTodosAsync();
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(new ImportadorListViewModel());
        }

        var importadores = result.Data!;
        var viewModel = new ImportadorListViewModel
        {
            Importadores = importadores,
            TotalImportadores = importadores.Count(),
            ImportadoresActivos = importadores.Count(i => i.Activo)
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Create()
    {
        var paises = await _paisService.ObtenerActivosAsync();
        var viewModel = new ImportadorCreateViewModel
        {
            Paises = paises.Success ? paises.Data! : []
        };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ImportadorCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            var paises = await _paisService.ObtenerActivosAsync();
            viewModel.Paises = paises.Success ? paises.Data! : [];
            return View(viewModel);
        }

        var result = await _importadorService.CrearAsync(viewModel.ImportadorDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            var paises = await _paisService.ObtenerActivosAsync();
            viewModel.Paises = paises.Success ? paises.Data! : [];
            return View(viewModel);
        }

        TempData["Success"] = "Importador creado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result = await _importadorService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var importador = result.Data!;
        var paises = await _paisService.ObtenerActivosAsync();

        var viewModel = new ImportadorEditViewModel
        {
            ImportadorDto = new ImportadorEditDto
            {
                Id = importador.Id,
                Nombre = importador.Nombre,
                RNC = importador.RNC,
                PaisId = importador.PaisId,
                Telefono = importador.Telefono,
                Email = importador.Email,
                Direccion = importador.Direccion,
                Activo = importador.Activo
            },
            Paises = paises.Success ? paises.Data! : []
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ImportadorEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            var paises = await _paisService.ObtenerActivosAsync();
            viewModel.Paises = paises.Success ? paises.Data! : [];
            return View(viewModel);
        }

        var result = await _importadorService.ActualizarAsync(viewModel.ImportadorDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            var paises = await _paisService.ObtenerActivosAsync();
            viewModel.Paises = paises.Success ? paises.Data! : [];
            return View(viewModel);
        }

        TempData["Success"] = "Importador actualizado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (await _importadorService.TieneOrdenesAsociadasAsync(id))
        {
            TempData["Error"] = "No se puede eliminar este importador porque tiene ordenes de importacion asociadas.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _importadorService.ObtenerPorIdAsync(id);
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
        if (await _importadorService.TieneOrdenesAsociadasAsync(id))
        {
            TempData["Error"] = "Operacion bloqueada: El importador esta siendo utilizado en ordenes existentes.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _importadorService.EliminarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Success"] = "Importador eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}

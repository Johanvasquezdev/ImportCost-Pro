using Microsoft.AspNetCore.Authorization;
using Application.Contracts;
using Application.DTOs.Paises;
using Application.ViewModels.Paises;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

[Authorize(Policy="Enterprise")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class PaisesController(IPaisService paisService) : Controller
{
    private readonly IPaisService _paisService = paisService;

    public async Task<IActionResult> Index()
    {
        var resultado = await _paisService.ObtenerTodosAsync();
        var viewModel = new PaisListViewModel
        {
            Paises = resultado.Data!.ToList()
        };

        return View(viewModel);
    }

    public IActionResult Create()
    {
        return View(new PaisCreateViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(PaisCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var resultado = await _paisService.CrearAsync(model.PaisDto);

        if (!resultado.Success)
        {
            ModelState.AddModelError(string.Empty, resultado.ErrorMessage ?? "Error al guardar el pais.");
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var pais = await _paisService.ObtenerPorIdAsync(id);
        var paises = pais.Data!;
        if (!pais.Success || pais.Data == null) return NotFound();

        var viewModel = new PaisEditViewModel
        {
            PaisDto = new PaisEditDto
            {
                Id = paises.Id,
                Nombre = paises.Nombre,
                CodigoISO = paises.CodigoISO,
                Activo = paises.Activo
            }
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PaisEditViewModel model)
    {
        if (id != model.PaisDto.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var resultado = await _paisService.ActualizarAsync(model.PaisDto);

        if (!resultado.Success)
        {
            ModelState.AddModelError(string.Empty, resultado.ErrorMessage ?? "Error al actualizar el país.");
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (await _paisService.TieneOrdenesAsociadasAsync(id))
        {
            TempData["Error"] = "No se puede eliminar este pais porque esta siendo usado en ordenes existentes.";
            return RedirectToAction(nameof(Index));
        }

        var pais = await _paisService.ObtenerPorIdAsync(id);
        var paises = pais.Data!;
        if (pais == null || pais.Data == null) return NotFound();

        var paisDto = new PaisSelectDto
        {
            Id = paises.Id,
            Nombre = paises.Nombre,
            CodigoISO = paises.CodigoISO,
            Activo = paises.Activo
        };

        return View(paisDto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _paisService.TieneOrdenesAsociadasAsync(id))
        {
            TempData["Error"] = "No se puede eliminar este pais porque esta siendo usado en ordenes existentes.";
            return RedirectToAction(nameof(Index));
        }

        var resultado = await _paisService.EliminarAsync(id);
        if (!resultado.Success)
        {
            var pais = await _paisService.ObtenerPorIdAsync(id);
            var paises = pais.Data!;
            ModelState.AddModelError(string.Empty, resultado.ErrorMessage ?? "No se pudo eliminar el país.");

            var paisDto = pais?.Data != null ? new PaisSelectDto
            {
                Id = paises.Id,
                Nombre = paises.Nombre,
                CodigoISO = paises.CodigoISO
            } : new PaisSelectDto();

            return View(paisDto);
        }

        return RedirectToAction(nameof(Index));
    }

}

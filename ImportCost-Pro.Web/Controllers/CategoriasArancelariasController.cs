using Microsoft.AspNetCore.Authorization;
using Application.Contracts;
using Application.DTOs.CategoriasArancelarias;
using Application.ViewModels.CategoriasArancelarias;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

[Authorize(Policy="Enterprise")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class CategoriasArancelariasController(ICategoriaArancelariaService categoriaService) : Controller
{
    private readonly ICategoriaArancelariaService _categoriaService = categoriaService;

    public async Task<IActionResult> Index()
    {
        var result = await _categoriaService.ObtenerTodasAsync();
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(new CategoriaArancelariaListViewModel());
        }

        var categorias = result.Data!;
        foreach (var cat in categorias)
        {
            cat.EstaEnUso = await _categoriaService.TieneProductosAsync(cat.Id);
        }
        var viewModel = new CategoriaArancelariaListViewModel
        {
            Categorias = categorias,
            TotalCategorias = categorias.Count(),
            CategoriasActivas = categorias.Count(c => c.Activa)
        };

        return View(viewModel);
    }

    public IActionResult Create()
    {
        return View(new CategoriaArancelariaCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoriaArancelariaCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        var result = await _categoriaService.CrearAsync(viewModel.CategoriaDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(viewModel);
        }

        TempData["Success"] = "Categoria arancelaria creada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result = await _categoriaService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var categoria = result.Data!;
        var tieneProductos = await _categoriaService.TieneProductosAsync(id);

        var viewModel = new CategoriaArancelariaEditViewModel
        {
            CategoriaDto = new CategoriaArancelariaEditDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Codigo = categoria.Codigo,
                PorcentajeArancel = categoria.PorcentajeArancel,
                AplicaITBIS = categoria.AplicaITBIS,
                AplicaImpuestoSelectivo = categoria.AplicaImpuestoSelectivo,
                PorcentajeITBIS = categoria.PorcentajeITBIS,
                PorcentajeImpuestoSelectivo = categoria.PorcentajeImpuestoSelectivo,
                Activa = categoria.Activa,
                EstaEnUso = tieneProductos
            },
           PuedeCambiarPorcentajes = !tieneProductos
        };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoriaArancelariaEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        var result = await _categoriaService.ActualizarAsync(viewModel.CategoriaDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(viewModel);
        }

        TempData["Success"] = "Categoria arancelaria actualizada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (await _categoriaService.TieneProductosAsync(id))
        {
            TempData["Error"] = "No se puede eliminar esta categoria arancelaria porque esta asociada a productos.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _categoriaService.ObtenerPorIdAsync(id);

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
        if (await _categoriaService.TieneProductosAsync(id))
        {
            TempData["Error"] = "Operacion bloqueada: La categoria sigue en uso.";
            return RedirectToAction(nameof(Index));
        }

        await _categoriaService.EliminarAsync(id);
        TempData["Success"] = "Eliminado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}


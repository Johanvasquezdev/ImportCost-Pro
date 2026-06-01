using Application.Contracts;
using Application.DTOs.CategoriasArancelarias;
using Application.ViewModels.CategoriasArancelarias;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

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
        var viewModel = new CategoriaArancelariaListViewModel
        {
            Categorias = categorias,
            TotalCategorias = categorias.Count(),
            CategoriasActivas = categorias.Count(c => c.Activa)
        };

        return View(viewModel);
    }

    public IActionResult Crear()
    {
        return View(new CategoriaArancelariaCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CategoriaArancelariaCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        var result = await _categoriaService.CrearAsync(viewModel.CategoriaDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(viewModel);
        }

        TempData["Success"] = "Categoría arancelaria creada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var result = await _categoriaService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var categoria = result.Data!;
        //var tieneProductos = await _categoriaService.TieneProductosAsync(id);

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
                //EstaEnUso = tieneProductos.IsSuccess && tieneProductos.Value.Count > 0
            },
           // PuedeCambiarPorcentajes = !tieneProductos.IsSuccess || !tieneProductos.Value
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(CategoriaArancelariaEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        var result = await _categoriaService.ActualizarAsync(viewModel.CategoriaDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(viewModel);
        }

        TempData["Success"] = "Categoría arancelaria actualizada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Eliminar(int id)
    {
        var result = await _categoriaService.ObtenerPorIdAsync(id);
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
        var result = await _categoriaService.EliminarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Eliminar), new { id });
        }

        TempData["Success"] = "Categoría arancelaria eliminada exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}


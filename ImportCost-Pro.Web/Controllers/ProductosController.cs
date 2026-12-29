using Microsoft.AspNetCore.Authorization;
using Application.Contracts;
using Application.DTOs.Productos;
using Application.ViewModels.Productos;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

[Authorize(Policy="Enterprise")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class ProductosController( IProductoService productoService, ICategoriaArancelariaService categoriaService) : Controller
{
    private readonly IProductoService _productoService = productoService;
    private readonly ICategoriaArancelariaService _categoriaService = categoriaService;

    public async Task<IActionResult> Index()
    {
        var result = await _productoService.ObtenerTodosAsync();
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(new ProductoListViewModel());
        }

        var productos = result.Data!;
        var viewModel = new ProductoListViewModel
        {
            Productos = productos,
            TotalProductos = productos.Count(),
            ProductosActivos = productos.Count(p => p.Activo),
            ProductosInactivos = productos.Count(p => !p.Activo)
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Create()
    {
        var categorias = await _categoriaService.ObtenerActivasAsync();
        var viewModel = new ProductoCreateViewModel
        {
            CategoriasArancelarias = categorias.Success ? categorias.Data! : []
        };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductoCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            var categorias = await _categoriaService.ObtenerActivasAsync();
            viewModel.CategoriasArancelarias = categorias.Success ? categorias.Data! : [];
            return View(viewModel);
        }

        var result = await _productoService.CrearAsync(viewModel.ProductoDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            var categorias = await _categoriaService.ObtenerActivasAsync();
            viewModel.CategoriasArancelarias = categorias.Success ? categorias.Data! : [];
            return View(viewModel);
        }

        TempData["Success"] = "Producto creado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result = await _productoService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var producto = result.Data!;
        var categorias = await _categoriaService.ObtenerActivasAsync();
        var tieneOrdenes = await _productoService.TieneOrdenesAsync(id);

        var viewModel = new ProductoEditViewModel
        {
            ProductoDto = new ProductoEditDto
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Codigo = producto.Codigo,
                Descripcion = producto.Descripcion,
                CategoriaArancelariaId = producto.CategoriaArancelariaId,
                Peso = producto.Peso,
                Largo = producto.Largo,
                Ancho = producto.Ancho,
                Alto = producto.Alto,
                UnidadMedida = producto.UnidadMedida,
                Activo = producto.Activo
            },
            CategoriasArancelarias = categorias.Success ? categorias.Data! : [],
            PuedeCambiarCategoria = !tieneOrdenes
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductoEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            var categorias = await _categoriaService.ObtenerActivasAsync();
            viewModel.CategoriasArancelarias = categorias.Success ? categorias.Data! : [];

            var tieneOrdenes = await _productoService.TieneOrdenesAsync(viewModel.ProductoDto.Id);
            viewModel.PuedeCambiarCategoria = !tieneOrdenes;

            return View(viewModel);
        }

        var result = await _productoService.ActualizarAsync(viewModel.ProductoDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);

            var categorias = await _categoriaService.ObtenerActivasAsync();
            viewModel.CategoriasArancelarias = categorias.Success ? categorias.Data! : [];

            var tieneOrdenes = await _productoService.TieneOrdenesAsync(viewModel.ProductoDto.Id);
            viewModel.PuedeCambiarCategoria = !tieneOrdenes;

            return View(viewModel);
        }

        TempData["Success"] = "Producto actualizado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var result = await _productoService.ObtenerPorIdAsync(id);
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
        var result = await _productoService.EliminarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Success"] = "Producto eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}

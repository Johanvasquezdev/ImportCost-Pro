using Application.Contracts;
using Application.DTOs.Productos;
using Application.ViewModels.Productos;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

public class ProductosController(
    IProductoService productoService,
    ICategoriaArancelariaService categoriaService) : Controller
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

    public async Task<IActionResult> Crear()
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
    public async Task<IActionResult> Crear(ProductoCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        var result = await _productoService.CrearAsync(viewModel.ProductoDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        TempData["Success"] = "Producto creado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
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
            PuedeCambiarCategoria = !tieneOrdenes.Success || !tieneOrdenes.Data
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(ProductoEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        var result = await _productoService.ActualizarAsync(viewModel.ProductoDto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await RellenarListasAsync(viewModel);
            return View(viewModel);
        }

        TempData["Success"] = "Producto actualizado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Eliminar(int id)
    {
        var result = await _productoService.ObtenerPorIdAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }

    [HttpPost, ActionName("Eliminar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
        var result = await _productoService.EliminarAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Eliminar), new { id });
        }

        TempData["Success"] = "Producto eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task RellenarListasAsync(ProductoCreateViewModel viewModel)
    {
        var categorias = await _categoriaService.ObtenerActivasAsync();
        viewModel.CategoriasArancelarias = categorias.Success ? categorias.Data ! : [];
    }

    private async Task RellenarListasAsync(ProductoEditViewModel viewModel)
    {
        var categorias = await _categoriaService.ObtenerActivasAsync();
        viewModel.CategoriasArancelarias = categorias.Success ? categorias.Data ! : [];
    }
}

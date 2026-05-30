using Application.Contracts;
using Application.DTOs.Paises;
using ImportCost_Pro.ViewModels.PaisesViewModel;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

public class PaisesController(IPaisService paisService) : Controller
{
    private IPaisService _paisService = paisService;

    public async Task<IActionResult> Index()
    {
        var paises = await _paisService.ObtenerTodosAsync();
        return View(paises);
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

        var dto = new PaisCreateDto
        {
            Nombre = model.Nombre,
            CodigoISO = model.CodigoISO,
            Activo = true
        };

        var resultado = await _paisService.CrearAsync(dto);

        if (!resultado.Success)
        {
            ModelState.AddModelError(string.Empty, resultado.ErrorMessage ?? "Error desconocido.");
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var pais = await _paisService.ObtenerPorIdAsync(id);
        if (pais == null) return NotFound();

        var viewModel = new PaisEditViewModel
        {
            Id = pais.Id,
            Nombre = pais.Nombre,
            CodigoISO = pais.CodigoISO,
            Estado = pais.Estado
        };

        return View(viewModel);
    }
}

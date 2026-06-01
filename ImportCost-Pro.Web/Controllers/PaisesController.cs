using Application.Contracts;
using Application.DTOs.Paises;
using Application.ViewModels.Paises;
using Microsoft.AspNetCore.Mvc;

namespace ImportCost_Pro.Controllers;

public class PaisesController(IPaisService paisService) : Controller
{
    private IPaisService _paisService = paisService;

    public async Task<IActionResult> Index()
    {
        var result = await _paisService.ObtenerTodosAsync();
        return View(result.Data);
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
            ModelState.AddModelError(string.Empty, resultado.ErrorMessage ?? "Error desconocido.");
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var pais = await _paisService.ObtenerPorIdAsync(id);
        if (!pais.Success || pais.Data is null) return NotFound();

        var viewModel = new PaisEditViewModel
        {
            PaisDto = new PaisEditDto
            {
                Id = pais.Data.Id,
                Nombre = pais.Data.Nombre,
                CodigoISO = pais.Data.CodigoISO,
                Activo = pais.Data.Activo
            }
        };

        return View(viewModel);
    }
}

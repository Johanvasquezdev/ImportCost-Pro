using Application.DTOs.Monedas;

namespace Application.ViewModels.Monedas;

/// <summary>
/// ViewModel para editar una moneda existente.
/// Contiene el DTO de editar moneda.
/// </summary>
public class MonedaEditViewModel
{
    public MonedaEditDto MonedaDto { get; set; } = new();
}

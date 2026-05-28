using Application.DTOs.Monedas;

namespace Application.ViewModels.Monedas;

/// <summary>
/// ViewModel para crear una nueva moneda.
/// Contiene el DTO de crear moneda.
/// </summary>
public class MonedaCreateViewModel
{
    public MonedaCreateDto MonedaDto { get; set; } = new();
}

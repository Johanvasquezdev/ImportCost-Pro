using Application.DTOs.Monedas;
using Application.DTOs.TasasCambio;

namespace Application.ViewModels.TasasCambio;

/// <summary>
/// ViewModel para crear una nueva tasa de cambio.
/// Contiene el DTO de crear tasa + lista de monedas.
/// </summary>
public class TasaCambioCreateViewModel
{
    public TasaCambioCreateDto TasaDto { get; set; } = new();
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
}

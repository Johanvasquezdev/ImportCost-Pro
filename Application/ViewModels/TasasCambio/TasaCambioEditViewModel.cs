using Application.DTOs.Monedas;
using Application.DTOs.TasasCambio;

namespace Application.ViewModels.TasasCambio;

/// <summary>
/// ViewModel para editar una tasa de cambio existente.
/// Contiene el DTO de editar tasa + lista de monedas.
/// </summary>
public class TasaCambioEditViewModel
{
    public TasaCambioEditDto TasaDto { get; set; } = new();
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
}

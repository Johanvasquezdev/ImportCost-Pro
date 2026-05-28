using Application.DTOs.Monedas;

namespace Application.ViewModels.Monedas;

/// <summary>
/// ViewModel para listar monedas.
/// Contiene lista de monedas y estadísticas.
/// </summary>
public class MonedaListViewModel
{
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public int TotalMonedas { get; set; }
    public int MonedasActivas { get; set; }
    public string MonedaLocalNombre { get; set; } = string.Empty;
}

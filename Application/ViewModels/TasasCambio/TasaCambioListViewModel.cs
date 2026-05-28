using Application.DTOs.TasasCambio;

namespace Application.ViewModels.TasasCambio;

/// <summary>
/// ViewModel para listar tasas de cambio.
/// Contiene lista de tasas y estadísticas.
/// </summary>
public class TasaCambioListViewModel
{
    public IEnumerable<TasaCambioSelectDto> Tasas { get; set; } = [];
    public int TotalTasas { get; set; }
    public int TasasActivas { get; set; }
}

using Application.DTOs.TasasCambio;

namespace Application.ViewModels.TasasCambio;

public class TasaCambioListViewModel
{
    public IEnumerable<TasaCambioSelectDto> Tasas { get; set; } = [];
    public int TotalTasas { get; set; }
    public int TasasActivas { get; set; }
}

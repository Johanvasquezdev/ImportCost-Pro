using Application.DTOs.Monedas;

namespace Application.ViewModels.Monedas;

public class MonedaListViewModel
{
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public int TotalMonedas { get; set; }
    public int MonedasActivas { get; set; }
    public string MonedaLocalNombre { get; set; } = string.Empty;
}

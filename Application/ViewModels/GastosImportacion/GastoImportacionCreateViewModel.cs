using Application.DTOs.GastosImportacion;
using Application.DTOs.Monedas;

namespace Application.ViewModels.GastosImportacion;

/// <summary>
/// ViewModel para registrar un gasto de importación en una orden.
/// Contiene el DTO de crear gasto + lista de monedas disponibles.
/// </summary>
public class GastoImportacionCreateViewModel
{
    public GastoImportacionCreateDto GastoDto { get; set; } = new();
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public int OrdenId { get; set; }
}

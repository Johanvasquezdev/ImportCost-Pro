using Application.DTOs.GastosImportacion;
using Application.DTOs.Monedas;

namespace Application.ViewModels.GastosImportacion;

/// <summary>
/// ViewModel para editar un gasto de importación.
/// Contiene el DTO de editar gasto + lista de monedas.
/// </summary>
public class GastoImportacionEditViewModel
{
    public GastoImportacionEditDto GastoDto { get; set; } = new();
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public int OrdenId { get; set; }
}

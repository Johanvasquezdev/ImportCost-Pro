using Application.DTOs.GastosImportacion;

namespace Application.ViewModels.GastosImportacion;

/// <summary>
/// ViewModel para listar gastos de una orden de importación.
/// Contiene lista de gastos + estadísticas de montos.
/// </summary>
public class GastoImportacionListViewModel
{
    public IEnumerable<GastoImportacionSelectDto> Gastos { get; set; } = [];
    public int OrdenId { get; set; }
    public string OrdenNumero { get; set; } = string.Empty;
    public decimal MontoTotalFletes { get; set; }
    public decimal MontoTotalSeguros { get; set; }
    public decimal MontoTotalGastos { get; set; }
}

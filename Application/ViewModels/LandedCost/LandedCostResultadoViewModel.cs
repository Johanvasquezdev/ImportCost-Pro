using Application.DTOs.LandedCost;

namespace Application.ViewModels.LandedCost;

/// <summary>
/// ViewModel para mostrar el resultado oficial guardado de landed cost.
/// Contiene el resultado + permisos y contexto de la orden.
/// </summary>
public class LandedCostResultadoViewModel
{
    public LandedCostResumenDto Resultado { get; set; } = new();
    public int OrdenId { get; set; }
    public string OrdenNumero { get; set; } = string.Empty;
    public DateTime FechaCalculo { get; set; }
    public bool PuedeCerrarOrden { get; set; }
}

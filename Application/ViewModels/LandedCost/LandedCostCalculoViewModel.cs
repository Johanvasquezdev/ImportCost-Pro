using Application.DTOs.LandedCost;

namespace Application.ViewModels.LandedCost;

/// <summary>
/// ViewModel para mostrar el cálculo de landed cost.
/// Contiene el resultado del cálculo + permisos de acción (guardar, cerrar orden).
/// </summary>
public class LandedCostCalculoViewModel
{
    public LandedCostResumenDto Calculo { get; set; } = new();
    public int OrdenId { get; set; }
    public string OrdenNumero { get; set; } = string.Empty;
    public bool PuedeGuardar { get; set; }
    public bool EsOficial { get; set; }
}

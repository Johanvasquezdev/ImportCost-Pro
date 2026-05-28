using Application.DTOs.DetalleProductos;
using Application.DTOs.GastosImportacion;
using Application.DTOs.OrdenesImportacion;

namespace Application.ViewModels.Ordenes;

/// <summary>
/// ViewModel para el detalle de una orden de importación.
/// Muestra la orden, productos agregados, gastos y permisos de acción.
/// </summary>
public class OrdenImportacionDetailViewModel
{
    public OrdenImportacionSelectDto Orden { get; set; } = new();
    public IEnumerable<DetalleProductoSelectDto> Productos { get; set; } = [];
    public IEnumerable<GastoImportacionSelectDto> Gastos { get; set; } = [];

    public bool PuedeAgregarProductos { get; set; }
    public bool PuedeAgregarGastos { get; set; }
    public bool PuedeCalcular { get; set; }
    public bool PuedeGuardarCalculo { get; set; }
    public bool PuedeCerrar { get; set; }
    public bool PuedeCancelar { get; set; }
}

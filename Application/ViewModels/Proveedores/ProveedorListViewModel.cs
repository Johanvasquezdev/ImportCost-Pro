using Application.DTOs.Proveedores;

namespace Application.ViewModels.Proveedores;

/// <summary>
/// ViewModel para listar proveedores.
/// Contiene lista de proveedores y estadísticas.
/// </summary>
public class ProveedorListViewModel
{
    public IEnumerable<ProveedorSelectDto> Proveedores { get; set; } = [];
    public int TotalProveedores { get; set; }
    public int ProveedoresActivos { get; set; }
}

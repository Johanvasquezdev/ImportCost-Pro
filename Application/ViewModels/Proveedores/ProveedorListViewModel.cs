using Application.DTOs.Proveedores;

namespace Application.ViewModels.Proveedores;

public class ProveedorListViewModel
{
    public IEnumerable<ProveedorSelectDto> Proveedores { get; set; } = [];
    public int TotalProveedores { get; set; }
    public int ProveedoresActivos { get; set; }
}

using Application.DTOs.Monedas;
using Application.DTOs.Paises;
using Application.DTOs.Proveedores;

namespace Application.ViewModels.Proveedores;

/// <summary>
/// ViewModel para crear un nuevo proveedor.
/// Contiene el DTO de crear proveedor + listas de países y monedas.
/// </summary>
public class ProveedorCreateViewModel
{
    public ProveedorCreateDto ProveedorDto { get; set; } = new();
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
}

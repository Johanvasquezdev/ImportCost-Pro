using Application.DTOs.Monedas;
using Application.DTOs.Paises;
using Application.DTOs.Proveedores;

namespace Application.ViewModels.Proveedores;

/// <summary>
/// ViewModel para editar un proveedor existente.
/// Contiene el DTO de editar proveedor + listas de países y monedas.
/// Flags indican si puede cambiar país/moneda (depende de órdenes existentes).
/// </summary>
public class ProveedorEditViewModel
{
    public ProveedorEditDto ProveedorDto { get; set; } = new();
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    public bool PuedeCambiarPais { get; set; }
    public bool PuedeCambiarMoneda { get; set; }
}

using Application.DTOs.Importadores;
using Application.DTOs.Monedas;
using Application.DTOs.OrdenesImportacion;
using Application.DTOs.Paises;
using Application.DTOs.Proveedores;

namespace Application.ViewModels.Ordenes;

/// <summary>
/// ViewModel para crear una nueva orden de importación.
/// Contiene el DTO de crear orden + listas de entidades relacionadas para dropdown.
/// </summary>
public class OrdenImportacionCreateViewModel
{
    public OrdenImportacionCreateDto OrdenDto { get; set; } = new();
    public IEnumerable<ImportadorSelectDto> Importadores { get; set; } = [];
    public IEnumerable<ProveedorSelectDto> Proveedores { get; set; } = [];
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
}

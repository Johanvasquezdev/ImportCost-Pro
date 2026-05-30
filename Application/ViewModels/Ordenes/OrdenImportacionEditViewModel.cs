using System.ComponentModel.DataAnnotations;
using Application.DTOs.Importadores;
using Application.Validators;
using Application.DTOs.Monedas;
using Application.DTOs.OrdenesImportacion;
using Application.DTOs.Paises;
using Application.DTOs.Proveedores;

namespace Application.ViewModels.Ordenes;

/// <summary>
/// ViewModel para editar una orden de importación.
/// Contiene el DTO de editar orden + listas de entidades relacionadas.
/// </summary>
public class OrdenImportacionEditViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Los datos de la orden de importacion son requeridos.")]
    public OrdenImportacionEditDto OrdenDto { get; set; } = new();
    public IEnumerable<ImportadorSelectDto> Importadores { get; set; } = [];
    public IEnumerable<ProveedorSelectDto> Proveedores { get; set; } = [];
    public IEnumerable<PaisSelectDto> Paises { get; set; } = [];
    public IEnumerable<MonedaSelectDto> Monedas { get; set; } = [];
    /// <summary>
    /// Ejecuta validaciones MVC server-side sobre los datos capturados por el formulario.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        ViewModelValidation.Validate(OrdenDto, nameof(OrdenDto));
}

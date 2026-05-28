using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Paises;

// Define la clase PaisSelectDto y agrupa su comportamiento principal.
public class PaisSelectDto
{
    [Required(ErrorMessage = "El identificador del país es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador del país debe ser mayor que 0.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del país es requerido.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código ISO es requerido.")]
    [StringLength(3, MinimumLength = 2, ErrorMessage = "El código ISO debe tener entre 2 y 3 caracteres.")]
    public string CodigoISO { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado es requerido.")]
    public bool Activo { get; set; }
    public string EstadoTexto => Activo ? "Activo" : "Inactivo";
}

// Define la clase PaisCreateDto y agrupa su comportamiento principal.
public class PaisCreateDto
{
    [Required(ErrorMessage = "El nombre del país es requerido.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    [Display(Name = "Nombre del país")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código ISO es requerido.")]
    [StringLength(3, MinimumLength = 2, ErrorMessage = "El código ISO debe tener entre 2 y 3 caracteres.")]
    [Display(Name = "Código ISO")]
    public string CodigoISO { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado es requerido.")]
    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}

// Define la clase PaisEditDto y agrupa su comportamiento principal.
public class PaisEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del país es requerido.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    [Display(Name = "Nombre del país")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código ISO es requerido.")]
    [StringLength(3, MinimumLength = 2, ErrorMessage = "El código ISO debe tener entre 2 y 3 caracteres.")]
    [Display(Name = "Código ISO")]
    public string CodigoISO { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado es requerido.")]
    [Display(Name = "Activo")]
    public bool Activo { get; set; }
}

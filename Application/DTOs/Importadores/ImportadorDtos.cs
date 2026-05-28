using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Importadores;

// Define la clase ImportadorSelectDto y agrupa su comportamiento principal.
public class ImportadorSelectDto
{
    [Required(ErrorMessage = "El identificador del importador es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador del importador debe ser mayor que 0.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del importador es requerido.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El RNC o identificación fiscal es requerido.")]
    [StringLength(20, ErrorMessage = "El RNC no puede superar 20 caracteres.")]
    public string RNC { get; set; } = string.Empty;
}

// Define la clase ImportadorCreateDto y agrupa su comportamiento principal.
public class ImportadorCreateDto
{
    [Required(ErrorMessage = "El nombre del importador es requerido.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar 150 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El RNC o identificación fiscal es requerido.")]
    [StringLength(20, ErrorMessage = "El RNC no puede superar 20 caracteres.")]
    [Display(Name = "RNC / Identificación fiscal")]
    public string RNC { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [StringLength(150)]
    [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(200)]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}

// Define la clase ImportadorEditDto y agrupa su comportamiento principal.
public class ImportadorEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del importador es requerido.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El RNC o identificación fiscal es requerido.")]
    [StringLength(20)]
    [Display(Name = "RNC / Identificación fiscal")]
    public string RNC { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [StringLength(150)]
    [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(200)]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; }
}

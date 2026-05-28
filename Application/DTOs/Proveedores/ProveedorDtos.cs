using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Proveedores;

// Define la clase ProveedorSelectDto y agrupa su comportamiento principal.
public class ProveedorSelectDto
{
    [Required(ErrorMessage = "El identificador del proveedor es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador del proveedor debe ser mayor que 0.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del proveedor es requerido.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El país de origen es requerido.")]
    [StringLength(100, ErrorMessage = "El nombre del país no puede superar 100 caracteres.")]
    public string PaisNombre { get; set; } = string.Empty;
}

// Define la clase ProveedorCreateDto y agrupa su comportamiento principal.
public class ProveedorCreateDto
{
    [Required(ErrorMessage = "El nombre del proveedor es requerido.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El país de origen es requerido.")]
    [Display(Name = "País de origen")]
    public int PaisId { get; set; }

    [Required(ErrorMessage = "La moneda principal es requerida.")]
    [Display(Name = "Moneda principal")]
    public int MonedaId { get; set; }

    [StringLength(100)]
    [Display(Name = "Contacto")]
    public string? Contacto { get; set; }

    [StringLength(150)]
    [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(20)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}

// Define la clase ProveedorEditDto y agrupa su comportamiento principal.
public class ProveedorEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del proveedor es requerido.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El país de origen es requerido.")]
    [Display(Name = "País de origen")]
    public int PaisId { get; set; }

    [Required(ErrorMessage = "La moneda principal es requerida.")]
    [Display(Name = "Moneda principal")]
    public int MonedaId { get; set; }

    [StringLength(100)]
    [Display(Name = "Contacto")]
    public string? Contacto { get; set; }

    [StringLength(150)]
    [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(20)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; }

    public bool TieneOrdenes { get; set; }
}

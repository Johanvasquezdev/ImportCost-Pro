using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Monedas;

// Define la clase MonedaSelectDto y agrupa su comportamiento principal.
public class MonedaSelectDto
{
    [Required(ErrorMessage = "El identificador de la moneda es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador de la moneda debe ser mayor que 0.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la moneda es requerido.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código ISO es requerido.")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "El código ISO debe tener exactamente 3 caracteres.")]
    public string CodigoISO { get; set; } = string.Empty;

    [Required(ErrorMessage = "El símbolo es requerido.")]
    [StringLength(10, ErrorMessage = "El símbolo no puede superar 10 caracteres.")]
    public string Simbolo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La configuracion de moneda local es requerida.")]
    public bool EsMonedaLocal { get; set; }

    [Required(ErrorMessage = "El estado de la moneda es requerido.")]
    public bool Activa { get; set; }
    public string EstadoTexto => Activa ? "Activa" : "Inactiva";
    public string EsLocalTexto => EsMonedaLocal ? "Sí" : "No";
}

// Define la clase MonedaCreateDto y agrupa su comportamiento principal.
public class MonedaCreateDto
{
    [Required(ErrorMessage = "El nombre de la moneda es requerido.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    [Display(Name = "Nombre de la moneda")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código ISO es requerido.")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "El código ISO debe tener exactamente 3 caracteres.")]
    [Display(Name = "Código ISO")]
    public string CodigoISO { get; set; } = string.Empty;

    [Required(ErrorMessage = "El símbolo es requerido.")]
    [StringLength(10, ErrorMessage = "El símbolo no puede superar 10 caracteres.")]
    [Display(Name = "Símbolo")]
    public string Simbolo { get; set; } = string.Empty;

    [Display(Name = "Es moneda local")]
    public bool EsMonedaLocal { get; set; }

    [Display(Name = "Activa")]
    public bool Activa { get; set; } = true;
}

// Define la clase MonedaEditDto y agrupa su comportamiento principal.
public class MonedaEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la moneda es requerido.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres.")]
    [Display(Name = "Nombre de la moneda")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código ISO es requerido.")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "El código ISO debe tener exactamente 3 caracteres.")]
    [Display(Name = "Código ISO")]
    public string CodigoISO { get; set; } = string.Empty;

    [Required(ErrorMessage = "El símbolo es requerido.")]
    [StringLength(10, ErrorMessage = "El símbolo no puede superar 10 caracteres.")]
    [Display(Name = "Símbolo")]
    public string Simbolo { get; set; } = string.Empty;

    [Display(Name = "Es moneda local")]
    public bool EsMonedaLocal { get; set; }

    [Display(Name = "Activa")]
    public bool Activa { get; set; }
}

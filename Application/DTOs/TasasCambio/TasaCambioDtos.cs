using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.TasasCambio;

// Transporta los datos de consulta de TasaCambio hacia las vistas y servicios consumidores.
public class TasaCambioSelectDto
{
    [Required(ErrorMessage = "El identificador de la tasa es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador de la tasa debe ser mayor que 0.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "La moneda de origen es requerida.")]
    [StringLength(100, ErrorMessage = "El nombre de la moneda no puede superar 100 caracteres.")]
    public string MonedaOrigenNombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código ISO de origen es requerido.")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "El código ISO debe tener exactamente 3 caracteres.")]
    public string MonedaOrigenCodigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La moneda de destino es requerida.")]
    [StringLength(100, ErrorMessage = "El nombre de la moneda no puede superar 100 caracteres.")]
    public string MonedaDestinoNombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código ISO de destino es requerido.")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "El código ISO debe tener exactamente 3 caracteres.")]
    public string MonedaDestinoCodigo { get; set; } = string.Empty;

    [Range(0.000001, double.MaxValue, ErrorMessage = "La tasa debe ser mayor que 0.")]
    public decimal Tasa { get; set; }

    [Required(ErrorMessage = "La fecha de vigencia es requerida.")]
    public DateTime FechaVigencia { get; set; }

    [Required(ErrorMessage = "El estado es requerido.")]
    public bool Activa { get; set; }
    public string EstadoTexto => Activa ? "Activa" : "Inactiva";
}

// Recibe los datos necesarios para crear un registro de TasaCambio desde la capa web.
public class TasaCambioCreateDto
{
    [Required(ErrorMessage = "La moneda de origen es requerida.")]
    [Display(Name = "Moneda origen")]
    public int MonedaOrigenId { get; set; }

    [Required(ErrorMessage = "La moneda de destino es requerida.")]
    [Display(Name = "Moneda destino")]
    public int MonedaDestinoId { get; set; }

    [Required(ErrorMessage = "La tasa es requerida.")]
    [Range(0.000001, double.MaxValue, ErrorMessage = "La tasa debe ser mayor que 0.")]
    [Display(Name = "Tasa")]
    public decimal Tasa { get; set; }

    [Required(ErrorMessage = "La fecha de vigencia es requerida.")]
    [Display(Name = "Fecha de vigencia")]
    [DataType(DataType.Date)]
    public DateTime FechaVigencia { get; set; } = DateTime.Today;

    [Display(Name = "Activa")]
    public bool Activa { get; set; } = true;
}

// Recibe los datos necesarios para actualizar un registro existente de TasaCambio.
public class TasaCambioEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La moneda de origen es requerida.")]
    [Display(Name = "Moneda origen")]
    public int MonedaOrigenId { get; set; }

    [Required(ErrorMessage = "La moneda de destino es requerida.")]
    [Display(Name = "Moneda destino")]
    public int MonedaDestinoId { get; set; }

    [Required(ErrorMessage = "La tasa es requerida.")]
    [Range(0.000001, double.MaxValue, ErrorMessage = "La tasa debe ser mayor que 0.")]
    [Display(Name = "Tasa")]
    public decimal Tasa { get; set; }

    [Required(ErrorMessage = "La fecha de vigencia es requerida.")]
    [Display(Name = "Fecha de vigencia")]
    [DataType(DataType.Date)]
    public DateTime FechaVigencia { get; set; }

    [Display(Name = "Activa")]
    public bool Activa { get; set; }
}

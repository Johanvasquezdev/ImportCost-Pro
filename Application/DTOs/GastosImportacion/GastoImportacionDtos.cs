using System.ComponentModel.DataAnnotations;
using Application.Common;

namespace Application.DTOs.GastosImportacion;

// Transporta los datos de consulta de GastoImportacion hacia las vistas y servicios consumidores.
public class GastoImportacionSelectDto
{
    [Required(ErrorMessage = "El identificador del gasto es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador del gasto debe ser mayor que 0.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El tipo de gasto es requerido.")]
    public TipoGasto Tipo { get; set; }
    public string TipoNombre => Tipo.ToString();

    [Required(ErrorMessage = "La moneda es requerida.")]
    [StringLength(100, ErrorMessage = "El nombre de la moneda no puede superar 100 caracteres.")]
    public string MonedaNombre { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor que 0.")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "La fecha es requerida.")]
    [Display(Name = "Fecha")]
    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; }

    [Required(ErrorMessage = "El método de distribución es requerido.")]
    public MetodoDistribucion MetodoDistribucion { get; set; }
    public string MetodoNombre => MetodoDistribucion.ToString();
}

// Recibe los datos necesarios para crear un registro de GastoImportacion desde la capa web.
public class GastoImportacionCreateDto
{
    [Required(ErrorMessage = "El tipo de gasto es requerido.")]
    [Display(Name = "Tipo de gasto")]
    public TipoGasto Tipo { get; set; }

    [Required(ErrorMessage = "La moneda es requerida.")]
    [Display(Name = "Moneda")]
    public int MonedaId { get; set; }

    [Required(ErrorMessage = "El monto es requerido.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor que 0.")]
    [Display(Name = "Monto")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "La fecha es requerida.")]
    [Display(Name = "Fecha")]
    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El método de distribución es requerido.")]
    [Display(Name = "Método de distribución")]
    public MetodoDistribucion MetodoDistribucion { get; set; }
}

// Recibe los datos necesarios para actualizar un registro existente de GastoImportacion.
public class GastoImportacionEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El monto es requerido.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor que 0.")]
    [Display(Name = "Monto")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "La fecha es requerida.")]
    [Display(Name = "Fecha")]
    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El método de distribución es requerido.")]
    [Display(Name = "Método de distribución")]
    public MetodoDistribucion MetodoDistribucion { get; set; }
}

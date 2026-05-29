using System.ComponentModel.DataAnnotations;
using Application.Common;

namespace Application.DTOs.OrdenesImportacion;

// Transporta los datos de consulta de OrdenImportacion hacia las vistas y servicios consumidores.
public class OrdenImportacionSelectDto
{
    [Required(ErrorMessage = "El identificador de la orden es requerido.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador de la orden debe ser mayor que 0.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El número de orden es requerido.")]
    [StringLength(50, ErrorMessage = "El número de orden no puede superar 50 caracteres.")]
    public string NumeroOrden { get; set; } = string.Empty;

    [Required(ErrorMessage = "El importador es requerido.")]
    [StringLength(150, ErrorMessage = "El nombre del importador no puede superar 150 caracteres.")]
    public string ImportadorNombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El proveedor es requerido.")]
    [StringLength(150, ErrorMessage = "El nombre del proveedor no puede superar 150 caracteres.")]
    public string ProveedorNombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El país de origen es requerido.")]
    [StringLength(100, ErrorMessage = "El país de origen no puede superar 100 caracteres.")]
    public string PaisOrigenNombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La moneda es requerida.")]
    [StringLength(100, ErrorMessage = "El nombre de la moneda no puede superar 100 caracteres.")]
    public string MonedaNombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de la orden es requerida.")]
    public DateTime FechaOrden { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El total FOB debe ser mayor o igual que 0.")]
    public decimal FOBTotal { get; set; }

    [Required(ErrorMessage = "El estado de la orden es requerido.")]
    public EstadoOrden Estado { get; set; }
    public string EstadoTexto => Estado.ToString();
    [Required(ErrorMessage = "La información de cálculo oficial es requerida.")]
    public bool TieneCalculoOficial { get; set; }
    public bool PuedeEditar => Estado == EstadoOrden.Abierta;
    public bool PuedeCalcular => Estado is EstadoOrden.Abierta or EstadoOrden.Calculada;
    public bool PuedeCerrar => Estado == EstadoOrden.Calculada && TieneCalculoOficial;
    public bool PuedeCancelar => Estado == EstadoOrden.Abierta;
    public bool PuedeEliminar => !TieneCalculoOficial;
}

// Recibe los datos necesarios para crear un registro de OrdenImportacion desde la capa web.
public class OrdenImportacionCreateDto
{
    [Required(ErrorMessage = "El número de orden es requerido.")]
    [StringLength(50)]
    [Display(Name = "Número de orden")]
    public string NumeroOrden { get; set; } = string.Empty;

    [Required(ErrorMessage = "El importador es requerido.")]
    [Display(Name = "Importador")]
    public int ImportadorId { get; set; }

    [Required(ErrorMessage = "El proveedor es requerido.")]
    [Display(Name = "Proveedor")]
    public int ProveedorId { get; set; }

    [Required(ErrorMessage = "El país de origen es requerido.")]
    [Display(Name = "País de origen")]
    public int PaisOrigenId { get; set; }

    [Required(ErrorMessage = "La moneda es requerida.")]
    [Display(Name = "Moneda")]
    public int MonedaId { get; set; }

    [Required(ErrorMessage = "La fecha de la orden es requerida.")]
    [Display(Name = "Fecha de orden")]
    [DataType(DataType.Date)]
    public DateTime FechaOrden { get; set; } = DateTime.Today;

    [StringLength(500)]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }
}

// Recibe los datos necesarios para actualizar un registro existente de OrdenImportacion.
public class OrdenImportacionEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El número de orden es requerido.")]
    [StringLength(50)]
    [Display(Name = "Número de orden")]
    public string NumeroOrden { get; set; } = string.Empty;

    [Required(ErrorMessage = "El importador es requerido.")]
    [Display(Name = "Importador")]
    public int ImportadorId { get; set; }

    [Required(ErrorMessage = "El proveedor es requerido.")]
    [Display(Name = "Proveedor")]
    public int ProveedorId { get; set; }

    [Required(ErrorMessage = "El país de origen es requerido.")]
    [Display(Name = "País de origen")]
    public int PaisOrigenId { get; set; }

    [Required(ErrorMessage = "La moneda es requerida.")]
    [Display(Name = "Moneda")]
    public int MonedaId { get; set; }

    [Required(ErrorMessage = "La fecha de la orden es requerida.")]
    [Display(Name = "Fecha de orden")]
    [DataType(DataType.Date)]
    public DateTime FechaOrden { get; set; }

    [StringLength(500)]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    public EstadoOrden Estado { get; set; }
    public bool TieneCalculoOficial { get; set; }
}

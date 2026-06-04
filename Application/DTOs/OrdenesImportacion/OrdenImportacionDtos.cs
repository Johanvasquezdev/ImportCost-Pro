using Persistence.Common;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.OrdenesImportacion;

// Transporta los datos de consulta de OrdenImportacion hacia las vistas y servicios consumidores.
public class OrdenImportacionSelectDto
{
    public int Id { get; set; }
    public string NumeroOrden { get; set; } = string.Empty;
    public int ImportadorId { get; set; }
    public string ImportadorNombre { get; set; } = string.Empty;
    public int ProveedorId { get; set; }
    public string ProveedorNombre { get; set; } = string.Empty;
    public int PaisOrigenId { get; set; }
    public string PaisOrigenNombre { get; set; } = string.Empty;
    public int MonedaId { get; set; }
    public string MonedaNombre { get; set; } = string.Empty;
    public DateTime FechaOrden { get; set; }
    public string ModalidadTransporte { get; set; } = string.Empty;
    public string? Observaciones { get; set; }

    public decimal FOBTotal { get; set; }
    public EstadoOrden Estado { get; set; }
    public string EstadoTexto => Estado.ToString();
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
    public string NumeroOrden { get; set; } = string.Empty;
    public int ImportadorId { get; set; }
    public int ProveedorId { get; set; }
    public int PaisOrigenId { get; set; }
    public int MonedaId { get; set; }
    public DateTime FechaOrden { get; set; } = DateTime.Today;
    [Required(ErrorMessage = "La modalidad de transporte es obligatoria.")]
    [AllowedValues("Maritimo", "Aereo", "Terrestre", "Multimodal", ErrorMessage = "Modalidad inválida.")]
    public string ModalidadTransporte { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
}

// Recibe los datos necesarios para actualizar un registro existente de OrdenImportacion.
public class OrdenImportacionEditDto
{
    public int Id { get; set; }
    public string NumeroOrden { get; set; } = string.Empty;
    public int ImportadorId { get; set; }
    public int ProveedorId { get; set; }
    public int PaisOrigenId { get; set; }
    public int MonedaId { get; set; }
    public DateTime FechaOrden { get; set; }
    public string ModalidadTransporte { get; set; } = string.Empty;
    public string? Observaciones { get; set; }

    public EstadoOrden Estado { get; set; }
    public bool TieneCalculoOficial { get; set; }
}

using Persistence.Common;

namespace Application.DTOs.GastosImportacion;

// Transporta los datos de consulta de GastoImportacion hacia las vistas y servicios consumidores.
public class GastoImportacionSelectDto
{
    public int Id { get; set; }
    public int OrdenId { get; set; }
    public TipoGasto Tipo { get; set; }
    public string TipoNombre => Tipo.ToString();
    public int MonedaId { get; set; }
    public string MonedaNombre { get; set; } = string.Empty;

    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public MetodoDistribucion MetodoDistribucion { get; set; }
    public string MetodoNombre => MetodoDistribucion.ToString();

    public string? OrdenNumero { get; set; }
}

// Recibe los datos necesarios para crear un registro de GastoImportacion desde la capa web.
public class GastoImportacionCreateDto
{
    public int OrdenImportacionId { get; set; }
    public TipoGasto Tipo { get; set; }
    public int MonedaId { get; set; }
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Today;
    public MetodoDistribucion MetodoDistribucion { get; set; }
}

// Recibe los datos necesarios para actualizar un registro existente de GastoImportacion.
public class GastoImportacionEditDto
{
    public int Id { get; set; }
    public TipoGasto Tipo { get; set; }
    public int MonedaId { get; set; }
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Today;
    public MetodoDistribucion MetodoDistribucion { get; set; }
}

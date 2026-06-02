namespace Application.DTOs.TasasCambio;

// Transporta los datos de consulta de TasaCambio hacia las vistas y servicios consumidores.
public class TasaCambioSelectDto
{
    public int Id { get; set; }
    public int MonedaOrigenId { get; set; }
    public string MonedaOrigenNombre { get; set; } = string.Empty;
    public string MonedaOrigenCodigo { get; set; } = string.Empty;
    public int MonedaDestinoId { get; set; }
    public string MonedaDestinoNombre { get; set; } = string.Empty;
    public string MonedaDestinoCodigo { get; set; } = string.Empty;

    public decimal Tasa { get; set; }
    public DateTime FechaVigencia { get; set; }
    public bool Activa { get; set; }
    public bool Activo { get => Activa; set => Activa = value; }
    public string EstadoTexto => Activa ? "Activa" : "Inactiva";
}

// Recibe los datos necesarios para crear un registro de TasaCambio desde la capa web.
public class TasaCambioCreateDto
{
    public int MonedaOrigenId { get; set; }
    public int MonedaDestinoId { get; set; }
    public decimal Tasa { get; set; }
    public DateTime FechaVigencia { get; set; } = DateTime.Today;
    public bool Activa { get; set; } = true;
}

// Recibe los datos necesarios para actualizar un registro existente de TasaCambio.
public class TasaCambioEditDto
{
    public int Id { get; set; }
    public int MonedaOrigenId { get; set; }
    public int MonedaDestinoId { get; set; }
    public decimal Tasa { get; set; }
    public DateTime FechaVigencia { get; set; }
    public bool Activa { get; set; }
    public bool Activo { get => Activa; set => Activa = value; }
}

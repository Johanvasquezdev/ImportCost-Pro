namespace Application.DTOs.Monedas;

// Transporta los datos de consulta de Moneda hacia las vistas y servicios consumidores.
public class MonedaSelectDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public string Simbolo { get; set; } = string.Empty;
    public bool EsMonedaLocal { get; set; }
    public bool Activa { get; set; }
    public bool Activo { get => Activa; set => Activa = value; }
    public string EstadoTexto => Activa ? "Activa" : "Inactiva";
    public string EsLocalTexto => EsMonedaLocal ? "Sí" : "No";
}

// Recibe los datos necesarios para crear un registro de Moneda desde la capa web.
public class MonedaCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public string Simbolo { get; set; } = string.Empty;
    public bool EsMonedaLocal { get; set; }
    public bool Activa { get; set; } = true;
}

// Recibe los datos necesarios para actualizar un registro existente de Moneda.
public class MonedaEditDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public string Simbolo { get; set; } = string.Empty;
    public bool EsMonedaLocal { get; set; }
    public bool Activa { get; set; }
    public bool Activo { get => Activa; set => Activa = value; }
}

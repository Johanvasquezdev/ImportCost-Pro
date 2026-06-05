namespace Application.DTOs.Monedas;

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
    public string EsLocalTexto => EsMonedaLocal ? "SÃ­" : "No";
}

public class MonedaCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public string Simbolo { get; set; } = string.Empty;
    public bool EsMonedaLocal { get; set; }
    public bool Activa { get; set; } = true;
}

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

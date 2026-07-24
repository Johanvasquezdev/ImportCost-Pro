namespace Application.DTOs.Paises;

public class PaisSelectDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public string EstadoTexto => Activo ? "Activo" : "Inactivo";
}

public class PaisCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}

public class PaisEditDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

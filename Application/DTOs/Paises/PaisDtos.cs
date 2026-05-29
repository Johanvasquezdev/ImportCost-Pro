namespace Application.DTOs.Paises;

// Transporta los datos de consulta de Pais hacia las vistas y servicios consumidores.
public class PaisSelectDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public string EstadoTexto => Activo ? "Activo" : "Inactivo";
}

// Recibe los datos necesarios para crear un registro de Pais desde la capa web.
public class PaisCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}

// Recibe los datos necesarios para actualizar un registro existente de Pais.
public class PaisEditDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoISO { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

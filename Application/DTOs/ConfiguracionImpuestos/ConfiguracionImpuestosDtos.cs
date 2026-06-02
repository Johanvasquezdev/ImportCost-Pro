namespace Application.DTOs.ConfiguracionImpuestos;

// Transporta los datos de consulta de ConfiguracionImpuestos hacia las vistas y servicios consumidores.
public class ConfiguracionImpuestosSelectDto
{
    public int Id { get; set; }

    public decimal PorcentajeTasaServicioAduanal { get; set; }

    public decimal PorcentajeITBISDefecto { get; set; }

    public decimal PorcentajeArancelDefecto { get; set; }

    public DateTime UltimaActualizacion { get; set; }
}

// Recibe los datos necesarios para crear un registro de ConfiguracionImpuestos desde la capa web.
public class ConfiguracionImpuestosCreateDto
{
    public decimal PorcentajeTasaServicioAduanal { get; set; }
    public decimal PorcentajeITBISDefecto { get; set; }
    public decimal PorcentajeArancelDefecto { get; set; }
}

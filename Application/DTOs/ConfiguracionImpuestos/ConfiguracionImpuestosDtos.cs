namespace Application.DTOs.ConfiguracionImpuestos;

public class ConfiguracionImpuestosSelectDto
{
    public int Id { get; set; }

    public decimal PorcentajeTasaServicioAduanal { get; set; }

    public decimal PorcentajeITBISDefecto { get; set; }

    public decimal PorcentajeArancelDefecto { get; set; }

    public DateTime UltimaActualizacion { get; set; }
}

public class ConfiguracionImpuestosCreateDto
{
    public decimal PorcentajeTasaServicioAduanal { get; set; }
    public decimal PorcentajeITBISDefecto { get; set; }
    public decimal PorcentajeArancelDefecto { get; set; }
}

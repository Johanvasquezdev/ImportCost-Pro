namespace Persistence.Entities;

public class ConfiguracionImpuestos
{
    public int Id { get; set; }
    public decimal PorcentajeTasaServicioAduanal { get; set; }
    public decimal PorcentajeITBISDefecto { get; set; }
    public decimal PorcentajeArancelDefecto { get; set; }
}

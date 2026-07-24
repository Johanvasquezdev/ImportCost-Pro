using Persistence.Common;

namespace Persistence.Entities;

public class ConfiguracionImpuestos : BaseEntity
{
    public decimal PorcentajeTasaServicioAduanal { get; set; }
    public decimal PorcentajeITBISDefecto { get; set; }
    public decimal PorcentajeArancelDefecto { get; set; }
    public DateTime UltimaActualizacion { get; set; }
}

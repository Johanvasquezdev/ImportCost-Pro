using Persistence.Common;

namespace Persistence.Entities;

// Define la clase ConfiguracionImpuestos y agrupa su comportamiento principal.
public class ConfiguracionImpuestos : BaseEntity
{
    public decimal PorcentajeTasaServicioAduanal { get; set; }
    public decimal PorcentajeITBISDefecto { get; set; }
    public decimal PorcentajeArancelDefecto { get; set; }
}

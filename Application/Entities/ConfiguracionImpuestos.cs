using Application.Common;

namespace Application.Entities;

// Representa los parametros fiscales globales que usa el sistema para calcular impuestos de importacion.
public class ConfiguracionImpuestos : BaseEntity
{
    public decimal PorcentajeTasaServicioAduanal { get; set; }
    public decimal PorcentajeITBISDefecto { get; set; }
    public decimal PorcentajeArancelDefecto { get; set; }
}

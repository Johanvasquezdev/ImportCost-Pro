namespace Persistence.Common;

// Enumera los tipos de gastos que pueden afectar el costo total de una importacion.
public enum TipoGasto
{
    FleteInternacional = 1,
    SeguroInternacional = 2,
    GastosPortuarios = 3,
    TransporteLocal = 4,
    HonorariosAduanales = 5,
    Almacenaje = 6,
    ManejoDeCarga = 7,
    OtrosGastos = 8
}

namespace Persistence.Common;

// Enumera los estados permitidos para controlar el ciclo de vida de una orden de importacion.
public enum EstadoOrden
{
    Abierta = 1,
    Calculada = 2,
    Cerrada = 3,
    Cancelada = 4
}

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

// Enumera los metodos usados para distribuir gastos entre productos de una orden.
public enum MetodoDistribucion
{
    PorValorFOB = 1,
    PorPeso = 2,
    PorVolumen = 3,
    PorCantidad = 4
}

// Enumera las unidades de medida permitidas para productos importados.
public enum UnidadMedida
{
    Unidad = 1,
    Kilogramo = 2,
    Gramo = 3,
    Litro = 4,
    Metro = 5,
    Caja = 6,
    Paquete = 7
}

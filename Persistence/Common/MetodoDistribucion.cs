namespace Persistence.Common;

// Enumera los metodos usados para distribuir gastos entre productos de una orden.
public enum MetodoDistribucion
{
    PorValorFOB = 1,
    PorPeso = 2,
    PorVolumen = 3,
    PorCantidad = 4
}

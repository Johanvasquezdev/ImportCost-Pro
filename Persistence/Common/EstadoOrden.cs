namespace Persistence.Common;

// Enumera los estados permitidos para controlar el ciclo de vida de una orden de importacion.
public enum EstadoOrden
{
    Abierta = 1,
    Calculada = 2,
    Cerrada = 3,
    Cancelada = 4
}

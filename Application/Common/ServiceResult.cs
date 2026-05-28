namespace Application.Common;

// Estandariza respuestas de servicios indicando si la operacion fue exitosa o devolvio un error.
public class ServiceResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    // Construye una respuesta exitosa para devolverla desde un servicio.
    public static ServiceResult Ok() => new() { Success = true };
    // Construye una respuesta fallida con el mensaje que explica el problema.
    public static ServiceResult Fail(string message) => new() { Success = false, ErrorMessage = message };
}

// Estandariza respuestas de servicios indicando si la operacion fue exitosa o devolvio un error.
public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; set; }
    // Construye una respuesta exitosa para devolverla desde un servicio.
    public static ServiceResult<T> Ok(T data) => new() { Success = true, Data = data };
    // Construye una respuesta fallida con el mensaje que explica el problema.
    public new static ServiceResult<T> Fail(string message) => new() { Success = false, ErrorMessage = message };
}

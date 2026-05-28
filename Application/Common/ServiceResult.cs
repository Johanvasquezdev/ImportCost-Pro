namespace Application.Common;

// Define la clase ServiceResult y agrupa su comportamiento principal.
public class ServiceResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    // Ejecuta la operacion Ok y devuelve el resultado correspondiente.
    public static ServiceResult Ok() => new() { Success = true };
    // Ejecuta la operacion Fail y devuelve el resultado correspondiente.
    public static ServiceResult Fail(string message) => new() { Success = false, ErrorMessage = message };
}

// Define la clase ServiceResult y agrupa su comportamiento principal.
public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; set; }
    // Ejecuta la operacion Ok y devuelve el resultado correspondiente.
    public static ServiceResult<T> Ok(T data) => new() { Success = true, Data = data };
    // Ejecuta la operacion Fail y devuelve el resultado correspondiente.
    public new static ServiceResult<T> Fail(string message) => new() { Success = false, ErrorMessage = message };
}

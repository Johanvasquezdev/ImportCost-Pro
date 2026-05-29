using System.Net.Mail;

namespace Application.Services;

// Centraliza validaciones comunes para que los servicios de aplicacion no deleguen datos invalidos a persistencia.
internal static class ServiceValidation
{
    // Valida que el objeto de entrada exista antes de revisar sus reglas especificas.
    public static ServiceResult<T>? ValidateDto<T>(object? dto)
    {
        return dto is null
            ? ServiceResult<T>.Fail("Los datos recibidos son requeridos.")
            : null;
    }

    // Valida que el objeto de entrada exista en operaciones sin resultado generico.
    public static ServiceResult? ValidateDto(object? dto)
    {
        return dto is null
            ? ServiceResult.Fail("Los datos recibidos son requeridos.")
            : null;
    }

    // Valida que un identificador recibido por un caso de uso sea positivo.
    public static ServiceResult<T>? ValidateId<T>(int id, string entityName)
    {
        return id > 0
            ? null
            : ServiceResult<T>.Fail($"El identificador de {entityName} debe ser mayor que 0.");
    }

    // Valida que un identificador recibido por un caso de uso sea positivo.
    public static ServiceResult? ValidateId(int id, string entityName)
    {
        return id > 0
            ? null
            : ServiceResult.Fail($"El identificador de {entityName} debe ser mayor que 0.");
    }

    // Valida que un texto requerido tenga contenido visible.
    public static ServiceResult<T>? ValidateRequiredString<T>(string? value, string fieldName)
    {
        return string.IsNullOrWhiteSpace(value)
            ? ServiceResult<T>.Fail($"{fieldName} es requerido.")
            : null;
    }

    // Valida que un texto no exceda la longitud maxima permitida.
    public static ServiceResult<T>? ValidateMaxLength<T>(string? value, int maxLength, string fieldName)
    {
        return string.IsNullOrEmpty(value) || value.Length <= maxLength
            ? null
            : ServiceResult<T>.Fail($"{fieldName} no puede superar {maxLength} caracteres.");
    }

    // Valida que un texto tenga una longitud visible dentro del rango esperado.
    public static ServiceResult<T>? ValidateLengthBetween<T>(string? value, int minLength, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var length = value.Trim().Length;
        return length >= minLength && length <= maxLength
            ? null
            : ServiceResult<T>.Fail($"{fieldName} debe tener entre {minLength} y {maxLength} caracteres.");
    }

    // Valida que un texto tenga exactamente la longitud esperada.
    public static ServiceResult<T>? ValidateExactLength<T>(string? value, int length, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Trim().Length == length
            ? null
            : ServiceResult<T>.Fail($"{fieldName} debe tener exactamente {length} caracteres.");
    }

    // Valida que un correo opcional tenga un formato aceptable cuando viene informado.
    public static ServiceResult<T>? ValidateEmail<T>(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        try
        {
            var email = value.Trim();
            var address = new MailAddress(email);
            return address.Address.Equals(email, StringComparison.OrdinalIgnoreCase)
                ? null
                : ServiceResult<T>.Fail($"{fieldName} no tiene un formato valido.");
        }
        catch (FormatException)
        {
            return ServiceResult<T>.Fail($"{fieldName} no tiene un formato valido.");
        }
    }

    // Valida que un valor decimal sea mayor que cero.
    public static ServiceResult<T>? ValidatePositive<T>(decimal value, string fieldName)
    {
        return value > 0
            ? null
            : ServiceResult<T>.Fail($"{fieldName} debe ser mayor que 0.");
    }

    // Valida que un valor decimal sea mayor o igual que cero.
    public static ServiceResult<T>? ValidateNonNegative<T>(decimal? value, string fieldName)
    {
        return !value.HasValue || value.Value >= 0
            ? null
            : ServiceResult<T>.Fail($"{fieldName} debe ser mayor o igual que 0.");
    }

    // Valida porcentajes visibles capturados entre 0 y 100.
    public static ServiceResult<T>? ValidatePercentage<T>(decimal value, string fieldName)
    {
        return value is >= 0 and <= 100
            ? null
            : ServiceResult<T>.Fail($"{fieldName} debe estar entre 0 y 100.");
    }

    // Valida margen de ganancia evitando el 100% por division invalida.
    public static ServiceResult<T>? ValidateMargin<T>(decimal value, string fieldName)
    {
        return value is >= 0 and < 100
            ? null
            : ServiceResult<T>.Fail($"{fieldName} debe ser mayor o igual que 0 y menor que 100.");
    }

    // Valida que una fecha requerida no llegue con el valor por defecto.
    public static ServiceResult<T>? ValidateDate<T>(DateTime value, string fieldName)
    {
        return value == default
            ? ServiceResult<T>.Fail($"{fieldName} es requerida.")
            : null;
    }
}

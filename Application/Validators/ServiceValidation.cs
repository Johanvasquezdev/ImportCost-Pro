using System.Net.Mail;

namespace Application.Validators;

internal static class ServiceValidation
{
    public static ServiceResult<T>? ValidateDto<T>(object? dto)
    {
        return dto is null
            ? ServiceResult<T>.Fail("Los datos recibidos son requeridos.")
            : null;
    }

    public static ServiceResult? ValidateDto(object? dto)
    {
        return dto is null
            ? ServiceResult.Fail("Los datos recibidos son requeridos.")
            : null;
    }

    public static ServiceResult<T>? ValidateId<T>(int id, string entityName)
    {
        return id > 0
            ? null
            : ServiceResult<T>.Fail($"El identificador de {entityName} debe ser mayor que 0.");
    }

    public static ServiceResult? ValidateId(int id, string entityName)
    {
        return id > 0
            ? null
            : ServiceResult.Fail($"El identificador de {entityName} debe ser mayor que 0.");
    }

    public static ServiceResult<T>? ValidateRequiredString<T>(string? value, string fieldName)
    {
        return string.IsNullOrWhiteSpace(value)
            ? ServiceResult<T>.Fail($"{fieldName} es requerido.")
            : null;
    }

    public static ServiceResult<T>? ValidateMaxLength<T>(string? value, int maxLength, string fieldName)
    {
        return string.IsNullOrEmpty(value) || value.Length <= maxLength
            ? null
            : ServiceResult<T>.Fail($"{fieldName} no puede superar {maxLength} caracteres.");
    }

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

    public static ServiceResult<T>? ValidatePositive<T>(decimal value, string fieldName)
    {
        return value > 0
            ? null
            : ServiceResult<T>.Fail($"{fieldName} debe ser mayor que 0.");
    }

    public static ServiceResult<T>? ValidateNonNegative<T>(decimal? value, string fieldName)
    {
        return !value.HasValue || value.Value >= 0
            ? null
            : ServiceResult<T>.Fail($"{fieldName} debe ser mayor o igual que 0.");
    }

    public static ServiceResult<T>? ValidatePercentage<T>(decimal value, string fieldName)
    {
        return value is >= 0 and <= 100
            ? null
            : ServiceResult<T>.Fail($"{fieldName} debe estar entre 0 y 100.");
    }

    public static ServiceResult<T>? ValidateMargin<T>(decimal value, string fieldName)
    {
        return value is >= 0 and < 100
            ? null
            : ServiceResult<T>.Fail($"{fieldName} debe ser mayor o igual que 0 y menor que 100.");
    }

    public static ServiceResult<T>? ValidateDate<T>(DateTime value, string fieldName)
    {
        return value == default
            ? ServiceResult<T>.Fail($"{fieldName} es requerida.")
            : null;
    }
}

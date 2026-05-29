using System.ComponentModel.DataAnnotations;

namespace Application.Services;

// Centraliza validaciones comunes para que los servicios de aplicacion no deleguen datos invalidos a persistencia.
internal static class ServiceValidation
{
    // Valida un DTO usando DataAnnotations y devuelve el primer error encontrado.
    public static ServiceResult<T>? ValidateDto<T>(object? dto)
    {
        if (dto is null)
        {
            return ServiceResult<T>.Fail("Los datos recibidos son requeridos.");
        }

        var context = new ValidationContext(dto);
        var results = new List<ValidationResult>();
        if (Validator.TryValidateObject(dto, context, results, validateAllProperties: true))
        {
            return null;
        }

        var message = results.FirstOrDefault()?.ErrorMessage ?? "Los datos recibidos no son validos.";
        return ServiceResult<T>.Fail(message);
    }

    // Valida un DTO sin resultado generico usando DataAnnotations.
    public static ServiceResult? ValidateDto(object? dto)
    {
        if (dto is null)
        {
            return ServiceResult.Fail("Los datos recibidos son requeridos.");
        }

        var context = new ValidationContext(dto);
        var results = new List<ValidationResult>();
        if (Validator.TryValidateObject(dto, context, results, validateAllProperties: true))
        {
            return null;
        }

        var message = results.FirstOrDefault()?.ErrorMessage ?? "Los datos recibidos no son validos.";
        return ServiceResult.Fail(message);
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

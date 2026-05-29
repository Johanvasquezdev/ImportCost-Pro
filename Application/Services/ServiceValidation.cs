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
}

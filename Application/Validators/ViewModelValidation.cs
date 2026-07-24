using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using Application.DTOs.CategoriasArancelarias;
using Application.DTOs.ConfiguracionImpuestos;
using Application.DTOs.DetalleProductos;
using Application.DTOs.GastosImportacion;
using Application.DTOs.Importadores;
using Application.DTOs.Monedas;
using Application.DTOs.OrdenesImportacion;
using Application.DTOs.Paises;
using Application.DTOs.Productos;
using Application.DTOs.Proveedores;
using Application.DTOs.TasasCambio;

namespace Application.Validators;

internal static class ViewModelValidation
{
    public static IEnumerable<ValidationResult> Validate(CategoriaArancelariaCreateDto dto, string prefix) => ValidateCategoria(dto.Nombre, dto.Codigo, dto.PorcentajeArancel, dto.PorcentajeITBIS, dto.PorcentajeImpuestoSelectivo, prefix);

    public static IEnumerable<ValidationResult> Validate(CategoriaArancelariaEditDto dto, string prefix)
    {
        foreach (var result in Id(dto.Id, Field(prefix, nameof(dto.Id)), "categoria arancelaria"))
        {
            yield return result;
        }

        foreach (var result in ValidateCategoria(dto.Nombre, dto.Codigo, dto.PorcentajeArancel, dto.PorcentajeITBIS, dto.PorcentajeImpuestoSelectivo, prefix))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(ConfiguracionImpuestosCreateDto dto, string prefix)
    {
        foreach (var result in Percentage(dto.PorcentajeTasaServicioAduanal, Field(prefix, nameof(dto.PorcentajeTasaServicioAduanal)), "El porcentaje de tasa de servicio aduanal"))
        {
            yield return result;
        }

        foreach (var result in Percentage(dto.PorcentajeITBISDefecto, Field(prefix, nameof(dto.PorcentajeITBISDefecto)), "El porcentaje de ITBIS por defecto"))
        {
            yield return result;
        }

        foreach (var result in Percentage(dto.PorcentajeArancelDefecto, Field(prefix, nameof(dto.PorcentajeArancelDefecto)), "El porcentaje de arancel por defecto"))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(DetalleProductoCreateDto dto, string prefix)
    {
        foreach (var result in Id(dto.ProductoId, Field(prefix, nameof(dto.ProductoId)), "producto"))
        {
            yield return result;
        }

        foreach (var result in ValidateDetalle(dto.Cantidad, dto.PrecioUnitarioFOB, dto.MargenDeseado, prefix))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(DetalleProductoEditDto dto, string prefix)
    {
        foreach (var result in Id(dto.Id, Field(prefix, nameof(dto.Id)), "detalle de producto"))
        {
            yield return result;
        }

        foreach (var result in ValidateDetalle(dto.Cantidad, dto.PrecioUnitarioFOB, dto.MargenDeseado, prefix))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(GastoImportacionCreateDto dto, string prefix)
    {
        foreach (var result in Id(dto.MonedaId, Field(prefix, nameof(dto.MonedaId)), "moneda"))
        {
            yield return result;
        }

        foreach (var result in EnumValue(dto.Tipo, Field(prefix, nameof(dto.Tipo)), "El tipo de gasto seleccionado no es valido."))
        {
            yield return result;
        }

        foreach (var result in ValidateGasto(dto.Monto, dto.Fecha, dto.MetodoDistribucion, prefix))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(GastoImportacionEditDto dto, string prefix)
    {
        foreach (var result in Id(dto.Id, Field(prefix, nameof(dto.Id)), "gasto de importacion"))
        {
            yield return result;
        }

        foreach (var result in ValidateGasto(dto.Monto, dto.Fecha, dto.MetodoDistribucion, prefix))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(ImportadorCreateDto dto, string prefix) => ValidateImportador(dto.Nombre, dto.RNC, dto.Telefono, dto.Email, dto.Direccion, prefix);

    public static IEnumerable<ValidationResult> Validate(ImportadorEditDto dto, string prefix)
    {
        foreach (var result in Id(dto.Id, Field(prefix, nameof(dto.Id)), "importador"))
        {
            yield return result;
        }

        foreach (var result in ValidateImportador(dto.Nombre, dto.RNC, dto.Telefono, dto.Email, dto.Direccion, prefix))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(MonedaCreateDto dto, string prefix) => ValidateMoneda(dto.Nombre, dto.CodigoISO, dto.Simbolo, prefix);

    public static IEnumerable<ValidationResult> Validate(MonedaEditDto dto, string prefix)
    {
        foreach (var result in Id(dto.Id, Field(prefix, nameof(dto.Id)), "moneda"))
        {
            yield return result;
        }

        foreach (var result in ValidateMoneda(dto.Nombre, dto.CodigoISO, dto.Simbolo, prefix))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(OrdenImportacionCreateDto dto, string prefix) => ValidateOrden(dto.NumeroOrden, dto.ImportadorId, dto.ProveedorId, dto.PaisOrigenId, dto.MonedaId, dto.FechaOrden, dto.ModalidadTransporte, dto.Observaciones, prefix);

    public static IEnumerable<ValidationResult> Validate(OrdenImportacionEditDto dto, string prefix)
    {
        foreach (var result in Id(dto.Id, Field(prefix, nameof(dto.Id)), "orden"))
        {
            yield return result;
        }

        foreach (var result in ValidateOrden(dto.NumeroOrden, dto.ImportadorId, dto.ProveedorId, dto.PaisOrigenId, dto.MonedaId, dto.FechaOrden, dto.ModalidadTransporte, dto.Observaciones, prefix))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(PaisCreateDto dto, string prefix) => ValidatePais(dto.Nombre, dto.CodigoISO, prefix);

    public static IEnumerable<ValidationResult> Validate(PaisEditDto dto, string prefix)
    {
        foreach (var result in Id(dto.Id, Field(prefix, nameof(dto.Id)), "pais"))
        {
            yield return result;
        }

        foreach (var result in ValidatePais(dto.Nombre, dto.CodigoISO, prefix))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(ProductoCreateDto dto, string prefix) => ValidateProducto(dto.Nombre, dto.Codigo, dto.Descripcion, dto.CategoriaArancelariaId, dto.Peso, dto.Largo, dto.Ancho, dto.Alto, dto.UnidadMedida, prefix);

    public static IEnumerable<ValidationResult> Validate(ProductoEditDto dto, string prefix)
    {
        foreach (var result in Id(dto.Id, Field(prefix, nameof(dto.Id)), "producto"))
        {
            yield return result;
        }

        foreach (var result in ValidateProducto(dto.Nombre, dto.Codigo, dto.Descripcion, dto.CategoriaArancelariaId, dto.Peso, dto.Largo, dto.Ancho, dto.Alto, dto.UnidadMedida, prefix))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(ProveedorCreateDto dto, string prefix) => ValidateProveedor(dto.Nombre, dto.PaisId, dto.MonedaId, dto.Contacto, dto.Email, dto.Telefono, prefix);

    public static IEnumerable<ValidationResult> Validate(ProveedorEditDto dto, string prefix)
    {
        foreach (var result in Id(dto.Id, Field(prefix, nameof(dto.Id)), "proveedor"))
        {
            yield return result;
        }

        foreach (var result in ValidateProveedor(dto.Nombre, dto.PaisId, dto.MonedaId, dto.Contacto, dto.Email, dto.Telefono, prefix))
        {
            yield return result;
        }
    }

    public static IEnumerable<ValidationResult> Validate(TasaCambioCreateDto dto, string prefix) => ValidateTasa(dto.MonedaOrigenId, dto.MonedaDestinoId, dto.Tasa, dto.FechaVigencia, prefix);

    public static IEnumerable<ValidationResult> Validate(TasaCambioEditDto dto, string prefix)
    {
        foreach (var result in Id(dto.Id, Field(prefix, nameof(dto.Id)), "tasa de cambio"))
        {
            yield return result;
        }

        foreach (var result in ValidateTasa(dto.MonedaOrigenId, dto.MonedaDestinoId, dto.Tasa, dto.FechaVigencia, prefix))
        {
            yield return result;
        }
    }

    private static IEnumerable<ValidationResult> ValidateCategoria(string nombre, string codigo, decimal arancel, decimal itbis, decimal selectivo, string prefix)
    {
        foreach (var result in Required(nombre, Field(prefix, nameof(CategoriaArancelariaCreateDto.Nombre)), "El nombre es requerido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(nombre, 150, Field(prefix, nameof(CategoriaArancelariaCreateDto.Nombre)), "El nombre no puede superar 150 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Required(codigo, Field(prefix, nameof(CategoriaArancelariaCreateDto.Codigo)), "El codigo es requerido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(codigo, 30, Field(prefix, nameof(CategoriaArancelariaCreateDto.Codigo)), "El codigo no puede superar 30 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Percentage(arancel, Field(prefix, nameof(CategoriaArancelariaCreateDto.PorcentajeArancel)), "El porcentaje de arancel"))
        {
            yield return result;
        }

        foreach (var result in Percentage(itbis, Field(prefix, nameof(CategoriaArancelariaCreateDto.PorcentajeITBIS)), "El porcentaje de ITBIS"))
        {
            yield return result;
        }

        foreach (var result in Percentage(selectivo, Field(prefix, nameof(CategoriaArancelariaCreateDto.PorcentajeImpuestoSelectivo)), "El porcentaje de impuesto selectivo"))
        {
            yield return result;
        }
    }

    private static IEnumerable<ValidationResult> ValidateDetalle(decimal cantidad, decimal precioUnitarioFob, decimal margenDeseado, string prefix)
    {
        foreach (var result in Positive(cantidad, Field(prefix, nameof(DetalleProductoCreateDto.Cantidad)), "La cantidad"))
        {
            yield return result;
        }

        foreach (var result in Positive(precioUnitarioFob, Field(prefix, nameof(DetalleProductoCreateDto.PrecioUnitarioFOB)), "El precio unitario FOB"))
        {
            yield return result;
        }

        foreach (var result in Margin(margenDeseado, Field(prefix, nameof(DetalleProductoCreateDto.MargenDeseado)), "El margen deseado"))
        {
            yield return result;
        }
    }

    private static IEnumerable<ValidationResult> ValidateGasto(decimal monto, DateTime fecha, Enum metodoDistribucion, string prefix)
    {
        foreach (var result in EnumValue(metodoDistribucion, Field(prefix, nameof(GastoImportacionCreateDto.MetodoDistribucion)), "El metodo de distribucion seleccionado no es valido."))
        {
            yield return result;
        }

        foreach (var result in Positive(monto, Field(prefix, nameof(GastoImportacionCreateDto.Monto)), "El monto"))
        {
            yield return result;
        }

        foreach (var result in Date(fecha, Field(prefix, nameof(GastoImportacionCreateDto.Fecha)), "La fecha es requerida."))
        {
            yield return result;
        }
    }

    private static IEnumerable<ValidationResult> ValidateImportador(string nombre, string rnc, string? telefono, string? email, string? direccion, string prefix)
    {
        foreach (var result in Required(nombre, Field(prefix, nameof(ImportadorCreateDto.Nombre)), "El nombre del importador es requerido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(nombre, 150, Field(prefix, nameof(ImportadorCreateDto.Nombre)), "El nombre del importador no puede superar 150 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Required(rnc, Field(prefix, nameof(ImportadorCreateDto.RNC)), "El RNC es requerido."))
        {
            yield return result;
        }

        foreach (var result in LengthBetween(rnc, 9, 11, Field(prefix, nameof(ImportadorCreateDto.RNC)), "El RNC debe tener entre 9 y 11 caracteres."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(telefono, 20, Field(prefix, nameof(ImportadorCreateDto.Telefono)), "El telefono no puede superar 20 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Email(email, Field(prefix, nameof(ImportadorCreateDto.Email)), "El email no tiene un formato valido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(email, 150, Field(prefix, nameof(ImportadorCreateDto.Email)), "El email no puede superar 150 caracteres."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(direccion, 250, Field(prefix, nameof(ImportadorCreateDto.Direccion)), "La direccion no puede superar 250 caracteres."))
        {
            yield return result;
        }
    }

    private static IEnumerable<ValidationResult> ValidateMoneda(string nombre, string codigoIso, string simbolo, string prefix)
    {
        foreach (var result in Required(nombre, Field(prefix, nameof(MonedaCreateDto.Nombre)), "El nombre de la moneda es requerido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(nombre, 100, Field(prefix, nameof(MonedaCreateDto.Nombre)), "El nombre de la moneda no puede superar 100 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Required(codigoIso, Field(prefix, nameof(MonedaCreateDto.CodigoISO)), "El codigo ISO es requerido."))
        {
            yield return result;
        }

        foreach (var result in ExactLength(codigoIso, 3, Field(prefix, nameof(MonedaCreateDto.CodigoISO)), "El codigo ISO debe tener exactamente 3 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Required(simbolo, Field(prefix, nameof(MonedaCreateDto.Simbolo)), "El simbolo es requerido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(simbolo, 5, Field(prefix, nameof(MonedaCreateDto.Simbolo)), "El simbolo no puede superar 5 caracteres."))
        {
            yield return result;
        }
    }

    private static IEnumerable<ValidationResult> ValidateOrden(string numeroOrden, int importadorId, int proveedorId, int paisOrigenId, int monedaId, DateTime fechaOrden, string modalidadTransporte, string? observaciones, string prefix)
    {
        foreach (var result in Required(numeroOrden, Field(prefix, nameof(OrdenImportacionCreateDto.NumeroOrden)), "El numero de orden es requerido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(numeroOrden, 50, Field(prefix, nameof(OrdenImportacionCreateDto.NumeroOrden)), "El numero de orden no puede superar 50 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Id(importadorId, Field(prefix, nameof(OrdenImportacionCreateDto.ImportadorId)), "importador"))
        {
            yield return result;
        }

        foreach (var result in Id(proveedorId, Field(prefix, nameof(OrdenImportacionCreateDto.ProveedorId)), "proveedor"))
        {
            yield return result;
        }

        foreach (var result in Id(paisOrigenId, Field(prefix, nameof(OrdenImportacionCreateDto.PaisOrigenId)), "pais de origen"))
        {
            yield return result;
        }

        foreach (var result in Id(monedaId, Field(prefix, nameof(OrdenImportacionCreateDto.MonedaId)), "moneda"))
        {
            yield return result;
        }

        foreach (var result in Date(fechaOrden, Field(prefix, nameof(OrdenImportacionCreateDto.FechaOrden)), "La fecha de la orden es requerida."))
        {
            yield return result;
        }

        foreach (var result in Required(modalidadTransporte, Field(prefix, nameof(OrdenImportacionCreateDto.ModalidadTransporte)), "La modalidad de transporte es obligatoria."))
        {
            yield return result;
        }

        if (!string.IsNullOrWhiteSpace(modalidadTransporte) && !new[] { "Maritimo", "Aereo", "Terrestre", "Multimodal" }.Contains(modalidadTransporte))
        {
            yield return new ValidationResult("Modalidad invalida.", [Field(prefix, nameof(OrdenImportacionCreateDto.ModalidadTransporte))]);
        }

        foreach (var result in MaxLength(observaciones, 500, Field(prefix, nameof(OrdenImportacionCreateDto.Observaciones)), "Las observaciones no pueden superar 500 caracteres."))
        {
            yield return result;
        }
    }

    private static IEnumerable<ValidationResult> ValidatePais(string nombre, string codigoIso, string prefix)
    {
        foreach (var result in Required(nombre, Field(prefix, nameof(PaisCreateDto.Nombre)), "El nombre del pais es requerido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(nombre, 100, Field(prefix, nameof(PaisCreateDto.Nombre)), "El nombre del pais no puede superar 100 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Required(codigoIso, Field(prefix, nameof(PaisCreateDto.CodigoISO)), "El codigo ISO es requerido."))
        {
            yield return result;
        }

        foreach (var result in LengthBetween(codigoIso, 2, 3, Field(prefix, nameof(PaisCreateDto.CodigoISO)), "El codigo ISO debe tener entre 2 y 3 caracteres."))
        {
            yield return result;
        }
    }

    private static IEnumerable<ValidationResult> ValidateProducto(string nombre, string codigo, string? descripcion, int categoriaArancelariaId, decimal peso, decimal? largo, decimal? ancho, decimal? alto, Enum unidadMedida, string prefix)
    {
        foreach (var result in EnumValue(unidadMedida, Field(prefix, nameof(ProductoCreateDto.UnidadMedida)), "La unidad de medida seleccionada no es valida."))
        {
            yield return result;
        }

        foreach (var result in Required(nombre, Field(prefix, nameof(ProductoCreateDto.Nombre)), "El nombre del producto es requerido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(nombre, 200, Field(prefix, nameof(ProductoCreateDto.Nombre)), "El nombre del producto no puede superar 200 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Required(codigo, Field(prefix, nameof(ProductoCreateDto.Codigo)), "El codigo o referencia es requerido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(codigo, 50, Field(prefix, nameof(ProductoCreateDto.Codigo)), "El codigo o referencia no puede superar 50 caracteres."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(descripcion, 500, Field(prefix, nameof(ProductoCreateDto.Descripcion)), "La descripcion no puede superar 500 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Id(categoriaArancelariaId, Field(prefix, nameof(ProductoCreateDto.CategoriaArancelariaId)), "categoria arancelaria"))
        {
            yield return result;
        }

        foreach (var result in NonNegative(peso, Field(prefix, nameof(ProductoCreateDto.Peso)), "El peso"))
        {
            yield return result;
        }

        foreach (var result in NonNegative(largo, Field(prefix, nameof(ProductoCreateDto.Largo)), "El largo"))
        {
            yield return result;
        }

        foreach (var result in NonNegative(ancho, Field(prefix, nameof(ProductoCreateDto.Ancho)), "El ancho"))
        {
            yield return result;
        }

        foreach (var result in NonNegative(alto, Field(prefix, nameof(ProductoCreateDto.Alto)), "El alto"))
        {
            yield return result;
        }
    }

    private static IEnumerable<ValidationResult> ValidateProveedor(string nombre, int paisId, int monedaId, string? contacto, string? email, string? telefono, string prefix)
    {
        foreach (var result in Required(nombre, Field(prefix, nameof(ProveedorCreateDto.Nombre)), "El nombre del proveedor es requerido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(nombre, 150, Field(prefix, nameof(ProveedorCreateDto.Nombre)), "El nombre del proveedor no puede superar 150 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Id(paisId, Field(prefix, nameof(ProveedorCreateDto.PaisId)), "pais"))
        {
            yield return result;
        }

        foreach (var result in Id(monedaId, Field(prefix, nameof(ProveedorCreateDto.MonedaId)), "moneda"))
        {
            yield return result;
        }

        foreach (var result in MaxLength(contacto, 100, Field(prefix, nameof(ProveedorCreateDto.Contacto)), "El contacto no puede superar 100 caracteres."))
        {
            yield return result;
        }

        foreach (var result in Email(email, Field(prefix, nameof(ProveedorCreateDto.Email)), "El email no tiene un formato valido."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(email, 150, Field(prefix, nameof(ProveedorCreateDto.Email)), "El email no puede superar 150 caracteres."))
        {
            yield return result;
        }

        foreach (var result in MaxLength(telefono, 20, Field(prefix, nameof(ProveedorCreateDto.Telefono)), "El telefono no puede superar 20 caracteres."))
        {
            yield return result;
        }
    }

    private static IEnumerable<ValidationResult> ValidateTasa(int monedaOrigenId, int monedaDestinoId, decimal tasa, DateTime fechaVigencia, string prefix)
    {
        foreach (var result in Id(monedaOrigenId, Field(prefix, nameof(TasaCambioCreateDto.MonedaOrigenId)), "moneda de origen"))
        {
            yield return result;
        }

        foreach (var result in Id(monedaDestinoId, Field(prefix, nameof(TasaCambioCreateDto.MonedaDestinoId)), "moneda de destino"))
        {
            yield return result;
        }

        if (monedaOrigenId > 0 && monedaDestinoId > 0 && monedaOrigenId == monedaDestinoId)
        {
            yield return new ValidationResult("La moneda de origen y destino no pueden ser la misma.", [Field(prefix, nameof(TasaCambioCreateDto.MonedaDestinoId))]);
        }

        foreach (var result in Positive(tasa, Field(prefix, nameof(TasaCambioCreateDto.Tasa)), "La tasa"))
        {
            yield return result;
        }

        foreach (var result in Date(fechaVigencia, Field(prefix, nameof(TasaCambioCreateDto.FechaVigencia)), "La fecha de vigencia es requerida."))
        {
            yield return result;
        }
    }

    private static IEnumerable<ValidationResult> Date(DateTime value, string member, string message)
    {
        if (value == default)
        {
            yield return new ValidationResult(message, [member]);
        }
    }

    private static IEnumerable<ValidationResult> Email(string? value, string member, string message)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            var isValid = false;
            try
            {
                var email = value.Trim();
                var address = new MailAddress(email);
                isValid = address.Address.Equals(email, StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                isValid = false;
            }

            if (!isValid)
            {
                yield return new ValidationResult(message, [member]);
            }
        }
    }

    private static IEnumerable<ValidationResult> EnumValue(Enum value, string member, string message)
    {
        if (!Enum.IsDefined(value.GetType(), value))
        {
            yield return new ValidationResult(message, [member]);
        }
    }

    private static IEnumerable<ValidationResult> ExactLength(string? value, int length, string member, string message)
    {
        if (!string.IsNullOrWhiteSpace(value) && value.Trim().Length != length)
        {
            yield return new ValidationResult(message, [member]);
        }
    }

    private static string Field(string prefix, string propertyName) => $"{prefix}.{propertyName}";

    private static IEnumerable<ValidationResult> Id(int value, string member, string entityName)
    {
        if (value <= 0)
        {
            yield return new ValidationResult($"El identificador de {entityName} debe ser mayor que 0.", [member]);
        }
    }

    private static IEnumerable<ValidationResult> LengthBetween(string? value, int minLength, int maxLength, string member, string message)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            var length = value.Trim().Length;
            if (length < minLength || length > maxLength)
            {
                yield return new ValidationResult(message, [member]);
            }
        }
    }

    private static IEnumerable<ValidationResult> Margin(decimal value, string member, string fieldName)
    {
        if (value is < 0 or >= 100)
        {
            yield return new ValidationResult($"{fieldName} debe ser mayor o igual que 0 y menor que 100.", [member]);
        }
    }

    private static IEnumerable<ValidationResult> MaxLength(string? value, int maxLength, string member, string message)
    {
        if (!string.IsNullOrEmpty(value) && value.Length > maxLength)
        {
            yield return new ValidationResult(message, [member]);
        }
    }

    private static IEnumerable<ValidationResult> NonNegative(decimal? value, string member, string fieldName)
    {
        if (value.HasValue && value.Value < 0)
        {
            yield return new ValidationResult($"{fieldName} debe ser mayor o igual que 0.", [member]);
        }
    }

    private static IEnumerable<ValidationResult> Percentage(decimal value, string member, string fieldName)
    {
        if (value is < 0 or > 100)
        {
            yield return new ValidationResult($"{fieldName} debe estar entre 0 y 100.", [member]);
        }
    }

    private static IEnumerable<ValidationResult> Positive(decimal value, string member, string fieldName)
    {
        if (value <= 0)
        {
            yield return new ValidationResult($"{fieldName} debe ser mayor que 0.", [member]);
        }
    }

    private static IEnumerable<ValidationResult> Required(string? value, string member, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            yield return new ValidationResult(message, [member]);
        }
    }
}

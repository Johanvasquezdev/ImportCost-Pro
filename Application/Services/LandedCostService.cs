using Application.Common;
using Application.Contracts;
using Application.DTOs.LandedCost;
using Application.Interfaces;

namespace Application.Services;

// Centraliza las reglas de negocio y los calculos matematicos del landed cost.
public class LandedCostService : ILandedCostService
{
    private readonly ILandedCostRepository _repository;
    private readonly ITasaCambioRepository _tasaCambioRepository;

    public LandedCostService(ILandedCostRepository repository, ITasaCambioRepository tasaCambioRepository)
    {
        _repository = repository;
        _tasaCambioRepository = tasaCambioRepository;
    }

    // Calcula el landed cost de una orden usando datos persistidos y reglas financieras del sistema.
    public async Task<ServiceResult<LandedCostResumenDto>> CalcularAsync(int ordenId)
    {
        if (ordenId <= 0)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("El identificador de la orden debe ser mayor que 0.");
        }

        var datos = await _repository.ObtenerDatosParaCalculoAsync(ordenId);
        if (datos is null)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("Orden no encontrada.");
        }

        return await CalcularDesdeDatosAsync(datos);
    }

    // Guarda el resultado oficial y deja la orden en estado Calculada para preservar trazabilidad historica.
    public async Task<ServiceResult> GuardarCalculoOficialAsync(int ordenId)
    {
        if (ordenId <= 0)
        {
            return ServiceResult.Fail("El identificador de la orden debe ser mayor que 0.");
        }

        var existeCalculo = await _repository.ExisteCalculoOficialAsync(ordenId);
        if (existeCalculo)
        {
            return ServiceResult.Fail("Esta orden ya tiene un calculo oficial guardado. No se puede recalcular.");
        }

        var calculo = await CalcularAsync(ordenId);
        if (!calculo.Success || calculo.Data is null)
        {
            return ServiceResult.Fail(calculo.ErrorMessage ?? "No fue posible calcular el landed cost.");
        }

        calculo.Data.EsOficial = true;
        return await _repository.GuardarCalculoOficialAsync(calculo.Data);
    }

    // Consulta el calculo oficial guardado sin recalcular datos historicos.
    public async Task<ServiceResult<LandedCostResumenDto>> ObtenerCalculoOficialAsync(int ordenId)
    {
        if (ordenId <= 0)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("El identificador de la orden debe ser mayor que 0.");
        }

        return await _repository.ObtenerCalculoOficialAsync(ordenId);
    }

    // Ejecuta las validaciones principales antes de procesar tasas, gastos e impuestos.
    private async Task<ServiceResult<LandedCostResumenDto>> CalcularDesdeDatosAsync(LandedCostCalculoDataDto datos)
    {
        if (datos.Estado == EstadoOrden.Cerrada)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular una orden cerrada.");
        }

        if (datos.Estado == EstadoOrden.Cancelada)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular una orden cancelada.");
        }

        if (!datos.DetallesProducto.Any())
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque no tiene productos registrados.");
        }

        var flete = datos.GastosImportacion.FirstOrDefault(g => g.Tipo == TipoGasto.FleteInternacional);
        if (flete is null)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque no tiene registrado el gasto de flete internacional.");
        }

        var seguro = datos.GastosImportacion.FirstOrDefault(g => g.Tipo == TipoGasto.SeguroInternacional);
        if (seguro is null)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque no tiene registrado el gasto de seguro internacional.");
        }

        if (datos.ConfiguracionImpuestos is null)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque no existe una configuracion de impuestos activa.");
        }

        if (!datos.MonedaLocalId.HasValue)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque no existe una moneda local configurada.");
        }

        var monedaLocalId = datos.MonedaLocalId.Value;
        var tasaOrdenResultado = await ObtenerTasaAplicableAsync(datos.MonedaId, monedaLocalId, datos.FechaOrden, "orden");
        if (!tasaOrdenResultado.Success)
        {
            return ServiceResult<LandedCostResumenDto>.Fail(tasaOrdenResultado.ErrorMessage ?? "No existe una tasa de cambio activa valida para convertir la moneda de la orden a moneda local.");
        }

        var tasaOrden = tasaOrdenResultado.Data;
        var validacionDetalles = ValidarDetalles(datos.DetallesProducto);
        if (!validacionDetalles.Success)
        {
            return ServiceResult<LandedCostResumenDto>.Fail(validacionDetalles.ErrorMessage ?? "Los productos de la orden no son validos.");
        }

        var gastoLocalDict = new Dictionary<int, decimal>();
        foreach (var gasto in datos.GastosImportacion)
        {
            if (gasto.Fecha == default)
            {
                return ServiceResult<LandedCostResumenDto>.Fail($"No se puede calcular la orden porque el gasto '{gasto.Tipo}' no tiene fecha valida registrada.");
            }

            var tasaGastoResultado = await ObtenerTasaAplicableAsync(gasto.MonedaId, monedaLocalId, gasto.Fecha, $"gasto '{gasto.Tipo}'");
            if (!tasaGastoResultado.Success)
            {
                return ServiceResult<LandedCostResumenDto>.Fail(tasaGastoResultado.ErrorMessage ?? $"No existe tasa de cambio valida para el gasto '{gasto.Tipo}' con fecha {gasto.Fecha:dd/MM/yyyy}.");
            }

            gastoLocalDict[gasto.Id] = gasto.Monto * tasaGastoResultado.Data;
        }

        var validacionDistribucion = ValidarDistribucion(datos);
        if (!validacionDistribucion.Success)
        {
            return ServiceResult<LandedCostResumenDto>.Fail(validacionDistribucion.ErrorMessage ?? "La distribucion de gastos no es valida.");
        }

        return ServiceResult<LandedCostResumenDto>.Ok(CalcularTotales(datos, tasaOrden, gastoLocalDict, flete, seguro, monedaLocalId));
    }

    // Obtiene la tasa correcta hacia la moneda local o usa 1 cuando la moneda ya es local.
    private async Task<ServiceResult<decimal>> ObtenerTasaAplicableAsync(int monedaOrigenId, int monedaLocalId, DateTime fecha, string contexto)
    {
        if (monedaOrigenId == monedaLocalId)
        {
            return ServiceResult<decimal>.Ok(1m);
        }

        var tasaResultado = await _tasaCambioRepository.ObtenerTasaVigenteAsync(monedaOrigenId, monedaLocalId, fecha);
        if (!tasaResultado.Success || tasaResultado.Data is null)
        {
            return ServiceResult<decimal>.Fail($"No existe una tasa de cambio activa valida para convertir la moneda de {contexto} a moneda local.");
        }

        return ServiceResult<decimal>.Ok(tasaResultado.Data.Tasa);
    }

    // Valida cantidades, precios, margenes y categorias fiscales antes de calcular.
    private static ServiceResult ValidarDetalles(IEnumerable<LandedCostDetalleCalculoDto> detalles)
    {
        foreach (var detalle in detalles)
        {
            if (detalle.Cantidad <= 0)
            {
                return ServiceResult.Fail("No se puede calcular la orden porque todos los productos deben tener cantidad mayor que 0.");
            }

            if (detalle.PrecioUnitarioFOB <= 0)
            {
                return ServiceResult.Fail("No se puede calcular la orden porque todos los productos deben tener precio FOB unitario mayor que 0.");
            }

            if (detalle.MargenDeseado < 0 || detalle.MargenDeseado >= 100)
            {
                return ServiceResult.Fail("No se puede calcular la orden porque el margen deseado debe ser mayor o igual que 0 y menor que 100.");
            }

            if (detalle.CategoriaArancelaria is null)
            {
                var nombre = string.IsNullOrWhiteSpace(detalle.ProductoNombre) ? "(sin nombre)" : detalle.ProductoNombre;
                return ServiceResult.Fail($"El producto '{nombre}' no tiene categoria arancelaria valida.");
            }
        }

        return ServiceResult.Ok();
    }

    // Valida que los metodos de distribucion tengan bases mayores que cero.
    private static ServiceResult ValidarDistribucion(LandedCostCalculoDataDto datos)
    {
        var hayDistribucionPorPeso = datos.GastosImportacion.Any(g => g.MetodoDistribucion == MetodoDistribucion.PorPeso);
        if (hayDistribucionPorPeso && datos.DetallesProducto.Any(d => d.Peso <= 0))
        {
            return ServiceResult.Fail("Existen gastos distribuidos por peso pero hay productos sin peso configurado.");
        }

        var hayDistribucionPorVolumen = datos.GastosImportacion.Any(g => g.MetodoDistribucion == MetodoDistribucion.PorVolumen);
        if (hayDistribucionPorVolumen && datos.DetallesProducto.Any(d =>
                !d.Largo.HasValue || !d.Ancho.HasValue || !d.Alto.HasValue ||
                d.Largo <= 0 || d.Ancho <= 0 || d.Alto <= 0))
        {
            return ServiceResult.Fail("Existen gastos distribuidos por volumen pero hay productos sin dimensiones configuradas.");
        }

        var fobTotal = datos.DetallesProducto.Sum(d => d.Cantidad * d.PrecioUnitarioFOB);
        if (fobTotal <= 0)
        {
            return ServiceResult.Fail("No se puede dividir gastos por valor FOB porque el FOB total de la orden es 0.");
        }

        var pesoTotalOrden = datos.DetallesProducto.Sum(d => d.Cantidad * d.Peso);
        if (hayDistribucionPorPeso && pesoTotalOrden <= 0)
        {
            return ServiceResult.Fail("No se puede dividir gastos por peso porque el peso total de la orden es 0.");
        }

        var volumenTotalOrden = datos.DetallesProducto.Sum(d => d.Cantidad * (d.Largo ?? 0m) * (d.Ancho ?? 0m) * (d.Alto ?? 0m));
        if (hayDistribucionPorVolumen && volumenTotalOrden <= 0)
        {
            return ServiceResult.Fail("No se puede dividir gastos por volumen porque el volumen total de la orden es 0.");
        }

        var hayDistribucionPorCantidad = datos.GastosImportacion.Any(g => g.MetodoDistribucion == MetodoDistribucion.PorCantidad);
        var cantidadTotalOrden = datos.DetallesProducto.Sum(d => d.Cantidad);
        if (hayDistribucionPorCantidad && cantidadTotalOrden <= 0)
        {
            return ServiceResult.Fail("No se puede dividir gastos por cantidad porque la cantidad total de la orden es 0.");
        }

        return ServiceResult.Ok();
    }

    // Calcula prorrateos, impuestos y precios sugeridos manteniendo precision decimal interna.
    private static LandedCostResumenDto CalcularTotales(
        LandedCostCalculoDataDto datos,
        decimal tasaOrden,
        IReadOnlyDictionary<int, decimal> gastoLocalDict,
        LandedCostGastoCalculoDto flete,
        LandedCostGastoCalculoDto seguro,
        int monedaLocalId)
    {
        var config = datos.ConfiguracionImpuestos!;
        var fobLocalDict = datos.DetallesProducto.ToDictionary(
            d => d.DetalleId,
            d => d.Cantidad * d.PrecioUnitarioFOB * tasaOrden);

        var fobTotalLocal = fobLocalDict.Values.Sum();
        var pesoTotalOrden = datos.DetallesProducto.Sum(d => d.Cantidad * d.Peso);
        var volumenTotalOrden = datos.DetallesProducto.Sum(d => d.Cantidad * (d.Largo ?? 0m) * (d.Ancho ?? 0m) * (d.Alto ?? 0m));
        var cantidadTotalOrden = datos.DetallesProducto.Sum(d => d.Cantidad);

        var fleteLocal = gastoLocalDict.TryGetValue(flete.Id, out var fleteMonto) ? fleteMonto : 0m;
        var seguroLocal = gastoLocalDict.TryGetValue(seguro.Id, out var seguroMonto) ? seguroMonto : 0m;
        var gastosLocalesList = datos.GastosImportacion
            .Where(g => g.Id != flete.Id && g.Id != seguro.Id)
            .Select(g => (Gasto: g, MontoLocal: gastoLocalDict.TryGetValue(g.Id, out var monto) ? monto : 0m))
            .ToList();

        var productos = new List<LandedCostDetalleProductoDto>();
        foreach (var detalle in datos.DetallesProducto)
        {
            var fobProductoLocal = fobLocalDict[detalle.DetalleId];
            var factorFOB = fobProductoLocal / fobTotalLocal;
            var fleteAsignado = fleteLocal * factorFOB;
            var seguroAsignado = seguroLocal * factorFOB;
            var cif = fobProductoLocal + fleteAsignado + seguroAsignado;

            var categoria = detalle.CategoriaArancelaria!;
            var arancel = cif * (categoria.PorcentajeArancel / 100m);
            var impuestoSelectivo = categoria.AplicaImpuestoSelectivo
                ? cif * (categoria.PorcentajeImpuestoSelectivo / 100m)
                : 0m;

            var tasaServicioAduanal = cif * (config.PorcentajeTasaServicioAduanal / 100m);
            var baseITBIS = cif + arancel + impuestoSelectivo + tasaServicioAduanal;
            var itbis = categoria.AplicaITBIS
                ? baseITBIS * (config.PorcentajeITBISDefecto / 100m)
                : 0m;

            decimal gastosLocalesProducto = 0m;
            foreach (var (gasto, montoLocal) in gastosLocalesList)
            {
                var factor = gasto.MetodoDistribucion switch
                {
                    MetodoDistribucion.PorValorFOB => fobProductoLocal / fobTotalLocal,
                    MetodoDistribucion.PorPeso => (detalle.Cantidad * detalle.Peso) / pesoTotalOrden,
                    MetodoDistribucion.PorVolumen => (detalle.Cantidad * detalle.Largo!.Value * detalle.Ancho!.Value * detalle.Alto!.Value) / volumenTotalOrden,
                    MetodoDistribucion.PorCantidad => detalle.Cantidad / cantidadTotalOrden,
                    _ => 0m
                };

                gastosLocalesProducto += montoLocal * factor;
            }

            var costoTotal = fobProductoLocal + fleteAsignado + seguroAsignado + arancel + impuestoSelectivo + tasaServicioAduanal + itbis + gastosLocalesProducto;
            var costoUnitario = costoTotal / detalle.Cantidad;
            var precioSugerido = detalle.MargenDeseado > 0
                ? costoUnitario / (1m - (detalle.MargenDeseado / 100m))
                : costoUnitario;

            productos.Add(new LandedCostDetalleProductoDto
            {
                ProductoId = detalle.ProductoId,
                ProductoNombre = detalle.ProductoNombre,
                Cantidad = detalle.Cantidad,
                PrecioUnitarioFOB = detalle.PrecioUnitarioFOB,
                FOBLocal = fobProductoLocal,
                FleteAsignado = fleteAsignado,
                SeguroAsignado = seguroAsignado,
                CIF = cif,
                Arancel = arancel,
                ImpuestoSelectivo = impuestoSelectivo,
                TasaServicioAduanal = tasaServicioAduanal,
                ITBIS = itbis,
                GastosLocalesAsignados = gastosLocalesProducto,
                CostoTotal = costoTotal,
                CostoUnitario = costoUnitario,
                PrecioSugerido = precioSugerido,
                MargenDeseado = detalle.MargenDeseado,
                PorcentajeArancelAplicado = categoria.PorcentajeArancel,
                PorcentajeITBISAplicado = categoria.AplicaITBIS ? config.PorcentajeITBISDefecto : 0m,
                PorcentajeImpuestoSelectivoAplicado = categoria.AplicaImpuestoSelectivo ? categoria.PorcentajeImpuestoSelectivo : 0m,
                PorcentajeTasaServicioAduanalAplicado = config.PorcentajeTasaServicioAduanal
            });
        }

        return new LandedCostResumenDto
        {
            OrdenId = datos.OrdenId,
            NumeroOrden = datos.NumeroOrden,
            MonedaLocalId = monedaLocalId,
            MonedaLocal = datos.MonedaLocalNombre,
            EsOficial = false,
            FOBTotalLocal = productos.Sum(p => p.FOBLocal),
            FleteTotalLocal = productos.Sum(p => p.FleteAsignado),
            SeguroTotalLocal = productos.Sum(p => p.SeguroAsignado),
            ArancelTotal = productos.Sum(p => p.Arancel),
            ImpuestoSelectivoTotal = productos.Sum(p => p.ImpuestoSelectivo),
            TasaServicioAduanalTotal = productos.Sum(p => p.TasaServicioAduanal),
            ITBISTotal = productos.Sum(p => p.ITBIS),
            GastosLocalesTotal = productos.Sum(p => p.GastosLocalesAsignados),
            CostoTotalImportacion = productos.Sum(p => p.CostoTotal),
            TasaCambioOrdenUsada = tasaOrden,
            PorcentajeTasaServicioAduanalAplicado = config.PorcentajeTasaServicioAduanal,
            PorcentajeITBISAplicado = config.PorcentajeITBISDefecto,
            PorcentajeArancelDefectoAplicado = config.PorcentajeArancelDefecto,
            Productos = productos
        };
    }
}

using Application.Common;
using Application.contracts;
using Application.DTOs.LandedCost;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;

namespace Application.Services;

// Implementa las reglas de aplicacion para gestionar LandedCost y coordinar su persistencia.
public class LandedCostService : ILandedCostService
{
    private readonly AppDbContext _context;
    private readonly ITasaCambioService _tasaCambioService;

    public LandedCostService(AppDbContext context, ITasaCambioService tasaCambioService)
    {
        _context = context;
        _tasaCambioService = tasaCambioService;
    }

    // Calcula el landed cost de una orden distribuyendo gastos, aranceles e impuestos por producto.
    public async Task<ServiceResult<LandedCostResumenDto>> CalcularAsync(int ordenId)
    {
        var orden = await _context.OrdenesImportacion
            .Include(o => o.Moneda)
            .Include(o => o.DetallesProducto)
                .ThenInclude(d => d.Producto)
                    .ThenInclude(p => p!.CategoriaArancelaria)
            .Include(o => o.GastosImportacion)
                .ThenInclude(g => g.Moneda)
            .FirstOrDefaultAsync(o => o.Id == ordenId);

        if (orden is null)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("Orden no encontrada.");
        }

        if (orden.Estado == EstadoOrden.Cerrada)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular una orden cerrada.");
        }

        if (orden.Estado == EstadoOrden.Cancelada)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular una orden cancelada.");
        }

        if (!orden.DetallesProducto.Any())
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque no tiene productos registrados.");
        }

        var flete = orden.GastosImportacion.FirstOrDefault(g => g.Tipo == TipoGasto.FleteInternacional);
        if (flete is null)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque no tiene registrado el gasto de flete internacional.");
        }

        var seguro = orden.GastosImportacion.FirstOrDefault(g => g.Tipo == TipoGasto.SeguroInternacional);
        if (seguro is null)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque no tiene registrado el gasto de seguro internacional.");
        }

        var config = await _context.ConfiguracionesImpuestos.FirstOrDefaultAsync();
        if (config is null)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque no existe una configuracion de impuestos activa.");
        }

        var monedaLocal = await _context.Monedas.FirstOrDefaultAsync(m => m.EsMonedaLocal && m.Activa);
        if (monedaLocal is null)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque no existe una moneda local configurada.");
        }

        decimal tasaOrden;
        if (orden.MonedaId == monedaLocal.Id)
        {
            tasaOrden = 1m;
        }
        else
        {
            var tasaOrdenResultado = await _tasaCambioService.ObtenerTasaVigenteAsync(orden.MonedaId, monedaLocal.Id, orden.FechaOrden);
            if (!tasaOrdenResultado.Success || tasaOrdenResultado.Data is null)
            {
                return ServiceResult<LandedCostResumenDto>.Fail("No existe una tasa de cambio activa válida para convertir la moneda de la orden a moneda local.");
            }

            tasaOrden = tasaOrdenResultado.Data.Tasa;
        }

        foreach (var detalle in orden.DetallesProducto)
        {
            if (detalle.Producto?.CategoriaArancelaria is null)
            {
                var nombre = detalle.Producto?.Nombre ?? "(sin nombre)";
                return ServiceResult<LandedCostResumenDto>.Fail($"El producto '{nombre}' no tiene categoría arancelaria válida.");
            }
        }

        var gastoLocalDict = new Dictionary<int, decimal>();

        foreach (var gasto in orden.GastosImportacion)
        {
            decimal montoLocal;
            var fechaGasto = ObtenerFechaGasto(gasto);
            if (fechaGasto is null)
            {
                return ServiceResult<LandedCostResumenDto>.Fail($"No se puede calcular la orden porque el gasto '{gasto.Tipo}' no tiene fecha válida registrada.");
            }

            if (gasto.MonedaId == monedaLocal.Id)
            {
                montoLocal = gasto.Monto;
            }
            else
            {
                var tasaGastoResultado = await _tasaCambioService.ObtenerTasaVigenteAsync(gasto.MonedaId, monedaLocal.Id, fechaGasto.Value);
                if (!tasaGastoResultado.Success || tasaGastoResultado.Data is null)
                {
                    return ServiceResult<LandedCostResumenDto>.Fail($"No existe tasa de cambio válida para el gasto '{gasto.Tipo}' con fecha {fechaGasto.Value:dd/MM/yyyy}.");
                }

                montoLocal = gasto.Monto * tasaGastoResultado.Data.Tasa;
            }

            gastoLocalDict[gasto.Id] = montoLocal;
        }

        var hayDistribucionPorPeso = orden.GastosImportacion.Any(g => g.MetodoDistribucion == MetodoDistribucion.PorPeso);
        if (hayDistribucionPorPeso && orden.DetallesProducto.Any(d => d.Producto is null || d.Producto.Peso <= 0))
        {
            return ServiceResult<LandedCostResumenDto>.Fail("Existen gastos distribuidos por peso pero hay productos sin peso configurado.");
        }

        var hayDistribucionPorVolumen = orden.GastosImportacion.Any(g => g.MetodoDistribucion == MetodoDistribucion.PorVolumen);
        if (hayDistribucionPorVolumen && orden.DetallesProducto.Any(d =>
                d.Producto is null ||
                !d.Producto.Largo.HasValue || !d.Producto.Ancho.HasValue || !d.Producto.Alto.HasValue ||
                d.Producto.Largo <= 0 || d.Producto.Ancho <= 0 || d.Producto.Alto <= 0))
        {
            return ServiceResult<LandedCostResumenDto>.Fail("Existen gastos distribuidos por volumen pero hay productos sin dimensiones configuradas.");
        }

        var fobLocalDict = new Dictionary<int, decimal>();
        foreach (var detalle in orden.DetallesProducto)
        {
            fobLocalDict[detalle.Id] = detalle.Cantidad * detalle.PrecioUnitarioFOB * tasaOrden;
        }

        var fobTotalLocal = fobLocalDict.Values.Sum();
        var pesoTotalOrden = orden.DetallesProducto.Sum(d => d.Cantidad * (d.Producto?.Peso ?? 0m));
        var volumenTotalOrden = orden.DetallesProducto.Sum(d => d.Cantidad * (d.Producto?.Largo ?? 0m) * (d.Producto?.Ancho ?? 0m) * (d.Producto?.Alto ?? 0m));
        var cantidadTotalOrden = orden.DetallesProducto.Sum(d => d.Cantidad);

        var fleteLocal = gastoLocalDict.TryGetValue(flete.Id, out var fleteMonto) ? fleteMonto : 0m;
        var seguroLocal = gastoLocalDict.TryGetValue(seguro.Id, out var seguroMonto) ? seguroMonto : 0m;

        var gastosLocalesList = orden.GastosImportacion
            .Where(g => g.Id != flete.Id && g.Id != seguro.Id)
            .Select(g => (Gasto: g, MontoLocal: gastoLocalDict.TryGetValue(g.Id, out var monto) ? monto : 0m))
            .ToList();

        var productos = new List<LandedCostDetalleProductoDto>();

        foreach (var detalle in orden.DetallesProducto)
        {
            var fobProductoLocal = fobLocalDict[detalle.Id];
            var factorFOB = fobTotalLocal > 0 ? fobProductoLocal / fobTotalLocal : 0m;

            var fleteAsignado = fleteLocal * factorFOB;
            var seguroAsignado = seguroLocal * factorFOB;
            var cif = fobProductoLocal + fleteAsignado + seguroAsignado;

            var categoria = detalle.Producto!.CategoriaArancelaria!;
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
                decimal factor = gasto.MetodoDistribucion switch
                {
                    MetodoDistribucion.PorValorFOB => fobTotalLocal > 0 ? fobProductoLocal / fobTotalLocal : 0m,
                    MetodoDistribucion.PorPeso => pesoTotalOrden > 0 ? (detalle.Cantidad * (detalle.Producto?.Peso ?? 0m)) / pesoTotalOrden : 0m,
                    MetodoDistribucion.PorVolumen => volumenTotalOrden > 0
                        ? (detalle.Cantidad * (detalle.Producto?.Largo ?? 0m) * (detalle.Producto?.Ancho ?? 0m) * (detalle.Producto?.Alto ?? 0m)) / volumenTotalOrden
                        : 0m,
                    MetodoDistribucion.PorCantidad => cantidadTotalOrden > 0 ? detalle.Cantidad / cantidadTotalOrden : 0m,
                    _ => 0m
                };

                gastosLocalesProducto += montoLocal * factor;
            }

            var costoTotal = fobProductoLocal + fleteAsignado + seguroAsignado + arancel + impuestoSelectivo + tasaServicioAduanal + itbis + gastosLocalesProducto;
            var costoUnitario = detalle.Cantidad > 0 ? costoTotal / detalle.Cantidad : 0m;

            decimal precioSugerido;
            if (detalle.MargenDeseado > 0)
            {
                var divisor = 1m - (detalle.MargenDeseado / 100m);
                precioSugerido = divisor > 0 ? costoUnitario / divisor : costoUnitario;
            }
            else
            {
                precioSugerido = costoUnitario;
            }

            productos.Add(new LandedCostDetalleProductoDto
            {
                ProductoId = detalle.ProductoId,
                ProductoNombre = detalle.Producto?.Nombre ?? string.Empty,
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
                MargenDeseado = detalle.MargenDeseado
            });
        }

        var resumen = new LandedCostResumenDto
        {
            OrdenId = orden.Id,
            NumeroOrden = orden.NumeroOrden,
            MonedaLocal = monedaLocal.Nombre,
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
            Productos = productos
        };

        return ServiceResult<LandedCostResumenDto>.Ok(resumen);
    }

    // Guarda el calculo oficial de landed cost y evita recalculos sobre una orden cerrada.
    public async Task<ServiceResult> GuardarCalculoOficialAsync(int ordenId)
    {
        var yaExiste = await _context.LandedCostResultados.AnyAsync(l => l.OrdenImportacionId == ordenId);
        if (yaExiste)
        {
            return ServiceResult.Fail("Esta orden ya tiene un cálculo oficial guardado. No se puede recalcular.");
        }

        var calculo = await CalcularAsync(ordenId);
        if (!calculo.Success || calculo.Data is null)
        {
            return ServiceResult.Fail(calculo.ErrorMessage ?? "No fue posible calcular el landed cost.");
        }

        var monedaLocal = await _context.Monedas.FirstOrDefaultAsync(m => m.EsMonedaLocal && m.Activa);
        if (monedaLocal is null)
        {
            return ServiceResult.Fail("No se puede calcular la orden porque no existe una moneda local configurada.");
        }

        var resultado = new LandedCostResultado
        {
            OrdenImportacionId = ordenId,
            MonedaLocalId = monedaLocal.Id,
            FOBTotalLocal = calculo.Data.FOBTotalLocal,
            FleteTotalLocal = calculo.Data.FleteTotalLocal,
            SeguroTotalLocal = calculo.Data.SeguroTotalLocal,
            ArancelTotal = calculo.Data.ArancelTotal,
            ImpuestoSelectivoTotal = calculo.Data.ImpuestoSelectivoTotal,
            TasaServicioAduanalTotal = calculo.Data.TasaServicioAduanalTotal,
            ITBISTotal = calculo.Data.ITBISTotal,
            GastosLocalesTotal = calculo.Data.GastosLocalesTotal,
            CostoTotalImportacion = calculo.Data.CostoTotalImportacion,
            FechaCalculo = DateTime.Now
        };

        _context.LandedCostResultados.Add(resultado);
        await _context.SaveChangesAsync();

        var detalles = calculo.Data.Productos.Select(p => new LandedCostDetalle
        {
            LandedCostResultadoId = resultado.Id,
            ProductoId = p.ProductoId,
            Cantidad = p.Cantidad,
            PrecioUnitarioFOB = p.PrecioUnitarioFOB,
            FOBLocal = p.FOBLocal,
            FleteAsignado = p.FleteAsignado,
            SeguroAsignado = p.SeguroAsignado,
            CIF = p.CIF,
            Arancel = p.Arancel,
            ImpuestoSelectivo = p.ImpuestoSelectivo,
            TasaServicioAduanal = p.TasaServicioAduanal,
            ITBIS = p.ITBIS,
            GastosLocalesAsignados = p.GastosLocalesAsignados,
            CostoTotal = p.CostoTotal,
            CostoUnitario = p.CostoUnitario,
            PrecioSugerido = p.PrecioSugerido,
            MargenDeseado = p.MargenDeseado
        });

        _context.LandedCostDetalles.AddRange(detalles);

        var orden = await _context.OrdenesImportacion.FirstOrDefaultAsync(o => o.Id == ordenId);
        if (orden is not null)
        {
            orden.Estado = EstadoOrden.Calculada;
            orden.TieneCalculoOficial = true;
            orden.FechaModificacion = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Recupera el calculo oficial guardado para consultar el resultado historico de la orden.
    public async Task<ServiceResult<LandedCostResumenDto>> ObtenerCalculoOficialAsync(int ordenId)
    {
        var resultado = await _context.LandedCostResultados
            .Include(r => r.Detalles)
                .ThenInclude(d => d.Producto)
            .Include(r => r.MonedaLocal)
            .Include(r => r.OrdenImportacion)
            .FirstOrDefaultAsync(r => r.OrdenImportacionId == ordenId);

        if (resultado is null)
        {
            return ServiceResult<LandedCostResumenDto>.Ok(null!);
        }

        var resumen = new LandedCostResumenDto
        {
            OrdenId = resultado.OrdenImportacionId,
            NumeroOrden = resultado.OrdenImportacion?.NumeroOrden ?? string.Empty,
            MonedaLocal = resultado.MonedaLocal?.Nombre ?? string.Empty,
            EsOficial = true,
            FOBTotalLocal = resultado.FOBTotalLocal,
            FleteTotalLocal = resultado.FleteTotalLocal,
            SeguroTotalLocal = resultado.SeguroTotalLocal,
            ArancelTotal = resultado.ArancelTotal,
            ImpuestoSelectivoTotal = resultado.ImpuestoSelectivoTotal,
            TasaServicioAduanalTotal = resultado.TasaServicioAduanalTotal,
            ITBISTotal = resultado.ITBISTotal,
            GastosLocalesTotal = resultado.GastosLocalesTotal,
            CostoTotalImportacion = resultado.CostoTotalImportacion,
            Productos = resultado.Detalles.Select(d => new LandedCostDetalleProductoDto
            {
                ProductoId = d.ProductoId,
                ProductoNombre = d.Producto?.Nombre ?? string.Empty,
                Cantidad = d.Cantidad,
                PrecioUnitarioFOB = d.PrecioUnitarioFOB,
                FOBLocal = d.FOBLocal,
                FleteAsignado = d.FleteAsignado,
                SeguroAsignado = d.SeguroAsignado,
                CIF = d.CIF,
                Arancel = d.Arancel,
                ImpuestoSelectivo = d.ImpuestoSelectivo,
                TasaServicioAduanal = d.TasaServicioAduanal,
                ITBIS = d.ITBIS,
                GastosLocalesAsignados = d.GastosLocalesAsignados,
                CostoTotal = d.CostoTotal,
                CostoUnitario = d.CostoUnitario,
                PrecioSugerido = d.PrecioSugerido,
                MargenDeseado = d.MargenDeseado
            }).ToList()
        };

        return ServiceResult<LandedCostResumenDto>.Ok(resumen);
    }

    // Extrae la fecha relevante de un gasto para seleccionar la tasa de cambio aplicable.
    private DateTime? ObtenerFechaGasto(GastoImportacion gasto)
    {
        var tieneFecha = _context.Model.FindEntityType(typeof(GastoImportacion))?.FindProperty("Fecha") is not null;
        if (!tieneFecha)
        {
            return null;
        }

        var valor = _context.Entry(gasto).Property("Fecha").CurrentValue;
        if (valor is DateTime fecha)
        {
            return fecha;
        }

        return null;
    }
}

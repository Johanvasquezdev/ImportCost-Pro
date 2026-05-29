using Application.Common;
using Persistence.Common;
using Application.DTOs.LandedCost;
using Microsoft.EntityFrameworkCore;
using Persistence.Interfaces;
using Persistence.Entities;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar LandedCost y coordinar su persistencia.
public class LandedCostApplicationRepository : Application.Contracts.Persistence.ILandedCostRepository
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly Application.Contracts.Persistence.ITasaCambioRepository _tasaCambioRepository;

    public LandedCostApplicationRepository(IUnitOfWork unitOfWork, Application.Contracts.Persistence.ITasaCambioRepository tasaCambioRepository)
    {
        _unitOfWork = unitOfWork;
        _tasaCambioRepository = tasaCambioRepository;
    }

    // Calcula el landed cost de una orden distribuyendo gastos, aranceles e impuestos por producto.
    public async Task<ServiceResult<LandedCostResumenDto>> CalcularAsync(int ordenId)
    {
        var orden = await _unitOfWork.OrdenesImportacion.Query(true)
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

        var config = await _unitOfWork.ConfiguracionesImpuestos.Query(true).FirstOrDefaultAsync(c => c.Activo);
        if (config is null)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque no existe una configuracion de impuestos activa.");
        }

        var monedaLocal = await _unitOfWork.Monedas.Query(true).FirstOrDefaultAsync(m => m.EsMonedaLocal && m.Activa);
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
            var tasaOrdenResultado = await _tasaCambioRepository.ObtenerTasaVigenteAsync(orden.MonedaId, monedaLocal.Id, orden.FechaOrden);
            if (!tasaOrdenResultado.Success || tasaOrdenResultado.Data is null)
            {
                return ServiceResult<LandedCostResumenDto>.Fail("No existe una tasa de cambio activa válida para convertir la moneda de la orden a moneda local.");
            }

            tasaOrden = tasaOrdenResultado.Data.Tasa;
        }

        foreach (var detalle in orden.DetallesProducto)
        {
            if (detalle.Cantidad <= 0)
            {
                return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque todos los productos deben tener cantidad mayor que 0.");
            }

            if (detalle.PrecioUnitarioFOB <= 0)
            {
                return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque todos los productos deben tener precio FOB unitario mayor que 0.");
            }

            if (detalle.MargenDeseado < 0 || detalle.MargenDeseado >= 100)
            {
                return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque el margen deseado debe ser mayor o igual que 0 y menor que 100.");
            }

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
                var tasaGastoResultado = await _tasaCambioRepository.ObtenerTasaVigenteAsync(gasto.MonedaId, monedaLocal.Id, fechaGasto.Value);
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
        var hayDistribucionPorCantidad = orden.GastosImportacion.Any(g => g.MetodoDistribucion == MetodoDistribucion.PorCantidad);

        if (fobTotalLocal <= 0)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede calcular la orden porque el FOB total de la orden es 0.");
        }

        if (hayDistribucionPorPeso && pesoTotalOrden <= 0)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede dividir gastos por peso porque el peso total de la orden es 0.");
        }

        if (hayDistribucionPorVolumen && volumenTotalOrden <= 0)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede dividir gastos por volumen porque el volumen total de la orden es 0.");
        }

        if (hayDistribucionPorCantidad && cantidadTotalOrden <= 0)
        {
            return ServiceResult<LandedCostResumenDto>.Fail("No se puede dividir gastos por cantidad porque la cantidad total de la orden es 0.");
        }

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
            var factorFOB = fobProductoLocal / fobTotalLocal;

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
                    MetodoDistribucion.PorValorFOB => fobProductoLocal / fobTotalLocal,
                    MetodoDistribucion.PorPeso => (detalle.Cantidad * detalle.Producto!.Peso) / pesoTotalOrden,
                    MetodoDistribucion.PorVolumen => (detalle.Cantidad * detalle.Producto!.Largo!.Value * detalle.Producto.Ancho!.Value * detalle.Producto.Alto!.Value) / volumenTotalOrden,
                    MetodoDistribucion.PorCantidad => detalle.Cantidad / cantidadTotalOrden,
                    _ => 0m
                };

                gastosLocalesProducto += montoLocal * factor;
            }

            var costoTotal = fobProductoLocal + fleteAsignado + seguroAsignado + arancel + impuestoSelectivo + tasaServicioAduanal + itbis + gastosLocalesProducto;
            var costoUnitario = costoTotal / detalle.Cantidad;

            decimal precioSugerido;
            if (detalle.MargenDeseado > 0)
            {
                var divisor = 1m - (detalle.MargenDeseado / 100m);
                precioSugerido = costoUnitario / divisor;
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
                MargenDeseado = detalle.MargenDeseado,
                PorcentajeArancelAplicado = categoria.PorcentajeArancel,
                PorcentajeITBISAplicado = categoria.AplicaITBIS ? config.PorcentajeITBISDefecto : 0m,
                PorcentajeImpuestoSelectivoAplicado = categoria.AplicaImpuestoSelectivo ? categoria.PorcentajeImpuestoSelectivo : 0m,
                PorcentajeTasaServicioAduanalAplicado = config.PorcentajeTasaServicioAduanal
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
            TasaCambioOrdenUsada = tasaOrden,
            PorcentajeTasaServicioAduanalAplicado = config.PorcentajeTasaServicioAduanal,
            PorcentajeITBISAplicado = config.PorcentajeITBISDefecto,
            PorcentajeArancelDefectoAplicado = config.PorcentajeArancelDefecto,
            Productos = productos
        };

        return ServiceResult<LandedCostResumenDto>.Ok(resumen);
    }

    // Guarda el calculo oficial de landed cost y evita recalculos sobre una orden cerrada.
    public async Task<ServiceResult> GuardarCalculoOficialAsync(int ordenId)
    {
        var yaExiste = await _unitOfWork.LandedCostResultados.Query(true).AnyAsync(l => l.OrdenImportacionId == ordenId);
        if (yaExiste)
        {
            return ServiceResult.Fail("Esta orden ya tiene un cálculo oficial guardado. No se puede recalcular.");
        }

        var calculo = await CalcularAsync(ordenId);
        if (!calculo.Success || calculo.Data is null)
        {
            return ServiceResult.Fail(calculo.ErrorMessage ?? "No fue posible calcular el landed cost.");
        }

        var monedaLocal = await _unitOfWork.Monedas.Query(true).FirstOrDefaultAsync(m => m.EsMonedaLocal && m.Activa);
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
            TasaCambioOrdenUsada = calculo.Data.TasaCambioOrdenUsada,
            PorcentajeTasaServicioAduanalAplicado = calculo.Data.PorcentajeTasaServicioAduanalAplicado,
            PorcentajeITBISAplicado = calculo.Data.PorcentajeITBISAplicado,
            PorcentajeArancelDefectoAplicado = calculo.Data.PorcentajeArancelDefectoAplicado,
            FechaCalculo = DateTime.Now
        };

        await _unitOfWork.LandedCostResultados.AddAsync(resultado);
        await _unitOfWork.SaveChangesAsync();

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
            MargenDeseado = p.MargenDeseado,
            PorcentajeArancelAplicado = p.PorcentajeArancelAplicado,
            PorcentajeITBISAplicado = p.PorcentajeITBISAplicado,
            PorcentajeImpuestoSelectivoAplicado = p.PorcentajeImpuestoSelectivoAplicado,
            PorcentajeTasaServicioAduanalAplicado = p.PorcentajeTasaServicioAduanalAplicado
        });

        await _unitOfWork.LandedCostDetalles.AddRangeAsync(detalles);

        var orden = await _unitOfWork.OrdenesImportacion.Query(true).FirstOrDefaultAsync(o => o.Id == ordenId);
        if (orden is not null)
        {
            orden.Estado = EstadoOrden.Calculada;
            orden.TieneCalculoOficial = true;
            orden.FechaModificacion = DateTime.UtcNow;
        }

        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Recupera el calculo oficial guardado para consultar el resultado historico de la orden.
    public async Task<ServiceResult<LandedCostResumenDto>> ObtenerCalculoOficialAsync(int ordenId)
    {
        var resultado = await _unitOfWork.LandedCostResultados.Query(true)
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
            TasaCambioOrdenUsada = resultado.TasaCambioOrdenUsada,
            PorcentajeTasaServicioAduanalAplicado = resultado.PorcentajeTasaServicioAduanalAplicado,
            PorcentajeITBISAplicado = resultado.PorcentajeITBISAplicado,
            PorcentajeArancelDefectoAplicado = resultado.PorcentajeArancelDefectoAplicado,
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
                MargenDeseado = d.MargenDeseado,
                PorcentajeArancelAplicado = d.PorcentajeArancelAplicado,
                PorcentajeITBISAplicado = d.PorcentajeITBISAplicado,
                PorcentajeImpuestoSelectivoAplicado = d.PorcentajeImpuestoSelectivoAplicado,
                PorcentajeTasaServicioAduanalAplicado = d.PorcentajeTasaServicioAduanalAplicado
            }).ToList()
        };

        return ServiceResult<LandedCostResumenDto>.Ok(resumen);
    }

    // Extrae la fecha relevante de un gasto para seleccionar la tasa de cambio aplicable.
    private DateTime? ObtenerFechaGasto(GastoImportacion gasto)
    {
        return gasto.Fecha;
    }
}

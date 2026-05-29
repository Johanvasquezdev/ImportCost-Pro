using Application.Common;
using Application.DTOs.LandedCost;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;

namespace Persistence.Repositories;

// Implementa el acceso a datos necesario para calcular, guardar y consultar landed cost.
public class LandedCostRepository : Application.Interfaces.ILandedCostRepository
{
    private readonly AppDbContext _context;

    public LandedCostRepository(AppDbContext context)
    {
        _context = context;
    }

    // Carga la orden, productos, gastos, moneda local y configuracion fiscal que el servicio necesita para calcular.
    public async Task<LandedCostCalculoDataDto?> ObtenerDatosParaCalculoAsync(int ordenId)
    {
        var orden = await _context.OrdenesImportacion
            .Include(o => o.DetallesProducto)
                .ThenInclude(d => d.Producto)
                    .ThenInclude(p => p!.CategoriaArancelaria)
            .Include(o => o.GastosImportacion)
            .FirstOrDefaultAsync(o => o.Id == ordenId);

        if (orden is null)
        {
            return null;
        }

        var monedaLocal = await _context.Monedas
            .Where(m => m.EsMonedaLocal && m.Activa)
            .Select(m => new { m.Id, m.Nombre })
            .FirstOrDefaultAsync();

        var config = await _context.ConfiguracionesImpuestos
            .Where(c => c.Activo)
            .OrderBy(c => c.Id)
            .Select(c => new LandedCostConfiguracionImpuestosDto
            {
                PorcentajeTasaServicioAduanal = c.PorcentajeTasaServicioAduanal,
                PorcentajeITBISDefecto = c.PorcentajeITBISDefecto,
                PorcentajeArancelDefecto = c.PorcentajeArancelDefecto
            })
            .FirstOrDefaultAsync();

        return new LandedCostCalculoDataDto
        {
            OrdenId = orden.Id,
            NumeroOrden = orden.NumeroOrden,
            MonedaId = orden.MonedaId,
            FechaOrden = orden.FechaOrden,
            Estado = orden.Estado,
            MonedaLocalId = monedaLocal?.Id,
            MonedaLocalNombre = monedaLocal?.Nombre ?? string.Empty,
            ConfiguracionImpuestos = config,
            DetallesProducto = orden.DetallesProducto.Select(d => new LandedCostDetalleCalculoDto
            {
                DetalleId = d.Id,
                ProductoId = d.ProductoId,
                ProductoNombre = d.Producto?.Nombre ?? string.Empty,
                Cantidad = d.Cantidad,
                PrecioUnitarioFOB = d.PrecioUnitarioFOB,
                MargenDeseado = d.MargenDeseado,
                Peso = d.Producto?.Peso ?? 0m,
                Largo = d.Producto?.Largo,
                Ancho = d.Producto?.Ancho,
                Alto = d.Producto?.Alto,
                CategoriaArancelaria = d.Producto?.CategoriaArancelaria is null
                    ? null
                    : new LandedCostCategoriaArancelariaDto
                    {
                        PorcentajeArancel = d.Producto.CategoriaArancelaria.PorcentajeArancel,
                        AplicaITBIS = d.Producto.CategoriaArancelaria.AplicaITBIS,
                        AplicaImpuestoSelectivo = d.Producto.CategoriaArancelaria.AplicaImpuestoSelectivo,
                        PorcentajeImpuestoSelectivo = d.Producto.CategoriaArancelaria.PorcentajeImpuestoSelectivo
                    }
            }).ToList(),
            GastosImportacion = orden.GastosImportacion.Select(g => new LandedCostGastoCalculoDto
            {
                Id = g.Id,
                Tipo = g.Tipo,
                MonedaId = g.MonedaId,
                Monto = g.Monto,
                Fecha = g.Fecha,
                MetodoDistribucion = g.MetodoDistribucion
            }).ToList()
        };
    }

    // Verifica si ya existe un resultado oficial para impedir recalculos oficiales duplicados.
    public Task<bool> ExisteCalculoOficialAsync(int ordenId)
    {
        return _context.LandedCostResultados.AnyAsync(l => l.OrdenImportacionId == ordenId);
    }

    // Persiste el resultado oficial calculado por el servicio y actualiza el estado de la orden.
    public async Task<ServiceResult> GuardarCalculoOficialAsync(LandedCostResumenDto calculo)
    {
        var yaExiste = await ExisteCalculoOficialAsync(calculo.OrdenId);
        if (yaExiste)
        {
            return ServiceResult.Fail("Esta orden ya tiene un calculo oficial guardado. No se puede recalcular.");
        }

        var orden = await _context.OrdenesImportacion.FirstOrDefaultAsync(o => o.Id == calculo.OrdenId);
        if (orden is null)
        {
            return ServiceResult.Fail("Orden no encontrada.");
        }

        var resultado = new LandedCostResultado
        {
            OrdenImportacionId = calculo.OrdenId,
            MonedaLocalId = calculo.MonedaLocalId,
            FOBTotalLocal = calculo.FOBTotalLocal,
            FleteTotalLocal = calculo.FleteTotalLocal,
            SeguroTotalLocal = calculo.SeguroTotalLocal,
            ArancelTotal = calculo.ArancelTotal,
            ImpuestoSelectivoTotal = calculo.ImpuestoSelectivoTotal,
            TasaServicioAduanalTotal = calculo.TasaServicioAduanalTotal,
            ITBISTotal = calculo.ITBISTotal,
            GastosLocalesTotal = calculo.GastosLocalesTotal,
            CostoTotalImportacion = calculo.CostoTotalImportacion,
            TasaCambioOrdenUsada = calculo.TasaCambioOrdenUsada,
            PorcentajeTasaServicioAduanalAplicado = calculo.PorcentajeTasaServicioAduanalAplicado,
            PorcentajeITBISAplicado = calculo.PorcentajeITBISAplicado,
            PorcentajeArancelDefectoAplicado = calculo.PorcentajeArancelDefectoAplicado,
            FechaCalculo = DateTime.Now
        };

        await _context.LandedCostResultados.AddAsync(resultado);
        await _context.SaveChangesAsync();

        var detalles = calculo.Productos.Select(p => new LandedCostDetalle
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

        await _context.LandedCostDetalles.AddRangeAsync(detalles);

        orden.Estado = EstadoOrden.Calculada;
        orden.TieneCalculoOficial = true;
        orden.FechaModificacion = DateTime.UtcNow;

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
            MonedaLocalId = resultado.MonedaLocalId,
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
}

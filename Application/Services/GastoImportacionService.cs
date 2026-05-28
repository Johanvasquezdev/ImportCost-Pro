using Application.Common;
using Application.contracts;
using Application.DTOs.GastosImportacion;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;

namespace Application.Services;

// Define la clase GastoImportacionService y agrupa su comportamiento principal.
public class GastoImportacionService : IGastoImportacionService
{
    private readonly AppDbContext _context;

    public GastoImportacionService(AppDbContext context)
    {
        _context = context;
    }

    // Ejecuta la operacion AgregarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<GastoImportacionSelectDto>> AgregarAsync(int ordenId, GastoImportacionCreateDto dto)
    {
        var orden = await _context.OrdenesImportacion.FirstOrDefaultAsync(o => o.Id == ordenId);
        if (orden is null)
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("Orden no encontrada.");
        }

        if (orden.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("No se pueden registrar gastos en una orden que no está en estado Abierta.");
        }

        if (dto.Tipo == TipoGasto.FleteInternacional)
        {
            var yaExisteFlete = await _context.GastosImportacion.AnyAsync(g => g.OrdenImportacionId == ordenId && g.Tipo == TipoGasto.FleteInternacional);
            if (yaExisteFlete)
            {
                return ServiceResult<GastoImportacionSelectDto>.Fail("Ya existe un gasto de flete internacional registrado para esta orden.");
            }
        }

        if (dto.Tipo == TipoGasto.SeguroInternacional)
        {
            var yaExisteSeguro = await _context.GastosImportacion.AnyAsync(g => g.OrdenImportacionId == ordenId && g.Tipo == TipoGasto.SeguroInternacional);
            if (yaExisteSeguro)
            {
                return ServiceResult<GastoImportacionSelectDto>.Fail("Ya existe un gasto de seguro internacional registrado para esta orden.");
            }
        }

        var gasto = new GastoImportacion
        {
            OrdenImportacionId = ordenId,
            Tipo = dto.Tipo,
            MonedaId = dto.MonedaId,
            Monto = dto.Monto,
            MetodoDistribucion = dto.MetodoDistribucion
        };

        if (!AsignarFechaObligatoria(gasto, dto.Fecha))
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("No se puede registrar el gasto porque el campo Fecha no está configurado en el modelo.");
        }

        _context.GastosImportacion.Add(gasto);
        await _context.SaveChangesAsync();

        var gastoCreado = await _context.GastosImportacion
            .Include(g => g.Moneda)
            .FirstAsync(g => g.Id == gasto.Id);

        return ServiceResult<GastoImportacionSelectDto>.Ok(MapToSelectDto(gastoCreado));
    }

    // Ejecuta la operacion ActualizarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<GastoImportacionSelectDto>> ActualizarAsync(GastoImportacionEditDto dto)
    {
        var gasto = await _context.GastosImportacion
            .Include(g => g.OrdenImportacion)
            .Include(g => g.Moneda)
            .FirstOrDefaultAsync(g => g.Id == dto.Id);

        if (gasto is null)
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("Gasto no encontrado.");
        }

        if (gasto.OrdenImportacion is null || gasto.OrdenImportacion.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("No se pueden editar gastos de una orden que no está en estado Abierta.");
        }

        if (!AsignarFechaObligatoria(gasto, dto.Fecha))
        {
            return ServiceResult<GastoImportacionSelectDto>.Fail("No se puede editar el gasto porque el campo Fecha no está configurado en el modelo.");
        }

        gasto.Monto = dto.Monto;
        gasto.MetodoDistribucion = dto.MetodoDistribucion;

        await _context.SaveChangesAsync();

        return ServiceResult<GastoImportacionSelectDto>.Ok(MapToSelectDto(gasto));
    }

    // Ejecuta la operacion EliminarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var gasto = await _context.GastosImportacion
            .Include(g => g.OrdenImportacion)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (gasto is null)
        {
            return ServiceResult.Fail("Gasto no encontrado.");
        }

        if (gasto.OrdenImportacion is null || gasto.OrdenImportacion.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult.Fail("No se pueden eliminar gastos de una orden que no está en estado Abierta.");
        }

        _context.GastosImportacion.Remove(gasto);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Ejecuta la operacion ObtenerPorOrdenAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<GastoImportacionSelectDto>>> ObtenerPorOrdenAsync(int ordenId)
    {
        var gastos = await _context.GastosImportacion
            .Include(g => g.Moneda)
            .Where(g => g.OrdenImportacionId == ordenId)
            .OrderBy(g => g.Id)
            .Select(g => new GastoImportacionSelectDto
            {
                Id = g.Id,
                Tipo = g.Tipo,
                MonedaNombre = g.Moneda != null ? g.Moneda.Nombre : string.Empty,
                Monto = g.Monto,
                MetodoDistribucion = g.MetodoDistribucion
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<GastoImportacionSelectDto>>.Ok(gastos);
    }

    // Ejecuta la operacion MapToSelectDto y devuelve el resultado correspondiente.
    private static GastoImportacionSelectDto MapToSelectDto(GastoImportacion gasto)
    {
        return new GastoImportacionSelectDto
        {
            Id = gasto.Id,
            Tipo = gasto.Tipo,
            MonedaNombre = gasto.Moneda?.Nombre ?? string.Empty,
            Monto = gasto.Monto,
            MetodoDistribucion = gasto.MetodoDistribucion
        };
    }

    // Ejecuta la operacion AsignarFechaObligatoria y devuelve el resultado correspondiente.
    private bool AsignarFechaObligatoria(GastoImportacion gasto, DateTime fecha)
    {
        var tieneFecha = _context.Model.FindEntityType(typeof(GastoImportacion))?.FindProperty("Fecha") is not null;
        if (!tieneFecha)
        {
            return false;
        }

        _context.Entry(gasto).Property("Fecha").CurrentValue = fecha;
        return true;
    }
}

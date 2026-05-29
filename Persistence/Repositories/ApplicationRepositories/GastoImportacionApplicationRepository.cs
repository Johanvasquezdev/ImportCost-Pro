using Application.Common;
using Persistence.Common;
using Application.DTOs.GastosImportacion;
using Microsoft.EntityFrameworkCore;
using Persistence.Interfaces;
using Persistence.Entities;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar GastoImportacion y coordinar su persistencia.
public class GastoImportacionApplicationRepository : Application.Contracts.Persistence.IGastoImportacionRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public GastoImportacionApplicationRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Agrega una linea o gasto a la orden validando que la orden permita modificaciones.
    public async Task<ServiceResult<GastoImportacionSelectDto>> AgregarAsync(int ordenId, GastoImportacionCreateDto dto)
    {
        var orden = await _unitOfWork.OrdenesImportacion.Query(true).FirstOrDefaultAsync(o => o.Id == ordenId);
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
            var yaExisteFlete = await _unitOfWork.GastosImportacion.Query(true).AnyAsync(g => g.OrdenImportacionId == ordenId && g.Tipo == TipoGasto.FleteInternacional);
            if (yaExisteFlete)
            {
                return ServiceResult<GastoImportacionSelectDto>.Fail("Ya existe un gasto de flete internacional registrado para esta orden.");
            }
        }

        if (dto.Tipo == TipoGasto.SeguroInternacional)
        {
            var yaExisteSeguro = await _unitOfWork.GastosImportacion.Query(true).AnyAsync(g => g.OrdenImportacionId == ordenId && g.Tipo == TipoGasto.SeguroInternacional);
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
            Fecha = dto.Fecha,
            MetodoDistribucion = dto.MetodoDistribucion
        };

        await _unitOfWork.GastosImportacion.AddAsync(gasto);
        await _unitOfWork.SaveChangesAsync();

        var gastoCreado = await _unitOfWork.GastosImportacion.Query(true)
            .Include(g => g.Moneda)
            .FirstAsync(g => g.Id == gasto.Id);

        return ServiceResult<GastoImportacionSelectDto>.Ok(MapToSelectDto(gastoCreado));
    }

    // Actualiza un registro existente cuidando las reglas que protegen datos historicos.
    public async Task<ServiceResult<GastoImportacionSelectDto>> ActualizarAsync(GastoImportacionEditDto dto)
    {
        var gasto = await _unitOfWork.GastosImportacion.Query(true)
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

        gasto.Monto = dto.Monto;
        gasto.Fecha = dto.Fecha;
        gasto.MetodoDistribucion = dto.MetodoDistribucion;

        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<GastoImportacionSelectDto>.Ok(MapToSelectDto(gasto));
    }

    // Desactiva el registro mediante soft delete cuando no tiene dependencias bloqueantes.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var gasto = await _unitOfWork.GastosImportacion.Query(true)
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

        _unitOfWork.GastosImportacion.Remove(gasto);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Devuelve los registros asociados a una orden de importacion especifica.
    public async Task<ServiceResult<IEnumerable<GastoImportacionSelectDto>>> ObtenerPorOrdenAsync(int ordenId)
    {
        var gastos = await _unitOfWork.GastosImportacion.Query(true)
            .Include(g => g.Moneda)
            .Where(g => g.OrdenImportacionId == ordenId)
            .OrderBy(g => g.Id)
            .Select(g => new GastoImportacionSelectDto
            {
                Id = g.Id,
                Tipo = g.Tipo,
                MonedaNombre = g.Moneda != null ? g.Moneda.Nombre : string.Empty,
                Monto = g.Monto,
                Fecha = g.Fecha,
                MetodoDistribucion = g.MetodoDistribucion
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<GastoImportacionSelectDto>>.Ok(gastos);
    }

    // Convierte la entidad del dominio al DTO que se entrega a la capa web.
    private static GastoImportacionSelectDto MapToSelectDto(GastoImportacion gasto)
    {
        return new GastoImportacionSelectDto
        {
            Id = gasto.Id,
            Tipo = gasto.Tipo,
            MonedaNombre = gasto.Moneda?.Nombre ?? string.Empty,
            Monto = gasto.Monto,
            Fecha = gasto.Fecha,
            MetodoDistribucion = gasto.MetodoDistribucion
        };
    }
}

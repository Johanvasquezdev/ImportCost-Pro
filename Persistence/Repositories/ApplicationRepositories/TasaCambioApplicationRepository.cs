using Application.Common;
using Persistence.Common;
using Application.DTOs.TasasCambio;
using Microsoft.EntityFrameworkCore;
using Persistence.Interfaces;
using Persistence.Entities;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar TasaCambio y coordinar su persistencia.
public class TasaCambioApplicationRepository : Application.Contracts.Persistence.ITasaCambioRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public TasaCambioApplicationRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Crea un nuevo registro despues de validar duplicados y reglas del negocio.
    public async Task<ServiceResult<TasaCambioSelectDto>> CrearAsync(TasaCambioCreateDto dto)
    {
        if (dto.MonedaOrigenId == dto.MonedaDestinoId)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("La moneda de origen y destino no pueden ser la misma.");
        }

        if (dto.Tasa <= 0)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("La tasa debe ser mayor que 0.");
        }

        var tasa = new TasaCambio
        {
            MonedaOrigenId = dto.MonedaOrigenId,
            MonedaDestinoId = dto.MonedaDestinoId,
            Tasa = dto.Tasa,
            FechaVigencia = dto.FechaVigencia,
            Activa = dto.Activa
        };

        await _unitOfWork.TasasCambio.AddAsync(tasa);
        await _unitOfWork.SaveChangesAsync();

        var creada = await _unitOfWork.TasasCambio.Query(true)
            .Include(t => t.MonedaOrigen)
            .Include(t => t.MonedaDestino)
            .FirstAsync(t => t.Id == tasa.Id);

        return ServiceResult<TasaCambioSelectDto>.Ok(MapToSelectDto(creada));
    }

    // Actualiza un registro existente cuidando las reglas que protegen datos historicos.
    public async Task<ServiceResult<TasaCambioSelectDto>> ActualizarAsync(TasaCambioEditDto dto)
    {
        var tasa = await _unitOfWork.TasasCambio.Query(true).FirstOrDefaultAsync(t => t.Id == dto.Id);
        if (tasa is null)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("Tasa de cambio no encontrada.");
        }

        if (dto.MonedaOrigenId == dto.MonedaDestinoId)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("La moneda de origen y destino no pueden ser la misma.");
        }

        if (dto.Tasa <= 0)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("La tasa debe ser mayor que 0.");
        }

        tasa.MonedaOrigenId = dto.MonedaOrigenId;
        tasa.MonedaDestinoId = dto.MonedaDestinoId;
        tasa.Tasa = dto.Tasa;
        tasa.FechaVigencia = dto.FechaVigencia;
        tasa.Activa = dto.Activa;

        await _unitOfWork.SaveChangesAsync();

        var actualizada = await _unitOfWork.TasasCambio.Query(true)
            .Include(t => t.MonedaOrigen)
            .Include(t => t.MonedaDestino)
            .FirstAsync(t => t.Id == tasa.Id);

        return ServiceResult<TasaCambioSelectDto>.Ok(MapToSelectDto(actualizada));
    }

    // Desactiva el registro mediante soft delete cuando no tiene dependencias bloqueantes.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var tasa = await _unitOfWork.TasasCambio.Query(true).FirstOrDefaultAsync(t => t.Id == id);
        if (tasa is null)
        {
            return ServiceResult.Fail("Tasa de cambio no encontrada.");
        }

        try
        {
            var enUso = await _unitOfWork.LandedCostResultados.Query(true).AnyAsync(l => EF.Property<int>(l, "TasaCambioId") == id);
            if (enUso)
            {
                return ServiceResult.Fail("No se puede eliminar esta tasa de cambio porque está siendo utilizada en un cálculo oficial.");
            }
        }
        catch (InvalidOperationException)
        {
            return ServiceResult.Fail("No se puede validar la relación de tasa de cambio con cálculos oficiales porque la propiedad TasaCambioId no está configurada en el modelo.");
        }

        _unitOfWork.TasasCambio.Remove(tasa);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Busca un registro por su identificador y lo devuelve como DTO para la capa web.
    public async Task<ServiceResult<TasaCambioSelectDto>> ObtenerPorIdAsync(int id)
    {
        var tasa = await _unitOfWork.TasasCambio.Query(true)
            .Include(t => t.MonedaOrigen)
            .Include(t => t.MonedaDestino)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tasa is null)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("Tasa de cambio no encontrada.");
        }

        return ServiceResult<TasaCambioSelectDto>.Ok(MapToSelectDto(tasa));
    }

    // Devuelve solo las tasas o entidades activas disponibles para operaciones vigentes.
    public async Task<ServiceResult<IEnumerable<TasaCambioSelectDto>>> ObtenerActivas()
    {
        var tasas = await _unitOfWork.TasasCambio.Query(true)
            .Include(t => t.MonedaOrigen)
            .Include(t => t.MonedaDestino)
            .Where(t => t.Activa)
            .OrderByDescending(t => t.FechaVigencia)
            .Select(t => new TasaCambioSelectDto
            {
                Id = t.Id,
                MonedaOrigenNombre = t.MonedaOrigen != null ? t.MonedaOrigen.Nombre : string.Empty,
                MonedaOrigenCodigo = t.MonedaOrigen != null ? t.MonedaOrigen.CodigoISO : string.Empty,
                MonedaDestinoNombre = t.MonedaDestino != null ? t.MonedaDestino.Nombre : string.Empty,
                MonedaDestinoCodigo = t.MonedaDestino != null ? t.MonedaDestino.CodigoISO : string.Empty,
                Tasa = t.Tasa,
                FechaVigencia = t.FechaVigencia,
                Activa = t.Activa
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<TasaCambioSelectDto>>.Ok(tasas);
    }

    // Busca la tasa de cambio activa mas reciente para la moneda y fecha solicitadas.
    public async Task<ServiceResult<TasaCambioSelectDto>> ObtenerTasaVigenteAsync(int monedaOrigenId, int monedaDestinoId, DateTime fecha)
    {
        var tasa = await _unitOfWork.TasasCambio.Query(true)
            .Include(t => t.MonedaOrigen)
            .Include(t => t.MonedaDestino)
            .Where(t =>
                t.MonedaOrigenId == monedaOrigenId &&
                t.MonedaDestinoId == monedaDestinoId &&
                t.Activa &&
                t.FechaVigencia <= fecha)
            .OrderByDescending(t => t.FechaVigencia)
            .FirstOrDefaultAsync();

        if (tasa is null)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("No existe una tasa de cambio vigente para los criterios especificados.");
        }

        return ServiceResult<TasaCambioSelectDto>.Ok(MapToSelectDto(tasa));
    }

    // Convierte la entidad del dominio al DTO que se entrega a la capa web.
    private static TasaCambioSelectDto MapToSelectDto(TasaCambio tasa)
    {
        return new TasaCambioSelectDto
        {
            Id = tasa.Id,
            MonedaOrigenNombre = tasa.MonedaOrigen?.Nombre ?? string.Empty,
            MonedaOrigenCodigo = tasa.MonedaOrigen?.CodigoISO ?? string.Empty,
            MonedaDestinoNombre = tasa.MonedaDestino?.Nombre ?? string.Empty,
            MonedaDestinoCodigo = tasa.MonedaDestino?.CodigoISO ?? string.Empty,
            Tasa = tasa.Tasa,
            FechaVigencia = tasa.FechaVigencia,
            Activa = tasa.Activa
        };
    }
}

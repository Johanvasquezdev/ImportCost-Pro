using Application.Common;
using Application.contracts;
using Application.DTOs.TasasCambio;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Entities;

namespace Application.Services;

// Define la clase TasaCambioService y agrupa su comportamiento principal.
public class TasaCambioService : ITasaCambioService
{
    private readonly AppDbContext _context;

    public TasaCambioService(AppDbContext context)
    {
        _context = context;
    }

    // Ejecuta la operacion CrearAsync y devuelve el resultado correspondiente.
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

        _context.TasasCambio.Add(tasa);
        await _context.SaveChangesAsync();

        var creada = await _context.TasasCambio
            .Include(t => t.MonedaOrigen)
            .Include(t => t.MonedaDestino)
            .FirstAsync(t => t.Id == tasa.Id);

        return ServiceResult<TasaCambioSelectDto>.Ok(MapToSelectDto(creada));
    }

    // Ejecuta la operacion ActualizarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<TasaCambioSelectDto>> ActualizarAsync(TasaCambioEditDto dto)
    {
        var tasa = await _context.TasasCambio.FirstOrDefaultAsync(t => t.Id == dto.Id);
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

        await _context.SaveChangesAsync();

        var actualizada = await _context.TasasCambio
            .Include(t => t.MonedaOrigen)
            .Include(t => t.MonedaDestino)
            .FirstAsync(t => t.Id == tasa.Id);

        return ServiceResult<TasaCambioSelectDto>.Ok(MapToSelectDto(actualizada));
    }

    // Ejecuta la operacion EliminarAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var tasa = await _context.TasasCambio.FirstOrDefaultAsync(t => t.Id == id);
        if (tasa is null)
        {
            return ServiceResult.Fail("Tasa de cambio no encontrada.");
        }

        try
        {
            var enUso = await _context.LandedCostResultados.AnyAsync(l => EF.Property<int>(l, "TasaCambioId") == id);
            if (enUso)
            {
                return ServiceResult.Fail("No se puede eliminar esta tasa de cambio porque está siendo utilizada en un cálculo oficial.");
            }
        }
        catch (InvalidOperationException)
        {
            return ServiceResult.Fail("No se puede validar la relación de tasa de cambio con cálculos oficiales porque la propiedad TasaCambioId no está configurada en el modelo.");
        }

        _context.TasasCambio.Remove(tasa);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Ejecuta la operacion ObtenerPorIdAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<TasaCambioSelectDto>> ObtenerPorIdAsync(int id)
    {
        var tasa = await _context.TasasCambio
            .Include(t => t.MonedaOrigen)
            .Include(t => t.MonedaDestino)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tasa is null)
        {
            return ServiceResult<TasaCambioSelectDto>.Fail("Tasa de cambio no encontrada.");
        }

        return ServiceResult<TasaCambioSelectDto>.Ok(MapToSelectDto(tasa));
    }

    // Ejecuta la operacion ObtenerActivas y devuelve el resultado correspondiente.
    public async Task<ServiceResult<IEnumerable<TasaCambioSelectDto>>> ObtenerActivas()
    {
        var tasas = await _context.TasasCambio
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

    // Ejecuta la operacion ObtenerTasaVigenteAsync y devuelve el resultado correspondiente.
    public async Task<ServiceResult<TasaCambioSelectDto>> ObtenerTasaVigenteAsync(int monedaOrigenId, int monedaDestinoId, DateTime fecha)
    {
        var tasa = await _context.TasasCambio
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

    // Ejecuta la operacion MapToSelectDto y devuelve el resultado correspondiente.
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

using Application.Common;
using Persistence.Common;
using Application.DTOs.Monedas;
using Microsoft.EntityFrameworkCore;
using Persistence.Interfaces;
using Persistence.Entities;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar Moneda y coordinar su persistencia.
public class MonedaApplicationRepository : Application.Contracts.Persistence.IMonedaRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public MonedaApplicationRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Crea un nuevo registro despues de validar duplicados y reglas del negocio.
    public async Task<ServiceResult<MonedaSelectDto>> CrearAsync(MonedaCreateDto dto)
    {
        var codigo = dto.CodigoISO.Trim().ToUpper();

        var existe = await _unitOfWork.Monedas.Query(true).AnyAsync(m => m.CodigoISO == codigo);
        if (existe)
        {
            return ServiceResult<MonedaSelectDto>.Fail("Ya existe una moneda registrada con este código ISO.");
        }

        if (dto.EsMonedaLocal)
        {
            var tieneLocal = await _unitOfWork.Monedas.Query(true).AnyAsync(m => m.EsMonedaLocal);
            if (tieneLocal)
            {
                return ServiceResult<MonedaSelectDto>.Fail("Ya existe una moneda configurada como moneda local. Solo puede existir una moneda local en el sistema.");
            }
        }

        var moneda = new Moneda
        {
            Nombre = dto.Nombre,
            CodigoISO = codigo,
            Simbolo = dto.Simbolo,
            EsMonedaLocal = dto.EsMonedaLocal,
            Activa = dto.Activa
        };

        await _unitOfWork.Monedas.AddAsync(moneda);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<MonedaSelectDto>.Ok(MapToSelectDto(moneda));
    }

    // Actualiza un registro existente cuidando las reglas que protegen datos historicos.
    public async Task<ServiceResult<MonedaSelectDto>> ActualizarAsync(MonedaEditDto dto)
    {
        var moneda = await _unitOfWork.Monedas.Query(true).FirstOrDefaultAsync(m => m.Id == dto.Id);
        if (moneda is null)
        {
            return ServiceResult<MonedaSelectDto>.Fail("Moneda no encontrada.");
        }

        var codigo = dto.CodigoISO.Trim().ToUpper();

        var existe = await _unitOfWork.Monedas.Query(true).AnyAsync(m => m.Id != dto.Id && m.CodigoISO == codigo);
        if (existe)
        {
            return ServiceResult<MonedaSelectDto>.Fail("Ya existe una moneda registrada con este código ISO.");
        }

        if (dto.EsMonedaLocal && !moneda.EsMonedaLocal)
        {
            var tieneLocal = await _unitOfWork.Monedas.Query(true).AnyAsync(m => m.Id != dto.Id && m.EsMonedaLocal);
            if (tieneLocal)
            {
                return ServiceResult<MonedaSelectDto>.Fail("Ya existe una moneda configurada como moneda local. Solo puede existir una moneda local en el sistema.");
            }
        }

        moneda.Nombre = dto.Nombre;
        moneda.CodigoISO = codigo;
        moneda.Simbolo = dto.Simbolo;
        moneda.EsMonedaLocal = dto.EsMonedaLocal;
        moneda.Activa = dto.Activa;

        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<MonedaSelectDto>.Ok(MapToSelectDto(moneda));
    }

    // Desactiva el registro mediante soft delete cuando no tiene dependencias bloqueantes.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var moneda = await _unitOfWork.Monedas.Query(true).FirstOrDefaultAsync(m => m.Id == id);
        if (moneda is null)
        {
            return ServiceResult.Fail("Moneda no encontrada.");
        }

        var tieneProveedores = await _unitOfWork.Proveedores.Query(true).AnyAsync(p => p.MonedaId == id);
        var tieneOrdenes = await _unitOfWork.OrdenesImportacion.Query(true).AnyAsync(o => o.MonedaId == id);
        var tieneGastos = await _unitOfWork.GastosImportacion.Query(true).AnyAsync(g => g.MonedaId == id);
        var tieneTasasOrigen = await _unitOfWork.TasasCambio.Query(true).AnyAsync(t => t.MonedaOrigenId == id);
        var tieneTasasDestino = await _unitOfWork.TasasCambio.Query(true).AnyAsync(t => t.MonedaDestinoId == id);

        if (tieneProveedores || tieneOrdenes || tieneGastos || tieneTasasOrigen || tieneTasasDestino)
        {
            return ServiceResult.Fail("No se puede eliminar esta moneda porque está asociada a otros registros del sistema.");
        }

        _unitOfWork.Monedas.Remove(moneda);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Busca un registro por su identificador y lo devuelve como DTO para la capa web.
    public async Task<ServiceResult<MonedaSelectDto>> ObtenerPorIdAsync(int id)
    {
        var moneda = await _unitOfWork.Monedas.Query(true).FirstOrDefaultAsync(m => m.Id == id);
        if (moneda is null)
        {
            return ServiceResult<MonedaSelectDto>.Fail("Moneda no encontrada.");
        }

        return ServiceResult<MonedaSelectDto>.Ok(MapToSelectDto(moneda));
    }

    // Devuelve solo las tasas o entidades activas disponibles para operaciones vigentes.
    public async Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerActivas()
    {
        var monedas = await _unitOfWork.Monedas.Query(true)
            .Where(m => m.Activa)
            .OrderBy(m => m.Nombre)
            .Select(m => new MonedaSelectDto
            {
                Id = m.Id,
                Nombre = m.Nombre,
                CodigoISO = m.CodigoISO,
                Simbolo = m.Simbolo,
                EsMonedaLocal = m.EsMonedaLocal,
                Activa = m.Activa
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<MonedaSelectDto>>.Ok(monedas);
    }

    // Devuelve todos los registros para consultas administrativas, incluyendo estados no activos cuando aplica.
    public async Task<ServiceResult<IEnumerable<MonedaSelectDto>>> ObtenerTodas()
    {
        var monedas = await _unitOfWork.Monedas.Query(true)
            .OrderBy(m => m.Nombre)
            .Select(m => new MonedaSelectDto
            {
                Id = m.Id,
                Nombre = m.Nombre,
                CodigoISO = m.CodigoISO,
                Simbolo = m.Simbolo,
                EsMonedaLocal = m.EsMonedaLocal,
                Activa = m.Activa
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<MonedaSelectDto>>.Ok(monedas);
    }

    // Obtiene la moneda marcada como local para convertir y presentar costos del sistema.
    public async Task<ServiceResult<MonedaSelectDto>> ObtenerMonedaLocalAsync()
    {
        var moneda = await _unitOfWork.Monedas.Query(true).FirstOrDefaultAsync(m => m.EsMonedaLocal && m.Activa);
        if (moneda is null)
        {
            return ServiceResult<MonedaSelectDto>.Fail("No existe una moneda local configurada.");
        }

        return ServiceResult<MonedaSelectDto>.Ok(MapToSelectDto(moneda));
    }

    // Convierte la entidad del dominio al DTO que se entrega a la capa web.
    private static MonedaSelectDto MapToSelectDto(Moneda moneda)
    {
        return new MonedaSelectDto
        {
            Id = moneda.Id,
            Nombre = moneda.Nombre,
            CodigoISO = moneda.CodigoISO,
            Simbolo = moneda.Simbolo,
            EsMonedaLocal = moneda.EsMonedaLocal,
            Activa = moneda.Activa
        };
    }
}

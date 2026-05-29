using Application.Common;
using Persistence.Common;
using Application.DTOs.OrdenesImportacion;
using Microsoft.EntityFrameworkCore;
using Persistence.Interfaces;
using Persistence.Entities;

namespace Persistence.Repositories.ApplicationRepositories;

// Implementa las reglas de aplicacion para gestionar OrdenImportacion y coordinar su persistencia.
public class OrdenImportacionApplicationRepository : Application.Contracts.Persistence.IOrdenImportacionRepository
{
    private readonly IUnitOfWork _unitOfWork;

    public OrdenImportacionApplicationRepository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Crea un nuevo registro despues de validar duplicados y reglas del negocio.
    public async Task<ServiceResult<OrdenImportacionSelectDto>> CrearAsync(OrdenImportacionCreateDto dto)
    {
        var numeroOrden = dto.NumeroOrden.Trim();

        var existe = await _unitOfWork.OrdenesImportacion.Query(true).AnyAsync(o => o.NumeroOrden == numeroOrden);
        if (existe)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("Ya existe una orden con este número.");
        }

        var orden = new OrdenImportacion
        {
            NumeroOrden = numeroOrden,
            ImportadorId = dto.ImportadorId,
            ProveedorId = dto.ProveedorId,
            PaisOrigenId = dto.PaisOrigenId,
            MonedaId = dto.MonedaId,
            FechaOrden = dto.FechaOrden,
            Observaciones = dto.Observaciones,
            Estado = EstadoOrden.Abierta,
            FOBTotal = 0m,
            TieneCalculoOficial = false,
            FechaCreacion = DateTime.UtcNow
        };

        await _unitOfWork.OrdenesImportacion.AddAsync(orden);
        await _unitOfWork.SaveChangesAsync();

        var creada = await _unitOfWork.OrdenesImportacion.Query(true)
            .Include(o => o.Importador)
            .Include(o => o.Proveedor)
            .Include(o => o.PaisOrigen)
            .Include(o => o.Moneda)
            .FirstAsync(o => o.Id == orden.Id);

        return ServiceResult<OrdenImportacionSelectDto>.Ok(MapToSelectDto(creada));
    }

    // Actualiza un registro existente cuidando las reglas que protegen datos historicos.
    public async Task<ServiceResult<OrdenImportacionSelectDto>> ActualizarAsync(OrdenImportacionEditDto dto)
    {
        var orden = await _unitOfWork.OrdenesImportacion.Query(true).FirstOrDefaultAsync(o => o.Id == dto.Id);
        if (orden is null)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("Orden no encontrada.");
        }

        if (orden.Estado == EstadoOrden.Cerrada || orden.Estado == EstadoOrden.Cancelada)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("No se puede editar una orden cerrada o cancelada.");
        }

        if (orden.Estado == EstadoOrden.Calculada)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("No se puede editar una orden que ya tiene cálculo oficial.");
        }

        var numeroOrden = dto.NumeroOrden.Trim();
        var existe = await _unitOfWork.OrdenesImportacion.Query(true).AnyAsync(o => o.Id != dto.Id && o.NumeroOrden == numeroOrden);
        if (existe)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("Ya existe una orden con este número.");
        }

        orden.NumeroOrden = numeroOrden;
        orden.ImportadorId = dto.ImportadorId;
        orden.ProveedorId = dto.ProveedorId;
        orden.PaisOrigenId = dto.PaisOrigenId;
        orden.MonedaId = dto.MonedaId;
        orden.FechaOrden = dto.FechaOrden;
        orden.Observaciones = dto.Observaciones;
        orden.FechaModificacion = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();

        var actualizada = await _unitOfWork.OrdenesImportacion.Query(true)
            .Include(o => o.Importador)
            .Include(o => o.Proveedor)
            .Include(o => o.PaisOrigen)
            .Include(o => o.Moneda)
            .FirstAsync(o => o.Id == orden.Id);

        return ServiceResult<OrdenImportacionSelectDto>.Ok(MapToSelectDto(actualizada));
    }

    // Desactiva el registro mediante soft delete cuando no tiene dependencias bloqueantes.
    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var orden = await _unitOfWork.OrdenesImportacion.Query(true).FirstOrDefaultAsync(o => o.Id == id);
        if (orden is null)
        {
            return ServiceResult.Fail("Orden no encontrada.");
        }

        var tieneCalculoOficial = await _unitOfWork.LandedCostResultados.Query(true).AnyAsync(l => l.OrdenImportacionId == id);
        if (tieneCalculoOficial)
        {
            return ServiceResult.Fail("No se puede eliminar esta orden porque ya tiene un cálculo oficial de landed cost.");
        }

        _unitOfWork.OrdenesImportacion.Remove(orden);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Busca un registro por su identificador y lo devuelve como DTO para la capa web.
    public async Task<ServiceResult<OrdenImportacionSelectDto>> ObtenerPorIdAsync(int id)
    {
        var orden = await _unitOfWork.OrdenesImportacion.Query(true)
            .Include(o => o.Importador)
            .Include(o => o.Proveedor)
            .Include(o => o.PaisOrigen)
            .Include(o => o.Moneda)
            .Include(o => o.LandedCostResultado)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (orden is null)
        {
            return ServiceResult<OrdenImportacionSelectDto>.Fail("Orden no encontrada.");
        }

        return ServiceResult<OrdenImportacionSelectDto>.Ok(MapToSelectDto(orden));
    }

    // Devuelve todos los registros para consultas administrativas, incluyendo estados no activos cuando aplica.
    public async Task<ServiceResult<IEnumerable<OrdenImportacionSelectDto>>> ObtenerTodas()
    {
        var ordenes = await _unitOfWork.OrdenesImportacion.Query(true)
            .Include(o => o.Importador)
            .Include(o => o.Proveedor)
            .Include(o => o.PaisOrigen)
            .Include(o => o.Moneda)
            .Include(o => o.LandedCostResultado)
            .OrderByDescending(o => o.FechaOrden)
            .Select(o => new OrdenImportacionSelectDto
            {
                Id = o.Id,
                NumeroOrden = o.NumeroOrden,
                ImportadorNombre = o.Importador != null ? o.Importador.Nombre : string.Empty,
                ProveedorNombre = o.Proveedor != null ? o.Proveedor.Nombre : string.Empty,
                PaisOrigenNombre = o.PaisOrigen != null ? o.PaisOrigen.Nombre : string.Empty,
                MonedaNombre = o.Moneda != null ? o.Moneda.Nombre : string.Empty,
                FechaOrden = o.FechaOrden,
                FOBTotal = o.FOBTotal,
                Estado = o.Estado,
                TieneCalculoOficial = o.LandedCostResultado != null
            })
            .ToListAsync();

        return ServiceResult<IEnumerable<OrdenImportacionSelectDto>>.Ok(ordenes);
    }

    // Cambia una orden abierta al estado cancelada cuando sus reglas lo permiten.
    public async Task<ServiceResult> CancelarAsync(int id)
    {
        var orden = await _unitOfWork.OrdenesImportacion.Query(true).FirstOrDefaultAsync(o => o.Id == id);
        if (orden is null)
        {
            return ServiceResult.Fail("Orden no encontrada.");
        }

        if (orden.Estado != EstadoOrden.Abierta)
        {
            return ServiceResult.Fail("Solo se pueden cancelar órdenes en estado Abierta.");
        }

        orden.Estado = EstadoOrden.Cancelada;
        orden.FechaModificacion = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Cierra una orden calculada cuando ya existe un landed cost oficial valido.
    public async Task<ServiceResult> CerrarAsync(int id)
    {
        var orden = await _unitOfWork.OrdenesImportacion.Query(true)
            .Include(o => o.DetallesProducto)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (orden is null)
        {
            return ServiceResult.Fail("Orden no encontrada.");
        }

        if (orden.Estado != EstadoOrden.Calculada)
        {
            return ServiceResult.Fail("Solo se pueden cerrar órdenes en estado Calculada.");
        }

        var landedCost = await _unitOfWork.LandedCostResultados.Query(true).FirstOrDefaultAsync(l => l.OrdenImportacionId == id);
        if (landedCost is null)
        {
            return ServiceResult.Fail("No se puede cerrar esta orden porque no tiene un cálculo oficial guardado.");
        }

        if (landedCost.CostoTotalImportacion <= 0)
        {
            return ServiceResult.Fail("No se puede cerrar esta orden porque el costo total de importación es 0.");
        }

        if (!orden.DetallesProducto.Any())
        {
            return ServiceResult.Fail("No se puede cerrar esta orden porque no tiene productos registrados.");
        }

        orden.Estado = EstadoOrden.Cerrada;
        orden.FechaModificacion = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Convierte la entidad del dominio al DTO que se entrega a la capa web.
    private static OrdenImportacionSelectDto MapToSelectDto(OrdenImportacion orden)
    {
        return new OrdenImportacionSelectDto
        {
            Id = orden.Id,
            NumeroOrden = orden.NumeroOrden,
            ImportadorNombre = orden.Importador?.Nombre ?? string.Empty,
            ProveedorNombre = orden.Proveedor?.Nombre ?? string.Empty,
            PaisOrigenNombre = orden.PaisOrigen?.Nombre ?? string.Empty,
            MonedaNombre = orden.Moneda?.Nombre ?? string.Empty,
            FechaOrden = orden.FechaOrden,
            FOBTotal = orden.FOBTotal,
            Estado = orden.Estado,
            TieneCalculoOficial = orden.LandedCostResultado != null
        };
    }
}

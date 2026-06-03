using Application.Contracts;
using Application.DTOs.Productos;
using Persistence.Common;
using Persistence.Entities;
using Persistence.Repositories.Interfaces;

namespace Application.Services;

// Coordina las reglas de negocio de productos y delega la persistencia al repositorio.
public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;
    private readonly ICategoriaArancelariaRepository _categoriaRepository;

    public ProductoService(IProductoRepository repository, ICategoriaArancelariaRepository categoriaRepository)
    {
        _repository = repository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<ServiceResult<ProductoSelectDto>> CrearAsync(ProductoCreateDto dto)
    {
        var validation = ServiceValidation.ValidateDto<ProductoSelectDto>(dto) ??
            ValidateProducto(dto?.Nombre, dto?.Codigo, dto?.Descripcion, dto?.CategoriaArancelariaId ?? 0, dto?.Peso ?? 0, dto?.Largo, dto?.Ancho, dto?.Alto, dto?.UnidadMedida ?? default);
        if (validation is not null)
        {
            return validation;
        }

        var codigo = dto!.Codigo.Trim();
        if (await _repository.ExistsCodigoAsync(codigo))
        {
            return ServiceResult<ProductoSelectDto>.Fail("Ya existe un producto registrado con este codigo o referencia.");
        }

        var categoria = await _categoriaRepository.GetByIdAsync(dto.CategoriaArancelariaId);
        if (categoria is null || !categoria.Activa)
        {
            return ServiceResult<ProductoSelectDto>.Fail("La categoria arancelaria seleccionada no existe o no esta activa.");
        }

        var producto = new Producto
        {
            Nombre = dto.Nombre.Trim(),
            Codigo = codigo,
            Descripcion = dto.Descripcion,
            CategoriaArancelariaId = dto.CategoriaArancelariaId,
            UnidadMedida = dto.UnidadMedida,
            Peso = dto.Peso,
            Largo = dto.Largo,
            Ancho = dto.Ancho,
            Alto = dto.Alto,
            Activo = dto.Activo
        };

        await _repository.AddAsync(producto);
        await _repository.SaveChangesAsync();
        producto = await _repository.GetByIdAsync(producto.Id) ?? producto;
        return ServiceResult<ProductoSelectDto>.Ok(MapToDto(producto));
    }

    public async Task<ServiceResult<ProductoSelectDto>> ActualizarAsync(ProductoEditDto dto)
    {
        var validation = ServiceValidation.ValidateDto<ProductoSelectDto>(dto) ??
            ServiceValidation.ValidateId<ProductoSelectDto>(dto?.Id ?? 0, "producto") ??
            ValidateProducto(dto?.Nombre, dto?.Codigo, dto?.Descripcion, dto?.CategoriaArancelariaId ?? 0, dto?.Peso ?? 0, dto?.Largo, dto?.Ancho, dto?.Alto, dto?.UnidadMedida ?? default);
        if (validation is not null)
        {
            return validation;
        }

        var producto = await _repository.GetByIdAsync(dto!.Id);
        if (producto is null)
        {
            return ServiceResult<ProductoSelectDto>.Fail("Producto no encontrado.");
        }

        var codigo = dto.Codigo.Trim();
        if (await _repository.ExistsCodigoAsync(codigo, dto.Id))
        {
            return ServiceResult<ProductoSelectDto>.Fail("Ya existe un producto registrado con este codigo o referencia.");
        }

        var categoria = await _categoriaRepository.GetByIdAsync(dto.CategoriaArancelariaId);
        if (categoria is null || !categoria.Activa)
        {
            return ServiceResult<ProductoSelectDto>.Fail("La categoria arancelaria seleccionada no existe o no esta activa.");
        }

        producto.Nombre = dto.Nombre.Trim();
        producto.Codigo = codigo;
        producto.Descripcion = dto.Descripcion;
        producto.CategoriaArancelariaId = dto.CategoriaArancelariaId;
        producto.UnidadMedida = dto.UnidadMedida;
        producto.Peso = dto.Peso;
        producto.Largo = dto.Largo;
        producto.Ancho = dto.Ancho;
        producto.Alto = dto.Alto;
        producto.Activo = dto.Activo;

        _repository.Update(producto);
        await _repository.SaveChangesAsync();
        producto = await _repository.GetByIdAsync(producto.Id) ?? producto;
        return ServiceResult<ProductoSelectDto>.Ok(MapToDto(producto));
    }

    public async Task<ServiceResult> EliminarAsync(int id)
    {
        var validation = ServiceValidation.ValidateId(id, "producto");
        if (validation is not null)
        {
            return validation;
        }

        var producto = await _repository.GetByIdAsync(id);
        if (producto is null)
        {
            return ServiceResult.Fail("Producto no encontrado.");
        }

        if (await _repository.HasOrderDetailsAsync(id))
        {
            return ServiceResult.Fail("No se puede eliminar este producto porque esta asociado a ordenes. Cambie su estado a inactivo.");
        }

        _repository.Remove(producto);
        await _repository.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public Task<bool> TieneOrdenesAsync(int id) => _repository.HasOrderDetailsAsync(id);

    public async Task<ServiceResult<ProductoSelectDto>> ObtenerPorIdAsync(int id)
    {
        var validation = ServiceValidation.ValidateId<ProductoSelectDto>(id, "producto");
        if (validation is not null)
        {
            return validation;
        }

        var producto = await _repository.GetByIdAsync(id);
        return producto is null
            ? ServiceResult<ProductoSelectDto>.Fail("Producto no encontrado.")
            : ServiceResult<ProductoSelectDto>.Ok(MapToDto(producto));
    }

    public async Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerActivosAsync() =>
        ServiceResult<IEnumerable<ProductoSelectDto>>.Ok((await _repository.GetActiveAsync()).Select(MapToDto));

    public async Task<ServiceResult<IEnumerable<ProductoSelectDto>>> ObtenerTodosAsync() =>
        ServiceResult<IEnumerable<ProductoSelectDto>>.Ok((await _repository.GetAllAsync()).Select(MapToDto));

    private static ServiceResult<ProductoSelectDto>? ValidateProducto(string? nombre, string? codigo, string? descripcion, int categoriaArancelariaId, decimal peso, decimal? largo, decimal? ancho, decimal? alto, UnidadMedida unidadMedida)
    {
        if (!Enum.IsDefined(unidadMedida))
        {
            return ServiceResult<ProductoSelectDto>.Fail("La unidad de medida seleccionada no es valida.");
        }

        return ServiceValidation.ValidateRequiredString<ProductoSelectDto>(nombre, "El nombre del producto") ??
            ServiceValidation.ValidateMaxLength<ProductoSelectDto>(nombre, 200, "El nombre del producto") ??
            ServiceValidation.ValidateRequiredString<ProductoSelectDto>(codigo, "El codigo o referencia") ??
            ServiceValidation.ValidateMaxLength<ProductoSelectDto>(codigo, 50, "El codigo o referencia") ??
            ServiceValidation.ValidateMaxLength<ProductoSelectDto>(descripcion, 500, "La descripcion") ??
            ServiceValidation.ValidateId<ProductoSelectDto>(categoriaArancelariaId, "categoria arancelaria") ??
            ServiceValidation.ValidateNonNegative<ProductoSelectDto>(peso, "El peso") ??
            ServiceValidation.ValidateNonNegative<ProductoSelectDto>(largo, "El largo") ??
            ServiceValidation.ValidateNonNegative<ProductoSelectDto>(ancho, "El ancho") ??
            ServiceValidation.ValidateNonNegative<ProductoSelectDto>(alto, "El alto");
    }

    private static ProductoSelectDto MapToDto(Producto producto) => new()
    {
        Id = producto.Id,
        Nombre = producto.Nombre,
        Codigo = producto.Codigo,
        Descripcion = producto.Descripcion,
        CategoriaArancelariaId = producto.CategoriaArancelariaId,
        NombreCategoriaArancelaria = producto.CategoriaArancelaria?.Nombre ?? string.Empty,
        Activo = producto.Activo,
        Peso = producto.Peso,
        Largo = producto.Largo,
        Ancho = producto.Ancho,
        Alto = producto.Alto,
        UnidadMedida = producto.UnidadMedida
    };
}

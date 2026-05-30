using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Context;
using Persistence.Repositories;
using Persistence.Repositories.Interfaces;

namespace Persistence;

// Centraliza el registro de dependencias de persistencia, DbContext y repositorios.
public static class ServiceExtensions
{
    // Agrega al contenedor los servicios necesarios para acceder a SQL Server y repositorios.
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IPaisRepository, PaisRepository>();
        services.AddScoped<IMonedaRepository, MonedaRepository>();
        services.AddScoped<IImportadorRepository, ImportadorRepository>();
        services.AddScoped<IProveedorRepository, ProveedorRepository>();
        services.AddScoped<IProductoRepository, ProductoRepository>();
        services.AddScoped<ICategoriaArancelariaRepository, CategoriaArancelariaRepository>();
        services.AddScoped<ITasaCambioRepository, TasaCambioRepository>();
        services.AddScoped<IOrdenImportacionRepository, OrdenImportacionRepository>();
        services.AddScoped<IDetalleProductoRepository, DetalleProductoRepository>();
        services.AddScoped<IGastoImportacionRepository, GastoImportacionRepository>();
        services.AddScoped<IConfiguracionImpuestosRepository, ConfiguracionImpuestosRepository>();
        services.AddScoped<ILandedCostRepository, LandedCostRepository>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}

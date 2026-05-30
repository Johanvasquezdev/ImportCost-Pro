using Application.Contracts;
using Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence;

namespace Application;

// Registra en el contenedor de dependencias los servicios de aplicacion que usa la capa web.
public static class ServiceExtensions
{
    // Agrega al contenedor de dependencias todos los servicios de aplicacion del sistema.
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPaisService, PaisService>();
        services.AddScoped<IMonedaService, MonedaService>();
        services.AddScoped<IImportadorService, ImportadorService>();
        services.AddScoped<IProveedorService, ProveedorService>();
        services.AddScoped<IProductoService, ProductoService>();
        services.AddScoped<ICategoriaArancelariaService, CategoriaArancelariaService>();
        services.AddScoped<ITasaCambioService, TasaCambioService>();
        services.AddScoped<IOrdenImportacionService, OrdenImportacionService>();
        services.AddScoped<IDetalleProductoService, DetalleProductoService>();
        services.AddScoped<IGastoImportacionService, GastoImportacionService>();
        services.AddScoped<IConfiguracionImpuestosService, ConfiguracionImpuestosService>();
        services.AddScoped<ILandedCostService, LandedCostService>();

        return services;
    }

    // Agrega los servicios de aplicacion y registra persistencia desde Application para que Web no conozca Persistence.
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddApplicationServices();
        services.AddPersistenceServices(configuration);

        return services;
    }

}

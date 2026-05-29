using Application.Contracts;
using Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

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

    // Agrega los servicios de aplicacion y conecta la persistencia sin exponerla en la capa web.
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddApplicationServices();
        RegisterPersistenceServices(services, configuration);

        return services;
    }

    // Invoca el registro de Persistence desde Application para mantener limpio el Program de Web.
    private static void RegisterPersistenceServices(IServiceCollection services, IConfiguration configuration)
    {
        var persistenceAssembly = AppDomain.CurrentDomain
            .GetAssemblies()
            .FirstOrDefault(assembly => assembly.GetName().Name == "Persistence") ??
            Assembly.Load("Persistence");

        var serviceExtensionsType = persistenceAssembly.GetType("Persistence.ServiceExtensions")
            ?? throw new InvalidOperationException("No se encontro Persistence.ServiceExtensions para registrar la capa de persistencia.");

        var method = serviceExtensionsType.GetMethod("AddPersistenceServices", BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException("No se encontro AddPersistenceServices en la capa de persistencia.");

        method.Invoke(null, [services, configuration]);
    }
}

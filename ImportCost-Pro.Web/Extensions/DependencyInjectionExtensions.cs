using Application;
using Persistence;

namespace ImportCost_Pro.Extensions;

// Agrupa las dependencias principales del sistema para mantener limpio Program.cs.
public static class DependencyInjectionExtensions
{
    // Registra las capas Application y Persistence usando la configuracion de la aplicacion web.
    public static IServiceCollection AddImportCostProDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddApplicationServices();
        services.AddPersistenceServices(configuration);

        return services;
    }
}

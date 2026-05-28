using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Persistence.Context;

// Crea instancias del DbContext en tiempo de diseno para ejecutar migraciones de Entity Framework.
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    // Construye el DbContext con la cadena de conexion usada por las herramientas de migracion.
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer("Server=.;Database=ImportCostProDb;Integrated Security=true;TrustServerCertificate=true;");

        return new AppDbContext(optionsBuilder.Options);
    }
}

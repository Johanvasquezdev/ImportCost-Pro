using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Persistence.Context;

// Define la clase AppDbContextFactory y agrupa su comportamiento principal.
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    // Ejecuta la operacion CreateDbContext y devuelve el resultado correspondiente.
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer("Server=.;Database=ImportCostProDb;Integrated Security=true;TrustServerCertificate=true;");

        return new AppDbContext(optionsBuilder.Options);
    }
}

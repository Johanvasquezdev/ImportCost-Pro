using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace Persistence.Context;
public sealed class PostgresMigrationFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connection=Environment.GetEnvironmentVariable("IMPORTCOST_MIGRATION_CONNECTION");
        if(string.IsNullOrWhiteSpace(connection)) throw new InvalidOperationException("Set IMPORTCOST_MIGRATION_CONNECTION explicitly; no implicit DB target.");
        return new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(connection,
            pg=>pg.MigrationsHistoryTable("__EFMigrationsHistory_Postgres")).Options);
    }
}

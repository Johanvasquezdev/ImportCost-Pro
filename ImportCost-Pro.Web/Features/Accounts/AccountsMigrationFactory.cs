using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace ImportCost_Pro.Features.Accounts;
public sealed class AccountsMigrationFactory : IDesignTimeDbContextFactory<AccountsDbContext>
{
    public AccountsDbContext CreateDbContext(string[] args)
    {
        var connection=Environment.GetEnvironmentVariable("IMPORTCOST_MIGRATION_CONNECTION");
        if(string.IsNullOrWhiteSpace(connection)) throw new InvalidOperationException("Set IMPORTCOST_MIGRATION_CONNECTION explicitly; no implicit DB target.");
        return new AccountsDbContext(new DbContextOptionsBuilder<AccountsDbContext>().UseNpgsql(connection,
            pg=>pg.MigrationsHistoryTable("__EFMigrationsHistory_Accounts","accounts")).Options);
    }
}

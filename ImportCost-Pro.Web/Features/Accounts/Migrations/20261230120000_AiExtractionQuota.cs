using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace ImportCost_Pro.Features.Accounts.Migrations;
[DbContext(typeof(AccountsDbContext))]
[Migration("20261230120000_AiExtractionQuota")]
public sealed class AiExtractionQuota : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)=>migrationBuilder.Sql("""
        CREATE TABLE accounts."AiExtractionQuota" ("Day" date NOT NULL,"Scope" varchar(36) NOT NULL,"Count" integer NOT NULL CHECK ("Count">0),PRIMARY KEY ("Day","Scope"));
        """);
    protected override void Down(MigrationBuilder migrationBuilder)=>migrationBuilder.Sql("""DROP TABLE accounts."AiExtractionQuota";""");
}

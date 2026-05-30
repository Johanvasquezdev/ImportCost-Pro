using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddActiveUniquenessConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Monedas_EsMonedaLocal",
                table: "Monedas",
                column: "EsMonedaLocal",
                unique: true,
                filter: "[EsMonedaLocal] = 1 AND [Activo] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracionesImpuestos_Activo",
                table: "ConfiguracionesImpuestos",
                column: "Activo",
                unique: true,
                filter: "[Activo] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Monedas_EsMonedaLocal",
                table: "Monedas");

            migrationBuilder.DropIndex(
                name: "IX_ConfiguracionesImpuestos_Activo",
                table: "ConfiguracionesImpuestos");
        }
    }
}

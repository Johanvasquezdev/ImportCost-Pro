using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLandedCostSnapshotsAndPrecision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Tasa",
                table: "TasasCambio",
                type: "decimal(18,6)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeArancelAplicado",
                table: "LandedCostDetalles",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeITBISAplicado",
                table: "LandedCostDetalles",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeImpuestoSelectivoAplicado",
                table: "LandedCostDetalles",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeTasaServicioAduanalAplicado",
                table: "LandedCostDetalles",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeArancelDefectoAplicado",
                table: "LandedCostResultados",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeITBISAplicado",
                table: "LandedCostResultados",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeTasaServicioAduanalAplicado",
                table: "LandedCostResultados",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TasaCambioOrdenUsada",
                table: "LandedCostResultados",
                type: "decimal(18,6)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PorcentajeArancelAplicado",
                table: "LandedCostDetalles");

            migrationBuilder.DropColumn(
                name: "PorcentajeITBISAplicado",
                table: "LandedCostDetalles");

            migrationBuilder.DropColumn(
                name: "PorcentajeImpuestoSelectivoAplicado",
                table: "LandedCostDetalles");

            migrationBuilder.DropColumn(
                name: "PorcentajeTasaServicioAduanalAplicado",
                table: "LandedCostDetalles");

            migrationBuilder.DropColumn(
                name: "PorcentajeArancelDefectoAplicado",
                table: "LandedCostResultados");

            migrationBuilder.DropColumn(
                name: "PorcentajeITBISAplicado",
                table: "LandedCostResultados");

            migrationBuilder.DropColumn(
                name: "PorcentajeTasaServicioAduanalAplicado",
                table: "LandedCostResultados");

            migrationBuilder.DropColumn(
                name: "TasaCambioOrdenUsada",
                table: "LandedCostResultados");

            migrationBuilder.AlterColumn<decimal>(
                name: "Tasa",
                table: "TasasCambio",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,6)");
        }
    }
}

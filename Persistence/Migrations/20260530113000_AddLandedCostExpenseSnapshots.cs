using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLandedCostExpenseSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LandedCostGastosDetalles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LandedCostResultadoId = table.Column<int>(type: "int", nullable: false),
                    GastoImportacionId = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    MonedaId = table.Column<int>(type: "int", nullable: false),
                    MontoOriginal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    MetodoDistribucion = table.Column<int>(type: "int", nullable: false),
                    TasaCambioUsada = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    MontoLocal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LandedCostGastosDetalles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LandedCostGastosDetalles_LandedCostResultados_LandedCostResultadoId",
                        column: x => x.LandedCostResultadoId,
                        principalTable: "LandedCostResultados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LandedCostGastosDetalles_Monedas_MonedaId",
                        column: x => x.MonedaId,
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostGastosDetalles_LandedCostResultadoId",
                table: "LandedCostGastosDetalles",
                column: "LandedCostResultadoId");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostGastosDetalles_MonedaId",
                table: "LandedCostGastosDetalles",
                column: "MonedaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LandedCostGastosDetalles");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class WorkspaceIsolation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesProducto_OrdenesImportacion_OrdenImportacionId",
                table: "DetallesProducto");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesProducto_Productos_ProductoId",
                table: "DetallesProducto");

            migrationBuilder.DropForeignKey(
                name: "FK_GastosImportacion_Monedas_MonedaId",
                table: "GastosImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_GastosImportacion_OrdenesImportacion_OrdenImportacionId",
                table: "GastosImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_Importadores_Paises_PaisId",
                table: "Importadores");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostDetalles_LandedCostResultados_LandedCostResultado~",
                table: "LandedCostDetalles");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostDetalles_Productos_ProductoId",
                table: "LandedCostDetalles");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostGastosDetalles_LandedCostResultados_LandedCostRes~",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostGastosDetalles_Monedas_MonedaId",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostResultados_Monedas_MonedaLocalId",
                table: "LandedCostResultados");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostResultados_OrdenesImportacion_OrdenImportacionId",
                table: "LandedCostResultados");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesImportacion_Importadores_ImportadorId",
                table: "OrdenesImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesImportacion_Monedas_MonedaId",
                table: "OrdenesImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesImportacion_Paises_PaisOrigenId",
                table: "OrdenesImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesImportacion_Proveedores_ProveedorId",
                table: "OrdenesImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_Productos_CategoriasArancelarias_CategoriaArancelariaId",
                table: "Productos");

            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Paises_PaisId",
                table: "Productos");

            migrationBuilder.DropForeignKey(
                name: "FK_Proveedores_Monedas_MonedaId",
                table: "Proveedores");

            migrationBuilder.DropForeignKey(
                name: "FK_Proveedores_Paises_PaisId",
                table: "Proveedores");

            migrationBuilder.DropForeignKey(
                name: "FK_TasasCambio_Monedas_MonedaDestinoId",
                table: "TasasCambio");

            migrationBuilder.DropForeignKey(
                name: "FK_TasasCambio_Monedas_MonedaOrigenId",
                table: "TasasCambio");

            migrationBuilder.DropIndex(
                name: "IX_TasasCambio_MonedaDestinoId",
                table: "TasasCambio");

            migrationBuilder.DropIndex(
                name: "IX_TasasCambio_MonedaOrigenId_MonedaDestinoId_FechaVigencia",
                table: "TasasCambio");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_MonedaId",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_PaisId",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_Productos_CategoriaArancelariaId",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_Codigo",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_PaisId",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Paises_CodigoISO",
                table: "Paises");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesImportacion_ImportadorId",
                table: "OrdenesImportacion");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesImportacion_MonedaId",
                table: "OrdenesImportacion");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesImportacion_NumeroOrden",
                table: "OrdenesImportacion");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesImportacion_PaisOrigenId",
                table: "OrdenesImportacion");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesImportacion_ProveedorId",
                table: "OrdenesImportacion");

            migrationBuilder.DropIndex(
                name: "IX_Monedas_CodigoISO",
                table: "Monedas");

            migrationBuilder.DropIndex(
                name: "IX_Monedas_EsMonedaLocal",
                table: "Monedas");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostResultados_MonedaLocalId",
                table: "LandedCostResultados");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostResultados_OrdenImportacionId",
                table: "LandedCostResultados");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostGastosDetalles_LandedCostResultadoId",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostGastosDetalles_MonedaId",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostDetalles_LandedCostResultadoId",
                table: "LandedCostDetalles");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostDetalles_ProductoId",
                table: "LandedCostDetalles");

            migrationBuilder.DropIndex(
                name: "IX_Importadores_PaisId",
                table: "Importadores");

            migrationBuilder.DropIndex(
                name: "IX_Importadores_RNC",
                table: "Importadores");

            migrationBuilder.DropIndex(
                name: "IX_GastosImportacion_MonedaId",
                table: "GastosImportacion");

            migrationBuilder.DropIndex(
                name: "IX_GastosImportacion_OrdenImportacionId",
                table: "GastosImportacion");

            migrationBuilder.DropIndex(
                name: "IX_DetallesProducto_OrdenImportacionId_ProductoId",
                table: "DetallesProducto");

            migrationBuilder.DropIndex(
                name: "IX_DetallesProducto_ProductoId",
                table: "DetallesProducto");

            migrationBuilder.DropIndex(
                name: "IX_ConfiguracionesImpuestos_Activo",
                table: "ConfiguracionesImpuestos");

            migrationBuilder.DropIndex(
                name: "IX_CategoriasArancelarias_Codigo",
                table: "CategoriasArancelarias");

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "TasasCambio",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "Proveedores",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "Productos",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "Paises",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "OrdenesImportacion",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "Monedas",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "LandedCostResultados",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "LandedCostGastosDetalles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "LandedCostDetalles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "Importadores",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "GastosImportacion",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "DetallesProducto",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "ConfiguracionesImpuestos",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "CategoriasArancelarias",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddUniqueConstraint(
                name: "AK_TasasCambio_WorkspaceId_Id",
                table: "TasasCambio",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Proveedores_WorkspaceId_Id",
                table: "Proveedores",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Productos_WorkspaceId_Id",
                table: "Productos",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Paises_WorkspaceId_Id",
                table: "Paises",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_OrdenesImportacion_WorkspaceId_Id",
                table: "OrdenesImportacion",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Monedas_WorkspaceId_Id",
                table: "Monedas",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_LandedCostResultados_WorkspaceId_Id",
                table: "LandedCostResultados",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_LandedCostGastosDetalles_WorkspaceId_Id",
                table: "LandedCostGastosDetalles",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_LandedCostDetalles_WorkspaceId_Id",
                table: "LandedCostDetalles",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Importadores_WorkspaceId_Id",
                table: "Importadores",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_GastosImportacion_WorkspaceId_Id",
                table: "GastosImportacion",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_DetallesProducto_WorkspaceId_Id",
                table: "DetallesProducto",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ConfiguracionesImpuestos_WorkspaceId_Id",
                table: "ConfiguracionesImpuestos",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_CategoriasArancelarias_WorkspaceId_Id",
                table: "CategoriasArancelarias",
                columns: new[] { "WorkspaceId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_TasasCambio_WorkspaceId_MonedaDestinoId",
                table: "TasasCambio",
                columns: new[] { "WorkspaceId", "MonedaDestinoId" });

            migrationBuilder.CreateIndex(
                name: "IX_TasasCambio_WorkspaceId_MonedaOrigenId_MonedaDestinoId_Fech~",
                table: "TasasCambio",
                columns: new[] { "WorkspaceId", "MonedaOrigenId", "MonedaDestinoId", "FechaVigencia" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_WorkspaceId_MonedaId",
                table: "Proveedores",
                columns: new[] { "WorkspaceId", "MonedaId" });

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_WorkspaceId_PaisId",
                table: "Proveedores",
                columns: new[] { "WorkspaceId", "PaisId" });

            migrationBuilder.CreateIndex(
                name: "IX_Productos_WorkspaceId_CategoriaArancelariaId",
                table: "Productos",
                columns: new[] { "WorkspaceId", "CategoriaArancelariaId" });

            migrationBuilder.CreateIndex(
                name: "IX_Productos_WorkspaceId_Codigo",
                table: "Productos",
                columns: new[] { "WorkspaceId", "Codigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_WorkspaceId_PaisId",
                table: "Productos",
                columns: new[] { "WorkspaceId", "PaisId" });

            migrationBuilder.CreateIndex(
                name: "IX_Paises_WorkspaceId_CodigoISO",
                table: "Paises",
                columns: new[] { "WorkspaceId", "CodigoISO" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_WorkspaceId_ImportadorId",
                table: "OrdenesImportacion",
                columns: new[] { "WorkspaceId", "ImportadorId" });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_WorkspaceId_MonedaId",
                table: "OrdenesImportacion",
                columns: new[] { "WorkspaceId", "MonedaId" });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_WorkspaceId_NumeroOrden",
                table: "OrdenesImportacion",
                columns: new[] { "WorkspaceId", "NumeroOrden" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_WorkspaceId_PaisOrigenId",
                table: "OrdenesImportacion",
                columns: new[] { "WorkspaceId", "PaisOrigenId" });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_WorkspaceId_ProveedorId",
                table: "OrdenesImportacion",
                columns: new[] { "WorkspaceId", "ProveedorId" });

            migrationBuilder.CreateIndex(
                name: "IX_Monedas_WorkspaceId_CodigoISO",
                table: "Monedas",
                columns: new[] { "WorkspaceId", "CodigoISO" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Monedas_WorkspaceId_EsMonedaLocal",
                table: "Monedas",
                columns: new[] { "WorkspaceId", "EsMonedaLocal" },
                unique: true,
                filter: "\"EsMonedaLocal\" = true AND \"Activo\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostResultados_WorkspaceId_MonedaLocalId",
                table: "LandedCostResultados",
                columns: new[] { "WorkspaceId", "MonedaLocalId" });

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostResultados_WorkspaceId_OrdenImportacionId",
                table: "LandedCostResultados",
                columns: new[] { "WorkspaceId", "OrdenImportacionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostGastosDetalles_WorkspaceId_GastoImportacionId",
                table: "LandedCostGastosDetalles",
                columns: new[] { "WorkspaceId", "GastoImportacionId" });

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostGastosDetalles_WorkspaceId_LandedCostResultadoId",
                table: "LandedCostGastosDetalles",
                columns: new[] { "WorkspaceId", "LandedCostResultadoId" });

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostGastosDetalles_WorkspaceId_MonedaId",
                table: "LandedCostGastosDetalles",
                columns: new[] { "WorkspaceId", "MonedaId" });

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostDetalles_WorkspaceId_LandedCostResultadoId",
                table: "LandedCostDetalles",
                columns: new[] { "WorkspaceId", "LandedCostResultadoId" });

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostDetalles_WorkspaceId_ProductoId",
                table: "LandedCostDetalles",
                columns: new[] { "WorkspaceId", "ProductoId" });

            migrationBuilder.CreateIndex(
                name: "IX_Importadores_WorkspaceId_PaisId",
                table: "Importadores",
                columns: new[] { "WorkspaceId", "PaisId" });

            migrationBuilder.CreateIndex(
                name: "IX_Importadores_WorkspaceId_RNC",
                table: "Importadores",
                columns: new[] { "WorkspaceId", "RNC" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GastosImportacion_WorkspaceId_MonedaId",
                table: "GastosImportacion",
                columns: new[] { "WorkspaceId", "MonedaId" });

            migrationBuilder.CreateIndex(
                name: "IX_GastosImportacion_WorkspaceId_OrdenImportacionId",
                table: "GastosImportacion",
                columns: new[] { "WorkspaceId", "OrdenImportacionId" });

            migrationBuilder.CreateIndex(
                name: "IX_DetallesProducto_WorkspaceId_OrdenImportacionId_ProductoId",
                table: "DetallesProducto",
                columns: new[] { "WorkspaceId", "OrdenImportacionId", "ProductoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DetallesProducto_WorkspaceId_ProductoId",
                table: "DetallesProducto",
                columns: new[] { "WorkspaceId", "ProductoId" });

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracionesImpuestos_WorkspaceId_Activo",
                table: "ConfiguracionesImpuestos",
                columns: new[] { "WorkspaceId", "Activo" },
                unique: true,
                filter: "\"Activo\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriasArancelarias_WorkspaceId_Codigo",
                table: "CategoriasArancelarias",
                columns: new[] { "WorkspaceId", "Codigo" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesProducto_OrdenesImportacion_WorkspaceId_OrdenImport~",
                table: "DetallesProducto",
                columns: new[] { "WorkspaceId", "OrdenImportacionId" },
                principalTable: "OrdenesImportacion",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesProducto_Productos_WorkspaceId_ProductoId",
                table: "DetallesProducto",
                columns: new[] { "WorkspaceId", "ProductoId" },
                principalTable: "Productos",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GastosImportacion_Monedas_WorkspaceId_MonedaId",
                table: "GastosImportacion",
                columns: new[] { "WorkspaceId", "MonedaId" },
                principalTable: "Monedas",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GastosImportacion_OrdenesImportacion_WorkspaceId_OrdenImpor~",
                table: "GastosImportacion",
                columns: new[] { "WorkspaceId", "OrdenImportacionId" },
                principalTable: "OrdenesImportacion",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Importadores_Paises_WorkspaceId_PaisId",
                table: "Importadores",
                columns: new[] { "WorkspaceId", "PaisId" },
                principalTable: "Paises",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostDetalles_LandedCostResultados_WorkspaceId_LandedC~",
                table: "LandedCostDetalles",
                columns: new[] { "WorkspaceId", "LandedCostResultadoId" },
                principalTable: "LandedCostResultados",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostDetalles_Productos_WorkspaceId_ProductoId",
                table: "LandedCostDetalles",
                columns: new[] { "WorkspaceId", "ProductoId" },
                principalTable: "Productos",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostGastosDetalles_GastosImportacion_WorkspaceId_Gast~",
                table: "LandedCostGastosDetalles",
                columns: new[] { "WorkspaceId", "GastoImportacionId" },
                principalTable: "GastosImportacion",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostGastosDetalles_LandedCostResultados_WorkspaceId_L~",
                table: "LandedCostGastosDetalles",
                columns: new[] { "WorkspaceId", "LandedCostResultadoId" },
                principalTable: "LandedCostResultados",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostGastosDetalles_Monedas_WorkspaceId_MonedaId",
                table: "LandedCostGastosDetalles",
                columns: new[] { "WorkspaceId", "MonedaId" },
                principalTable: "Monedas",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostResultados_Monedas_WorkspaceId_MonedaLocalId",
                table: "LandedCostResultados",
                columns: new[] { "WorkspaceId", "MonedaLocalId" },
                principalTable: "Monedas",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostResultados_OrdenesImportacion_WorkspaceId_OrdenIm~",
                table: "LandedCostResultados",
                columns: new[] { "WorkspaceId", "OrdenImportacionId" },
                principalTable: "OrdenesImportacion",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesImportacion_Importadores_WorkspaceId_ImportadorId",
                table: "OrdenesImportacion",
                columns: new[] { "WorkspaceId", "ImportadorId" },
                principalTable: "Importadores",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesImportacion_Monedas_WorkspaceId_MonedaId",
                table: "OrdenesImportacion",
                columns: new[] { "WorkspaceId", "MonedaId" },
                principalTable: "Monedas",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesImportacion_Paises_WorkspaceId_PaisOrigenId",
                table: "OrdenesImportacion",
                columns: new[] { "WorkspaceId", "PaisOrigenId" },
                principalTable: "Paises",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesImportacion_Proveedores_WorkspaceId_ProveedorId",
                table: "OrdenesImportacion",
                columns: new[] { "WorkspaceId", "ProveedorId" },
                principalTable: "Proveedores",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_CategoriasArancelarias_WorkspaceId_CategoriaAranc~",
                table: "Productos",
                columns: new[] { "WorkspaceId", "CategoriaArancelariaId" },
                principalTable: "CategoriasArancelarias",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Paises_WorkspaceId_PaisId",
                table: "Productos",
                columns: new[] { "WorkspaceId", "PaisId" },
                principalTable: "Paises",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Proveedores_Monedas_WorkspaceId_MonedaId",
                table: "Proveedores",
                columns: new[] { "WorkspaceId", "MonedaId" },
                principalTable: "Monedas",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Proveedores_Paises_WorkspaceId_PaisId",
                table: "Proveedores",
                columns: new[] { "WorkspaceId", "PaisId" },
                principalTable: "Paises",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TasasCambio_Monedas_WorkspaceId_MonedaDestinoId",
                table: "TasasCambio",
                columns: new[] { "WorkspaceId", "MonedaDestinoId" },
                principalTable: "Monedas",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TasasCambio_Monedas_WorkspaceId_MonedaOrigenId",
                table: "TasasCambio",
                columns: new[] { "WorkspaceId", "MonedaOrigenId" },
                principalTable: "Monedas",
                principalColumns: new[] { "WorkspaceId", "Id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesProducto_OrdenesImportacion_WorkspaceId_OrdenImport~",
                table: "DetallesProducto");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesProducto_Productos_WorkspaceId_ProductoId",
                table: "DetallesProducto");

            migrationBuilder.DropForeignKey(
                name: "FK_GastosImportacion_Monedas_WorkspaceId_MonedaId",
                table: "GastosImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_GastosImportacion_OrdenesImportacion_WorkspaceId_OrdenImpor~",
                table: "GastosImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_Importadores_Paises_WorkspaceId_PaisId",
                table: "Importadores");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostDetalles_LandedCostResultados_WorkspaceId_LandedC~",
                table: "LandedCostDetalles");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostDetalles_Productos_WorkspaceId_ProductoId",
                table: "LandedCostDetalles");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostGastosDetalles_GastosImportacion_WorkspaceId_Gast~",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostGastosDetalles_LandedCostResultados_WorkspaceId_L~",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostGastosDetalles_Monedas_WorkspaceId_MonedaId",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostResultados_Monedas_WorkspaceId_MonedaLocalId",
                table: "LandedCostResultados");

            migrationBuilder.DropForeignKey(
                name: "FK_LandedCostResultados_OrdenesImportacion_WorkspaceId_OrdenIm~",
                table: "LandedCostResultados");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesImportacion_Importadores_WorkspaceId_ImportadorId",
                table: "OrdenesImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesImportacion_Monedas_WorkspaceId_MonedaId",
                table: "OrdenesImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesImportacion_Paises_WorkspaceId_PaisOrigenId",
                table: "OrdenesImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesImportacion_Proveedores_WorkspaceId_ProveedorId",
                table: "OrdenesImportacion");

            migrationBuilder.DropForeignKey(
                name: "FK_Productos_CategoriasArancelarias_WorkspaceId_CategoriaAranc~",
                table: "Productos");

            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Paises_WorkspaceId_PaisId",
                table: "Productos");

            migrationBuilder.DropForeignKey(
                name: "FK_Proveedores_Monedas_WorkspaceId_MonedaId",
                table: "Proveedores");

            migrationBuilder.DropForeignKey(
                name: "FK_Proveedores_Paises_WorkspaceId_PaisId",
                table: "Proveedores");

            migrationBuilder.DropForeignKey(
                name: "FK_TasasCambio_Monedas_WorkspaceId_MonedaDestinoId",
                table: "TasasCambio");

            migrationBuilder.DropForeignKey(
                name: "FK_TasasCambio_Monedas_WorkspaceId_MonedaOrigenId",
                table: "TasasCambio");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_TasasCambio_WorkspaceId_Id",
                table: "TasasCambio");

            migrationBuilder.DropIndex(
                name: "IX_TasasCambio_WorkspaceId_MonedaDestinoId",
                table: "TasasCambio");

            migrationBuilder.DropIndex(
                name: "IX_TasasCambio_WorkspaceId_MonedaOrigenId_MonedaDestinoId_Fech~",
                table: "TasasCambio");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Proveedores_WorkspaceId_Id",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_WorkspaceId_MonedaId",
                table: "Proveedores");

            migrationBuilder.DropIndex(
                name: "IX_Proveedores_WorkspaceId_PaisId",
                table: "Proveedores");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Productos_WorkspaceId_Id",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_WorkspaceId_CategoriaArancelariaId",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_WorkspaceId_Codigo",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_WorkspaceId_PaisId",
                table: "Productos");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Paises_WorkspaceId_Id",
                table: "Paises");

            migrationBuilder.DropIndex(
                name: "IX_Paises_WorkspaceId_CodigoISO",
                table: "Paises");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_OrdenesImportacion_WorkspaceId_Id",
                table: "OrdenesImportacion");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesImportacion_WorkspaceId_ImportadorId",
                table: "OrdenesImportacion");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesImportacion_WorkspaceId_MonedaId",
                table: "OrdenesImportacion");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesImportacion_WorkspaceId_NumeroOrden",
                table: "OrdenesImportacion");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesImportacion_WorkspaceId_PaisOrigenId",
                table: "OrdenesImportacion");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesImportacion_WorkspaceId_ProveedorId",
                table: "OrdenesImportacion");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Monedas_WorkspaceId_Id",
                table: "Monedas");

            migrationBuilder.DropIndex(
                name: "IX_Monedas_WorkspaceId_CodigoISO",
                table: "Monedas");

            migrationBuilder.DropIndex(
                name: "IX_Monedas_WorkspaceId_EsMonedaLocal",
                table: "Monedas");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_LandedCostResultados_WorkspaceId_Id",
                table: "LandedCostResultados");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostResultados_WorkspaceId_MonedaLocalId",
                table: "LandedCostResultados");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostResultados_WorkspaceId_OrdenImportacionId",
                table: "LandedCostResultados");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_LandedCostGastosDetalles_WorkspaceId_Id",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostGastosDetalles_WorkspaceId_GastoImportacionId",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostGastosDetalles_WorkspaceId_LandedCostResultadoId",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostGastosDetalles_WorkspaceId_MonedaId",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_LandedCostDetalles_WorkspaceId_Id",
                table: "LandedCostDetalles");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostDetalles_WorkspaceId_LandedCostResultadoId",
                table: "LandedCostDetalles");

            migrationBuilder.DropIndex(
                name: "IX_LandedCostDetalles_WorkspaceId_ProductoId",
                table: "LandedCostDetalles");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Importadores_WorkspaceId_Id",
                table: "Importadores");

            migrationBuilder.DropIndex(
                name: "IX_Importadores_WorkspaceId_PaisId",
                table: "Importadores");

            migrationBuilder.DropIndex(
                name: "IX_Importadores_WorkspaceId_RNC",
                table: "Importadores");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_GastosImportacion_WorkspaceId_Id",
                table: "GastosImportacion");

            migrationBuilder.DropIndex(
                name: "IX_GastosImportacion_WorkspaceId_MonedaId",
                table: "GastosImportacion");

            migrationBuilder.DropIndex(
                name: "IX_GastosImportacion_WorkspaceId_OrdenImportacionId",
                table: "GastosImportacion");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_DetallesProducto_WorkspaceId_Id",
                table: "DetallesProducto");

            migrationBuilder.DropIndex(
                name: "IX_DetallesProducto_WorkspaceId_OrdenImportacionId_ProductoId",
                table: "DetallesProducto");

            migrationBuilder.DropIndex(
                name: "IX_DetallesProducto_WorkspaceId_ProductoId",
                table: "DetallesProducto");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ConfiguracionesImpuestos_WorkspaceId_Id",
                table: "ConfiguracionesImpuestos");

            migrationBuilder.DropIndex(
                name: "IX_ConfiguracionesImpuestos_WorkspaceId_Activo",
                table: "ConfiguracionesImpuestos");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_CategoriasArancelarias_WorkspaceId_Id",
                table: "CategoriasArancelarias");

            migrationBuilder.DropIndex(
                name: "IX_CategoriasArancelarias_WorkspaceId_Codigo",
                table: "CategoriasArancelarias");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "TasasCambio");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "Paises");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "OrdenesImportacion");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "Monedas");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "LandedCostResultados");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "LandedCostGastosDetalles");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "LandedCostDetalles");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "Importadores");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "GastosImportacion");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "DetallesProducto");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "ConfiguracionesImpuestos");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "CategoriasArancelarias");

            migrationBuilder.CreateIndex(
                name: "IX_TasasCambio_MonedaDestinoId",
                table: "TasasCambio",
                column: "MonedaDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_TasasCambio_MonedaOrigenId_MonedaDestinoId_FechaVigencia",
                table: "TasasCambio",
                columns: new[] { "MonedaOrigenId", "MonedaDestinoId", "FechaVigencia" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_MonedaId",
                table: "Proveedores",
                column: "MonedaId");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_PaisId",
                table: "Proveedores",
                column: "PaisId");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_CategoriaArancelariaId",
                table: "Productos",
                column: "CategoriaArancelariaId");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_Codigo",
                table: "Productos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_PaisId",
                table: "Productos",
                column: "PaisId");

            migrationBuilder.CreateIndex(
                name: "IX_Paises_CodigoISO",
                table: "Paises",
                column: "CodigoISO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_ImportadorId",
                table: "OrdenesImportacion",
                column: "ImportadorId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_MonedaId",
                table: "OrdenesImportacion",
                column: "MonedaId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_NumeroOrden",
                table: "OrdenesImportacion",
                column: "NumeroOrden",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_PaisOrigenId",
                table: "OrdenesImportacion",
                column: "PaisOrigenId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_ProveedorId",
                table: "OrdenesImportacion",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_Monedas_CodigoISO",
                table: "Monedas",
                column: "CodigoISO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Monedas_EsMonedaLocal",
                table: "Monedas",
                column: "EsMonedaLocal",
                unique: true,
                filter: "\"EsMonedaLocal\" = true AND \"Activo\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostResultados_MonedaLocalId",
                table: "LandedCostResultados",
                column: "MonedaLocalId");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostResultados_OrdenImportacionId",
                table: "LandedCostResultados",
                column: "OrdenImportacionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostGastosDetalles_LandedCostResultadoId",
                table: "LandedCostGastosDetalles",
                column: "LandedCostResultadoId");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostGastosDetalles_MonedaId",
                table: "LandedCostGastosDetalles",
                column: "MonedaId");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostDetalles_LandedCostResultadoId",
                table: "LandedCostDetalles",
                column: "LandedCostResultadoId");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostDetalles_ProductoId",
                table: "LandedCostDetalles",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_Importadores_PaisId",
                table: "Importadores",
                column: "PaisId");

            migrationBuilder.CreateIndex(
                name: "IX_Importadores_RNC",
                table: "Importadores",
                column: "RNC",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GastosImportacion_MonedaId",
                table: "GastosImportacion",
                column: "MonedaId");

            migrationBuilder.CreateIndex(
                name: "IX_GastosImportacion_OrdenImportacionId",
                table: "GastosImportacion",
                column: "OrdenImportacionId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesProducto_OrdenImportacionId_ProductoId",
                table: "DetallesProducto",
                columns: new[] { "OrdenImportacionId", "ProductoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DetallesProducto_ProductoId",
                table: "DetallesProducto",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracionesImpuestos_Activo",
                table: "ConfiguracionesImpuestos",
                column: "Activo",
                unique: true,
                filter: "\"Activo\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriasArancelarias_Codigo",
                table: "CategoriasArancelarias",
                column: "Codigo",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesProducto_OrdenesImportacion_OrdenImportacionId",
                table: "DetallesProducto",
                column: "OrdenImportacionId",
                principalTable: "OrdenesImportacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesProducto_Productos_ProductoId",
                table: "DetallesProducto",
                column: "ProductoId",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GastosImportacion_Monedas_MonedaId",
                table: "GastosImportacion",
                column: "MonedaId",
                principalTable: "Monedas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GastosImportacion_OrdenesImportacion_OrdenImportacionId",
                table: "GastosImportacion",
                column: "OrdenImportacionId",
                principalTable: "OrdenesImportacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Importadores_Paises_PaisId",
                table: "Importadores",
                column: "PaisId",
                principalTable: "Paises",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostDetalles_LandedCostResultados_LandedCostResultado~",
                table: "LandedCostDetalles",
                column: "LandedCostResultadoId",
                principalTable: "LandedCostResultados",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostDetalles_Productos_ProductoId",
                table: "LandedCostDetalles",
                column: "ProductoId",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostGastosDetalles_LandedCostResultados_LandedCostRes~",
                table: "LandedCostGastosDetalles",
                column: "LandedCostResultadoId",
                principalTable: "LandedCostResultados",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostGastosDetalles_Monedas_MonedaId",
                table: "LandedCostGastosDetalles",
                column: "MonedaId",
                principalTable: "Monedas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostResultados_Monedas_MonedaLocalId",
                table: "LandedCostResultados",
                column: "MonedaLocalId",
                principalTable: "Monedas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LandedCostResultados_OrdenesImportacion_OrdenImportacionId",
                table: "LandedCostResultados",
                column: "OrdenImportacionId",
                principalTable: "OrdenesImportacion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesImportacion_Importadores_ImportadorId",
                table: "OrdenesImportacion",
                column: "ImportadorId",
                principalTable: "Importadores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesImportacion_Monedas_MonedaId",
                table: "OrdenesImportacion",
                column: "MonedaId",
                principalTable: "Monedas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesImportacion_Paises_PaisOrigenId",
                table: "OrdenesImportacion",
                column: "PaisOrigenId",
                principalTable: "Paises",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesImportacion_Proveedores_ProveedorId",
                table: "OrdenesImportacion",
                column: "ProveedorId",
                principalTable: "Proveedores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_CategoriasArancelarias_CategoriaArancelariaId",
                table: "Productos",
                column: "CategoriaArancelariaId",
                principalTable: "CategoriasArancelarias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Paises_PaisId",
                table: "Productos",
                column: "PaisId",
                principalTable: "Paises",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Proveedores_Monedas_MonedaId",
                table: "Proveedores",
                column: "MonedaId",
                principalTable: "Monedas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Proveedores_Paises_PaisId",
                table: "Proveedores",
                column: "PaisId",
                principalTable: "Paises",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TasasCambio_Monedas_MonedaDestinoId",
                table: "TasasCambio",
                column: "MonedaDestinoId",
                principalTable: "Monedas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TasasCambio_Monedas_MonedaOrigenId",
                table: "TasasCambio",
                column: "MonedaOrigenId",
                principalTable: "Monedas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class createMysql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ImportCostProMysql");

            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CategoriasArancelarias",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Codigo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PorcentajeArancel = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AplicaITBIS = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    PorcentajeITBIS = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AplicaImpuestoSelectivo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    PorcentajeImpuestoSelectivo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriasArancelarias", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ConfiguracionesImpuestos",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PorcentajeTasaServicioAduanal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PorcentajeITBISDefecto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PorcentajeArancelDefecto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UltimaActualizacion = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracionesImpuestos", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Monedas",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CodigoISO = table.Column<string>(type: "char(3)", fixedLength: true, maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Simbolo = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EsMonedaLocal = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Monedas", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Paises",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CodigoISO = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paises", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TasasCambio",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    MonedaOrigenId = table.Column<int>(type: "int", nullable: false),
                    MonedaDestinoId = table.Column<int>(type: "int", nullable: false),
                    Tasa = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    FechaVigencia = table.Column<DateTime>(type: "date", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TasasCambio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TasasCambio_Monedas_MonedaDestinoId",
                        column: x => x.MonedaDestinoId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TasasCambio_Monedas_MonedaOrigenId",
                        column: x => x.MonedaOrigenId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Importadores",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RNC = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PaisId = table.Column<int>(type: "int", nullable: false),
                    Telefono = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Direccion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Importadores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Importadores_Paises_PaisId",
                        column: x => x.PaisId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Paises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Productos",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Codigo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CategoriaArancelariaId = table.Column<int>(type: "int", nullable: false),
                    PaisId = table.Column<int>(type: "int", nullable: true),
                    UnidadMedida = table.Column<int>(type: "int", nullable: false),
                    Peso = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Largo = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Ancho = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Alto = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Productos_CategoriasArancelarias_CategoriaArancelariaId",
                        column: x => x.CategoriaArancelariaId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "CategoriasArancelarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Productos_Paises_PaisId",
                        column: x => x.PaisId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Paises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Proveedores",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PaisId = table.Column<int>(type: "int", nullable: false),
                    MonedaId = table.Column<int>(type: "int", nullable: false),
                    Contacto = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Telefono = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proveedores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Proveedores_Monedas_MonedaId",
                        column: x => x.MonedaId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Proveedores_Paises_PaisId",
                        column: x => x.PaisId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Paises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OrdenesImportacion",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NumeroOrden = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ImportadorId = table.Column<int>(type: "int", nullable: false),
                    ProveedorId = table.Column<int>(type: "int", nullable: false),
                    PaisOrigenId = table.Column<int>(type: "int", nullable: false),
                    MonedaId = table.Column<int>(type: "int", nullable: false),
                    FechaOrden = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ModalidadTransporte = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FOBTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    Observaciones = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TieneCalculoOficial = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    FechaModificacion = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesImportacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesImportacion_Importadores_ImportadorId",
                        column: x => x.ImportadorId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Importadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesImportacion_Monedas_MonedaId",
                        column: x => x.MonedaId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesImportacion_Paises_PaisOrigenId",
                        column: x => x.PaisOrigenId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Paises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesImportacion_Proveedores_ProveedorId",
                        column: x => x.ProveedorId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Proveedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DetallesProducto",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrdenImportacionId = table.Column<int>(type: "int", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrecioUnitarioFOB = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MargenDeseado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FOBSubtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesProducto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetallesProducto_OrdenesImportacion_OrdenImportacionId",
                        column: x => x.OrdenImportacionId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "OrdenesImportacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesProducto_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GastosImportacion",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrdenImportacionId = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    MonedaId = table.Column<int>(type: "int", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    MetodoDistribucion = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GastosImportacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GastosImportacion_Monedas_MonedaId",
                        column: x => x.MonedaId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GastosImportacion_OrdenesImportacion_OrdenImportacionId",
                        column: x => x.OrdenImportacionId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "OrdenesImportacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LandedCostResultados",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrdenImportacionId = table.Column<int>(type: "int", nullable: false),
                    MonedaLocalId = table.Column<int>(type: "int", nullable: false),
                    FOBTotalLocal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FleteTotalLocal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SeguroTotalLocal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ArancelTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImpuestoSelectivoTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TasaServicioAduanalTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ITBISTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GastosLocalesTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostoTotalImportacion = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TasaCambioOrdenUsada = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    PorcentajeTasaServicioAduanalAplicado = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    PorcentajeITBISAplicado = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    PorcentajeArancelDefectoAplicado = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    FechaCalculo = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LandedCostResultados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LandedCostResultados_Monedas_MonedaLocalId",
                        column: x => x.MonedaLocalId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LandedCostResultados_OrdenesImportacion_OrdenImportacionId",
                        column: x => x.OrdenImportacionId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "OrdenesImportacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LandedCostDetalles",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    LandedCostResultadoId = table.Column<int>(type: "int", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrecioUnitarioFOB = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FOBLocal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FleteAsignado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SeguroAsignado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CIF = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Arancel = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImpuestoSelectivo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TasaServicioAduanal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ITBIS = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GastosLocalesAsignados = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostoTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrecioSugerido = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MargenDeseado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PorcentajeArancelAplicado = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    PorcentajeITBISAplicado = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    PorcentajeImpuestoSelectivoAplicado = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    PorcentajeTasaServicioAduanalAplicado = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LandedCostDetalles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LandedCostDetalles_LandedCostResultados_LandedCostResultadoId",
                        column: x => x.LandedCostResultadoId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "LandedCostResultados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LandedCostDetalles_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LandedCostGastosDetalles",
                schema: "ImportCostProMysql",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    LandedCostResultadoId = table.Column<int>(type: "int", nullable: false),
                    GastoImportacionId = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    MonedaId = table.Column<int>(type: "int", nullable: false),
                    MontoOriginal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "date", nullable: false),
                    MetodoDistribucion = table.Column<int>(type: "int", nullable: false),
                    TasaCambioUsada = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    MontoLocal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LandedCostGastosDetalles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LandedCostGastosDetalles_LandedCostResultados_LandedCostResu~",
                        column: x => x.LandedCostResultadoId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "LandedCostResultados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LandedCostGastosDetalles_Monedas_MonedaId",
                        column: x => x.MonedaId,
                        principalSchema: "ImportCostProMysql",
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriasArancelarias_Codigo",
                schema: "ImportCostProMysql",
                table: "CategoriasArancelarias",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracionesImpuestos_Activo",
                schema: "ImportCostProMysql",
                table: "ConfiguracionesImpuestos",
                column: "Activo",
                unique: true,
                filter: "[Activo] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesProducto_OrdenImportacionId_ProductoId",
                schema: "ImportCostProMysql",
                table: "DetallesProducto",
                columns: new[] { "OrdenImportacionId", "ProductoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DetallesProducto_ProductoId",
                schema: "ImportCostProMysql",
                table: "DetallesProducto",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_GastosImportacion_MonedaId",
                schema: "ImportCostProMysql",
                table: "GastosImportacion",
                column: "MonedaId");

            migrationBuilder.CreateIndex(
                name: "IX_GastosImportacion_OrdenImportacionId",
                schema: "ImportCostProMysql",
                table: "GastosImportacion",
                column: "OrdenImportacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Importadores_PaisId",
                schema: "ImportCostProMysql",
                table: "Importadores",
                column: "PaisId");

            migrationBuilder.CreateIndex(
                name: "IX_Importadores_RNC",
                schema: "ImportCostProMysql",
                table: "Importadores",
                column: "RNC",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostDetalles_LandedCostResultadoId",
                schema: "ImportCostProMysql",
                table: "LandedCostDetalles",
                column: "LandedCostResultadoId");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostDetalles_ProductoId",
                schema: "ImportCostProMysql",
                table: "LandedCostDetalles",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostGastosDetalles_LandedCostResultadoId",
                schema: "ImportCostProMysql",
                table: "LandedCostGastosDetalles",
                column: "LandedCostResultadoId");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostGastosDetalles_MonedaId",
                schema: "ImportCostProMysql",
                table: "LandedCostGastosDetalles",
                column: "MonedaId");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostResultados_MonedaLocalId",
                schema: "ImportCostProMysql",
                table: "LandedCostResultados",
                column: "MonedaLocalId");

            migrationBuilder.CreateIndex(
                name: "IX_LandedCostResultados_OrdenImportacionId",
                schema: "ImportCostProMysql",
                table: "LandedCostResultados",
                column: "OrdenImportacionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Monedas_CodigoISO",
                schema: "ImportCostProMysql",
                table: "Monedas",
                column: "CodigoISO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Monedas_EsMonedaLocal",
                schema: "ImportCostProMysql",
                table: "Monedas",
                column: "EsMonedaLocal",
                unique: true,
                filter: "[EsMonedaLocal] = 1 AND [Activo] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_ImportadorId",
                schema: "ImportCostProMysql",
                table: "OrdenesImportacion",
                column: "ImportadorId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_MonedaId",
                schema: "ImportCostProMysql",
                table: "OrdenesImportacion",
                column: "MonedaId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_NumeroOrden",
                schema: "ImportCostProMysql",
                table: "OrdenesImportacion",
                column: "NumeroOrden",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_PaisOrigenId",
                schema: "ImportCostProMysql",
                table: "OrdenesImportacion",
                column: "PaisOrigenId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesImportacion_ProveedorId",
                schema: "ImportCostProMysql",
                table: "OrdenesImportacion",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_Paises_CodigoISO",
                schema: "ImportCostProMysql",
                table: "Paises",
                column: "CodigoISO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_CategoriaArancelariaId",
                schema: "ImportCostProMysql",
                table: "Productos",
                column: "CategoriaArancelariaId");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_Codigo",
                schema: "ImportCostProMysql",
                table: "Productos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_PaisId",
                schema: "ImportCostProMysql",
                table: "Productos",
                column: "PaisId");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_MonedaId",
                schema: "ImportCostProMysql",
                table: "Proveedores",
                column: "MonedaId");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedores_PaisId",
                schema: "ImportCostProMysql",
                table: "Proveedores",
                column: "PaisId");

            migrationBuilder.CreateIndex(
                name: "IX_TasasCambio_MonedaDestinoId",
                schema: "ImportCostProMysql",
                table: "TasasCambio",
                column: "MonedaDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_TasasCambio_MonedaOrigenId_MonedaDestinoId_FechaVigencia",
                schema: "ImportCostProMysql",
                table: "TasasCambio",
                columns: new[] { "MonedaOrigenId", "MonedaDestinoId", "FechaVigencia" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfiguracionesImpuestos",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "DetallesProducto",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "GastosImportacion",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "LandedCostDetalles",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "LandedCostGastosDetalles",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "TasasCambio",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "Productos",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "LandedCostResultados",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "CategoriasArancelarias",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "OrdenesImportacion",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "Importadores",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "Proveedores",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "Monedas",
                schema: "ImportCostProMysql");

            migrationBuilder.DropTable(
                name: "Paises",
                schema: "ImportCostProMysql");
        }
    }
}

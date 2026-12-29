using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ImportCost_Pro.Features.Accounts.Migrations
{
    /// <inheritdoc />
    public partial class PrivateQuoteThumbnails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SavedQuoteThumbnails",
                schema: "accounts",
                columns: table => new
                {
                    QuoteId = table.Column<Guid>(type: "uuid", nullable: false),
                    Png = table.Column<byte[]>(type: "bytea", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedQuoteThumbnails", x => x.QuoteId);
                    table.CheckConstraint("CK_QuoteThumbnail_Size", "octet_length(\"Png\") BETWEEN 1 AND 262144");
                    table.ForeignKey(
                        name: "FK_SavedQuoteThumbnails_SavedQuotes_QuoteId",
                        column: x => x.QuoteId,
                        principalSchema: "accounts",
                        principalTable: "SavedQuotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SavedQuoteThumbnails",
                schema: "accounts");
        }
    }
}

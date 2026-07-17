using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankIO.Tarifas.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TARIFA",
                columns: table => new
                {
                    IDTARIFA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDCONTACORRENTE = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DATAMOVIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VALOR = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TARIFA", x => x.IDTARIFA);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TARIFA_IDCONTACORRENTE",
                table: "TARIFA",
                column: "IDCONTACORRENTE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TARIFA");
        }
    }
}

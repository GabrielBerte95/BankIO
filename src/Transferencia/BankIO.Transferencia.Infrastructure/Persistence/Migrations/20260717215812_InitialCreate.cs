using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankIO.Transferencia.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IDEMPOTENCIA",
                columns: table => new
                {
                    CHAVE_IDEMPOTENCIA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    REQUISICAO = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RESULTADO = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IDEMPOTENCIA", x => x.CHAVE_IDEMPOTENCIA);
                });

            migrationBuilder.CreateTable(
                name: "TRANSFERENCIA",
                columns: table => new
                {
                    IDTRANSFERENCIA = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDCONTACORRENTE_ORIGEM = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDCONTACORRENTE_DESTINO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DATAMOVIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VALOR = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSFERENCIA", x => x.IDTRANSFERENCIA);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TRANSFERENCIA_IDCONTACORRENTE_DESTINO",
                table: "TRANSFERENCIA",
                column: "IDCONTACORRENTE_DESTINO");

            migrationBuilder.CreateIndex(
                name: "IX_TRANSFERENCIA_IDCONTACORRENTE_ORIGEM",
                table: "TRANSFERENCIA",
                column: "IDCONTACORRENTE_ORIGEM");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IDEMPOTENCIA");

            migrationBuilder.DropTable(
                name: "TRANSFERENCIA");
        }
    }
}

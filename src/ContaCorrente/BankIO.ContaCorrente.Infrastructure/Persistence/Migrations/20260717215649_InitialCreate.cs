using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankIO.ContaCorrente.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CONTACORRENTE",
                columns: table => new
                {
                    IDCONTACORRENTE = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NUMERO = table.Column<int>(type: "int", nullable: false),
                    NOME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ATIVO = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    SENHA = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SALT = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONTACORRENTE", x => x.IDCONTACORRENTE);
                    table.CheckConstraint("CK_CONTACORRENTE_ATIVO", "ATIVO IN (0, 1)");
                });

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
                name: "MOVIMENTO",
                columns: table => new
                {
                    IDMOVIMENTO = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IDCONTACORRENTE = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DATAMOVIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TIPOMOVIMENTO = table.Column<string>(type: "char(1)", nullable: false),
                    VALOR = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MOVIMENTO", x => x.IDMOVIMENTO);
                    table.CheckConstraint("CK_MOVIMENTO_TIPO", "TIPOMOVIMENTO IN ('C', 'D')");
                    table.ForeignKey(
                        name: "FK_MOVIMENTO_CONTACORRENTE_IDCONTACORRENTE",
                        column: x => x.IDCONTACORRENTE,
                        principalTable: "CONTACORRENTE",
                        principalColumn: "IDCONTACORRENTE",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CONTACORRENTE_NUMERO",
                table: "CONTACORRENTE",
                column: "NUMERO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MOVIMENTO_IDCONTACORRENTE",
                table: "MOVIMENTO",
                column: "IDCONTACORRENTE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IDEMPOTENCIA");

            migrationBuilder.DropTable(
                name: "MOVIMENTO");

            migrationBuilder.DropTable(
                name: "CONTACORRENTE");
        }
    }
}

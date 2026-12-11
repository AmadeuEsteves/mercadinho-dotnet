using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mercadinho.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionandoSessaoCaixa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SessaoCaixaId",
                table: "Vendas",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SessaoCaixaId",
                table: "LancamentosCaixa",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "SessoesCaixa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataAbertura = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ValorAbertura = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    DataFechamento = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ValorFechamento = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true),
                    ValorEsperado = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true),
                    Fechado = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessoesCaixa", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vendas_SessaoCaixaId",
                table: "Vendas",
                column: "SessaoCaixaId");

            migrationBuilder.CreateIndex(
                name: "IX_LancamentosCaixa_SessaoCaixaId",
                table: "LancamentosCaixa",
                column: "SessaoCaixaId");

            migrationBuilder.AddForeignKey(
                name: "FK_LancamentosCaixa_SessoesCaixa_SessaoCaixaId",
                table: "LancamentosCaixa",
                column: "SessaoCaixaId",
                principalTable: "SessoesCaixa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Vendas_SessoesCaixa_SessaoCaixaId",
                table: "Vendas",
                column: "SessaoCaixaId",
                principalTable: "SessoesCaixa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LancamentosCaixa_SessoesCaixa_SessaoCaixaId",
                table: "LancamentosCaixa");

            migrationBuilder.DropForeignKey(
                name: "FK_Vendas_SessoesCaixa_SessaoCaixaId",
                table: "Vendas");

            migrationBuilder.DropTable(
                name: "SessoesCaixa");

            migrationBuilder.DropIndex(
                name: "IX_Vendas_SessaoCaixaId",
                table: "Vendas");

            migrationBuilder.DropIndex(
                name: "IX_LancamentosCaixa_SessaoCaixaId",
                table: "LancamentosCaixa");

            migrationBuilder.DropColumn(
                name: "SessaoCaixaId",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "SessaoCaixaId",
                table: "LancamentosCaixa");
        }
    }
}

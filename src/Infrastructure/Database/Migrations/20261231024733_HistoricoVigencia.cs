using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class HistoricoVigencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "assinatura_historico",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Plano = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Desde = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_assinatura_historico", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "plano_historico",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Plano = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    MaxUploadMbMes = table.Column<int>(type: "integer", nullable: false),
                    MaxVideoMb = table.Column<int>(type: "integer", nullable: false),
                    MaxZipsRetidosMb = table.Column<int>(type: "integer", nullable: false),
                    MaxRetencaoDias = table.Column<int>(type: "integer", nullable: false),
                    ClassePrioridade = table.Column<int>(type: "integer", nullable: false),
                    Desde = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plano_historico", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_assinatura_historico_UserId_Desde",
                table: "assinatura_historico",
                columns: new[] { "UserId", "Desde" });

            migrationBuilder.CreateIndex(
                name: "IX_plano_historico_Plano_Desde",
                table: "plano_historico",
                columns: new[] { "Plano", "Desde" });

            migrationBuilder.Sql(
                """
                INSERT INTO assinatura_historico ("UserId", "Plano", "Desde")
                SELECT "UserId", "Plano", "CriadaEm"
                FROM assinaturas;
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO plano_historico (
                    "Plano", "MaxUploadMbMes", "MaxVideoMb", "MaxZipsRetidosMb",
                    "MaxRetencaoDias", "ClassePrioridade", "Desde")
                SELECT
                    "Nome", "MaxUploadMbMes", "MaxVideoMb", "MaxZipsRetidosMb",
                    "MaxRetencaoDias", "ClassePrioridade",
                    LEAST((SELECT MIN("CriadaEm") FROM assinaturas), now())
                FROM planos;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "assinatura_historico");

            migrationBuilder.DropTable(
                name: "plano_historico");
        }
    }
}

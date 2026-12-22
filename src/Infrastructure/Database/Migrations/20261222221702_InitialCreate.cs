using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "planos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_planos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "assinaturas",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlanoId = table.Column<Guid>(type: "uuid", nullable: false),
                    CriadaEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AtualizadaEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_assinaturas", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_assinaturas_planos_PlanoId",
                        column: x => x.PlanoId,
                        principalTable: "planos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "plano_versoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlanoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Numero = table.Column<int>(type: "integer", nullable: false),
                    MaxUploadMbMes = table.Column<int>(type: "integer", nullable: false),
                    MaxVideoMb = table.Column<int>(type: "integer", nullable: false),
                    MaxZipsRetidosMb = table.Column<int>(type: "integer", nullable: false),
                    MaxRetencaoDias = table.Column<int>(type: "integer", nullable: false),
                    ClassePrioridade = table.Column<int>(type: "integer", nullable: false),
                    CriadaEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plano_versoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_plano_versoes_planos_PlanoId",
                        column: x => x.PlanoId,
                        principalTable: "planos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "planos",
                columns: new[] { "Id", "Nome" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "minimo" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "padrao" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "maximo" }
                });

            migrationBuilder.InsertData(
                table: "plano_versoes",
                columns: new[] { "Id", "ClassePrioridade", "CriadaEm", "MaxRetencaoDias", "MaxUploadMbMes", "MaxVideoMb", "MaxZipsRetidosMb", "Numero", "PlanoId" },
                values: new object[,]
                {
                    { new Guid("a1111111-1111-1111-1111-111111111111"), 2, new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Utc), 7, 2048, 500, 1024, 1, new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("a2222222-2222-2222-2222-222222222222"), 1, new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Utc), 30, 20480, 1024, 10240, 1, new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("a3333333-3333-3333-3333-333333333333"), 0, new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Utc), 365, 1048576, 1024, 524288, 1, new Guid("33333333-3333-3333-3333-333333333333") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_assinaturas_PlanoId",
                table: "assinaturas",
                column: "PlanoId");

            migrationBuilder.CreateIndex(
                name: "IX_plano_versoes_PlanoId_Numero",
                table: "plano_versoes",
                columns: new[] { "PlanoId", "Numero" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_planos_Nome",
                table: "planos",
                column: "Nome",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "assinaturas");

            migrationBuilder.DropTable(
                name: "plano_versoes");

            migrationBuilder.DropTable(
                name: "planos");
        }
    }
}

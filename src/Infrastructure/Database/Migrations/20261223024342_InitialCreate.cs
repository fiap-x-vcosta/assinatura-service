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
                    Nome = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    MaxUploadMbMes = table.Column<int>(type: "integer", nullable: false),
                    MaxVideoMb = table.Column<int>(type: "integer", nullable: false),
                    MaxZipsRetidosMb = table.Column<int>(type: "integer", nullable: false),
                    MaxRetencaoDias = table.Column<int>(type: "integer", nullable: false),
                    ClassePrioridade = table.Column<int>(type: "integer", nullable: false)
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

            migrationBuilder.InsertData(
                table: "planos",
                columns: new[] { "Id", "ClassePrioridade", "MaxRetencaoDias", "MaxUploadMbMes", "MaxVideoMb", "MaxZipsRetidosMb", "Nome" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), 2, 7, 2048, 500, 1024, "minimo" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), 1, 30, 20480, 1024, 10240, "padrao" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), 0, 365, 1048576, 1024, 524288, "maximo" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_assinaturas_PlanoId",
                table: "assinaturas",
                column: "PlanoId");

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
                name: "planos");
        }
    }
}

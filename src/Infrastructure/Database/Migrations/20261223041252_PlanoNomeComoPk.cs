using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class PlanoNomeComoPk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_assinaturas_planos_PlanoId",
                table: "assinaturas");

            migrationBuilder.DropIndex(
                name: "IX_assinaturas_PlanoId",
                table: "assinaturas");

            migrationBuilder.AddColumn<string>(
                name: "Plano",
                table: "assinaturas",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE assinaturas AS a
                SET "Plano" = p."Nome"
                FROM planos AS p
                WHERE a."PlanoId" = p."Id";
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Plano",
                table: "assinaturas",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "PlanoId",
                table: "assinaturas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_planos",
                table: "planos");

            migrationBuilder.DropIndex(
                name: "IX_planos_Nome",
                table: "planos");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "planos");

            migrationBuilder.AddPrimaryKey(
                name: "PK_planos",
                table: "planos",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_assinaturas_Plano",
                table: "assinaturas",
                column: "Plano");

            migrationBuilder.AddForeignKey(
                name: "FK_assinaturas_planos_Plano",
                table: "assinaturas",
                column: "Plano",
                principalTable: "planos",
                principalColumn: "Nome",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_assinaturas_planos_Plano",
                table: "assinaturas");

            migrationBuilder.DropIndex(
                name: "IX_assinaturas_Plano",
                table: "assinaturas");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "planos",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE planos SET "Id" = '11111111-1111-1111-1111-111111111111' WHERE "Nome" = 'minimo';
                UPDATE planos SET "Id" = '22222222-2222-2222-2222-222222222222' WHERE "Nome" = 'padrao';
                UPDATE planos SET "Id" = '33333333-3333-3333-3333-333333333333' WHERE "Nome" = 'maximo';
                UPDATE planos SET "Id" = gen_random_uuid() WHERE "Id" IS NULL;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "planos",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.DropPrimaryKey(
                name: "PK_planos",
                table: "planos");

            migrationBuilder.AddPrimaryKey(
                name: "PK_planos",
                table: "planos",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_planos_Nome",
                table: "planos",
                column: "Nome",
                unique: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PlanoId",
                table: "assinaturas",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE assinaturas AS a
                SET "PlanoId" = p."Id"
                FROM planos AS p
                WHERE a."Plano" = p."Nome";
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "PlanoId",
                table: "assinaturas",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "Plano",
                table: "assinaturas");

            migrationBuilder.CreateIndex(
                name: "IX_assinaturas_PlanoId",
                table: "assinaturas",
                column: "PlanoId");

            migrationBuilder.AddForeignKey(
                name: "FK_assinaturas_planos_PlanoId",
                table: "assinaturas",
                column: "PlanoId",
                principalTable: "planos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OficinaSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarProprietarioNaOS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProprietarioId",
                table: "OrdensServicos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_OrdensServicos_ProprietarioId",
                table: "OrdensServicos",
                column: "ProprietarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdensServicos_Proprietarios_ProprietarioId",
                table: "OrdensServicos",
                column: "ProprietarioId",
                principalTable: "Proprietarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdensServicos_Proprietarios_ProprietarioId",
                table: "OrdensServicos");

            migrationBuilder.DropIndex(
                name: "IX_OrdensServicos_ProprietarioId",
                table: "OrdensServicos");

            migrationBuilder.DropColumn(
                name: "ProprietarioId",
                table: "OrdensServicos");
        }
    }
}

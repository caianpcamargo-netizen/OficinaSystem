using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OficinaSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarCodigoPeca : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Estoque",
                table: "Pecas");

            migrationBuilder.DropColumn(
                name: "Marca",
                table: "Pecas");

            migrationBuilder.DropColumn(
                name: "PrecoVenda",
                table: "Pecas");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Pecas",
                newName: "Descricao");

            migrationBuilder.AddColumn<string>(
                name: "Codigo",
                table: "Pecas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Codigo",
                table: "Pecas");

            migrationBuilder.RenameColumn(
                name: "Descricao",
                table: "Pecas",
                newName: "Nome");

            migrationBuilder.AddColumn<int>(
                name: "Estoque",
                table: "Pecas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Marca",
                table: "Pecas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecoVenda",
                table: "Pecas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}

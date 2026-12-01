using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OficinaSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class StatusComoEnumEJustificativa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "OrdensServicos",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "JustificativaReprovacao",
                table: "OrdensServicos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JustificativaReprovacao",
                table: "OrdensServicos");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "OrdensServicos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}

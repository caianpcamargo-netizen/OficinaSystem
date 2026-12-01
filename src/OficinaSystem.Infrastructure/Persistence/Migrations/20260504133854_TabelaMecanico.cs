using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OficinaSystem.Infrastructure.Persistence.Migrations
{
    public partial class TabelaMecanico : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Cria a tabela de Mecânicos
            migrationBuilder.CreateTable(
                name: "Mecanicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Especialidade = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mecanicos", x => x.Id);
                });

            // 2. Adiciona a coluna de ligação na Ordem de Serviço
            migrationBuilder.AddColumn<int>(
                name: "MecanicoId",
                table: "OrdensServicos",
                type: "int",
                nullable: true);

            // 3. Cria o índice para performance
            migrationBuilder.CreateIndex(
                name: "IX_OrdensServicos_MecanicoId",
                table: "OrdensServicos",
                column: "MecanicoId");

            // 4. Cria a chave estrangeira (Relacionamento)
            migrationBuilder.AddForeignKey(
                name: "FK_OrdensServicos_Mecanicos_MecanicoId",
                table: "OrdensServicos",
                column: "MecanicoId",
                principalTable: "Mecanicos",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Ordem inversa para deletar sem erros de dependência
            migrationBuilder.DropForeignKey(
                name: "FK_OrdensServicos_Mecanicos_MecanicoId",
                table: "OrdensServicos");

            migrationBuilder.DropTable(
                name: "Mecanicos");

            migrationBuilder.DropIndex(
                name: "IX_OrdensServicos_MecanicoId",
                table: "OrdensServicos");

            migrationBuilder.DropColumn(
                name: "MecanicoId",
                table: "OrdensServicos");
        }
    }
}
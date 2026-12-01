using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OficinaSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PimIV_EstoqueCustoHistorico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdensServicos_Mecanicos_MecanicoId",
                table: "OrdensServicos");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdensServicos_Proprietarios_ProprietarioId",
                table: "OrdensServicos");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdensServicos_Veiculos_VeiculoId",
                table: "OrdensServicos");

            migrationBuilder.DropColumn(
                name: "CaminhoFotoPecas",
                table: "OrdensServicos");

            migrationBuilder.AlterColumn<string>(
                name: "Modelo",
                table: "Veiculos",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Marca",
                table: "Veiculos",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Veiculos",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Proprietarios",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Proprietarios",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Contato",
                table: "Proprietarios",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "Ativo",
                table: "Proprietarios",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<bool>(
                name: "ConsentimentoLgpd",
                table: "Proprietarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataConsentimento",
                table: "Proprietarios",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NomeSocial",
                table: "Proprietarios",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "Pecas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Codigo",
                table: "Pecas",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Pecas",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "EstoqueMinimo",
                table: "Pecas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "MargemLucro",
                table: "Pecas",
                type: "decimal(7,2)",
                precision: 7,
                scale: 2,
                nullable: false,
                defaultValue: 30m);

            migrationBuilder.AddColumn<int>(
                name: "QuantidadeEstoque",
                table: "Pecas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "JustificativaReprovacao",
                table: "OrdensServicos",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "HorasTrabalhadas",
                table: "OrdensServicos",
                type: "decimal(8,2)",
                precision: 8,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "FeedbackCliente",
                table: "OrdensServicos",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DiagnosticoResponsavel",
                table: "OrdensServicos",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DescricaoProblema",
                table: "OrdensServicos",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAprovacao",
                table: "OrdensServicos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAvaliacao",
                table: "OrdensServicos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataConclusao",
                table: "OrdensServicos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NotaAvaliacao",
                table: "OrdensServicos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorHoraAplicado",
                table: "OrdensServicos",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CustoUnitario",
                table: "OrdemServicoPecas",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Mecanicos",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Mecanicos",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Especialidade",
                table: "Mecanicos",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Mecanicos",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateTable(
                name: "FotosOrdemServico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdemServicoId = table.Column<int>(type: "int", nullable: false),
                    CaminhoArquivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DataEnvio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FotosOrdemServico", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FotosOrdemServico_OrdensServicos_OrdemServicoId",
                        column: x => x.OrdemServicoId,
                        principalTable: "OrdensServicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistoricoStatusOS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdemServicoId = table.Column<int>(type: "int", nullable: false),
                    StatusAnterior = table.Column<int>(type: "int", nullable: true),
                    StatusNovo = table.Column<int>(type: "int", nullable: false),
                    DataAlteracao = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UsuarioId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoricoStatusOS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoricoStatusOS_OrdensServicos_OrdemServicoId",
                        column: x => x.OrdemServicoId,
                        principalTable: "OrdensServicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MovimentacoesEstoque",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PecaId = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    CustoUnitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    OrdemServicoId = table.Column<int>(type: "int", nullable: true),
                    UsuarioId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Observacao = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimentacoesEstoque", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovimentacoesEstoque_OrdensServicos_OrdemServicoId",
                        column: x => x.OrdemServicoId,
                        principalTable: "OrdensServicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimentacoesEstoque_Pecas_PecaId",
                        column: x => x.PecaId,
                        principalTable: "Pecas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Proprietarios_UserId",
                table: "Proprietarios",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Pecas_Codigo",
                table: "Pecas",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdensServicos_DataAbertura",
                table: "OrdensServicos",
                column: "DataAbertura");

            migrationBuilder.CreateIndex(
                name: "IX_OrdensServicos_DataConclusao",
                table: "OrdensServicos",
                column: "DataConclusao");

            migrationBuilder.CreateIndex(
                name: "IX_OrdensServicos_Status",
                table: "OrdensServicos",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Mecanicos_UserId",
                table: "Mecanicos",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FotosOrdemServico_OrdemServicoId",
                table: "FotosOrdemServico",
                column: "OrdemServicoId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricoStatusOS_OrdemServicoId_DataAlteracao",
                table: "HistoricoStatusOS",
                columns: new[] { "OrdemServicoId", "DataAlteracao" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacoesEstoque_OrdemServicoId",
                table: "MovimentacoesEstoque",
                column: "OrdemServicoId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimentacoesEstoque_PecaId_Data",
                table: "MovimentacoesEstoque",
                columns: new[] { "PecaId", "Data" });

            migrationBuilder.AddForeignKey(
                name: "FK_OrdensServicos_Mecanicos_MecanicoId",
                table: "OrdensServicos",
                column: "MecanicoId",
                principalTable: "Mecanicos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdensServicos_Proprietarios_ProprietarioId",
                table: "OrdensServicos",
                column: "ProprietarioId",
                principalTable: "Proprietarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdensServicos_Veiculos_VeiculoId",
                table: "OrdensServicos",
                column: "VeiculoId",
                principalTable: "Veiculos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // ===== Ajuste dos dados já existentes (bancos criados antes do PIM IV) =====

            // Congela o valor/hora do mecânico nas O.S. que já tinham orçamento
            migrationBuilder.Sql(@"
                UPDATE os SET ValorHoraAplicado = m.ValorHora
                FROM OrdensServicos os
                INNER JOIN Mecanicos m ON m.Id = os.MecanicoId
                WHERE os.Status <> 0;");

            // Datas de aprovação e conclusão (sem histórico anterior, usa a data de abertura)
            migrationBuilder.Sql("UPDATE OrdensServicos SET DataAprovacao = DataAbertura WHERE Status IN (2, 4, 5);");
            migrationBuilder.Sql("UPDATE OrdensServicos SET DataConclusao = DataAbertura WHERE Status = 5;");

            // Custo congelado das peças já lançadas
            migrationBuilder.Sql(@"
                UPDATE osp SET CustoUnitario = p.PrecoCusto
                FROM OrdemServicoPecas osp
                INNER JOIN Pecas p ON p.Id = osp.PecaId;");

            // Primeiro registro da linha do tempo das O.S. existentes
            migrationBuilder.Sql(@"
                INSERT INTO HistoricoStatusOS (OrdemServicoId, StatusAnterior, StatusNovo, DataAlteracao)
                SELECT Id, NULL, Status, DataAbertura FROM OrdensServicos;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdensServicos_Mecanicos_MecanicoId",
                table: "OrdensServicos");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdensServicos_Proprietarios_ProprietarioId",
                table: "OrdensServicos");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdensServicos_Veiculos_VeiculoId",
                table: "OrdensServicos");

            migrationBuilder.DropTable(
                name: "FotosOrdemServico");

            migrationBuilder.DropTable(
                name: "HistoricoStatusOS");

            migrationBuilder.DropTable(
                name: "MovimentacoesEstoque");

            migrationBuilder.DropIndex(
                name: "IX_Proprietarios_UserId",
                table: "Proprietarios");

            migrationBuilder.DropIndex(
                name: "IX_Pecas_Codigo",
                table: "Pecas");

            migrationBuilder.DropIndex(
                name: "IX_OrdensServicos_DataAbertura",
                table: "OrdensServicos");

            migrationBuilder.DropIndex(
                name: "IX_OrdensServicos_DataConclusao",
                table: "OrdensServicos");

            migrationBuilder.DropIndex(
                name: "IX_OrdensServicos_Status",
                table: "OrdensServicos");

            migrationBuilder.DropIndex(
                name: "IX_Mecanicos_UserId",
                table: "Mecanicos");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Veiculos");

            migrationBuilder.DropColumn(
                name: "ConsentimentoLgpd",
                table: "Proprietarios");

            migrationBuilder.DropColumn(
                name: "DataConsentimento",
                table: "Proprietarios");

            migrationBuilder.DropColumn(
                name: "NomeSocial",
                table: "Proprietarios");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Pecas");

            migrationBuilder.DropColumn(
                name: "EstoqueMinimo",
                table: "Pecas");

            migrationBuilder.DropColumn(
                name: "MargemLucro",
                table: "Pecas");

            migrationBuilder.DropColumn(
                name: "QuantidadeEstoque",
                table: "Pecas");

            migrationBuilder.DropColumn(
                name: "DataAprovacao",
                table: "OrdensServicos");

            migrationBuilder.DropColumn(
                name: "DataAvaliacao",
                table: "OrdensServicos");

            migrationBuilder.DropColumn(
                name: "DataConclusao",
                table: "OrdensServicos");

            migrationBuilder.DropColumn(
                name: "NotaAvaliacao",
                table: "OrdensServicos");

            migrationBuilder.DropColumn(
                name: "ValorHoraAplicado",
                table: "OrdensServicos");

            migrationBuilder.DropColumn(
                name: "CustoUnitario",
                table: "OrdemServicoPecas");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Mecanicos");

            migrationBuilder.AlterColumn<string>(
                name: "Modelo",
                table: "Veiculos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<string>(
                name: "Marca",
                table: "Veiculos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Proprietarios",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Proprietarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Contato",
                table: "Proprietarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<bool>(
                name: "Ativo",
                table: "Proprietarios",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "Pecas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Codigo",
                table: "Pecas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "JustificativaReprovacao",
                table: "OrdensServicos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "HorasTrabalhadas",
                table: "OrdensServicos",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(8,2)",
                oldPrecision: 8,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "FeedbackCliente",
                table: "OrdensServicos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DiagnosticoResponsavel",
                table: "OrdensServicos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DescricaoProblema",
                table: "OrdensServicos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AddColumn<string>(
                name: "CaminhoFotoPecas",
                table: "OrdensServicos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Mecanicos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Mecanicos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Especialidade",
                table: "Mecanicos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60,
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdensServicos_Mecanicos_MecanicoId",
                table: "OrdensServicos",
                column: "MecanicoId",
                principalTable: "Mecanicos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdensServicos_Proprietarios_ProprietarioId",
                table: "OrdensServicos",
                column: "ProprietarioId",
                principalTable: "Proprietarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdensServicos_Veiculos_VeiculoId",
                table: "OrdensServicos",
                column: "VeiculoId",
                principalTable: "Veiculos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

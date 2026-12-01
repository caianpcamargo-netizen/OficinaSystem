using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OficinaSystem.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Objetos de banco do PIM IV (Etapa 7): triggers, procedures e view.
    /// Status da O.S.: 0 Aberta, 1 AguardandoAprovacao, 2 Aprovada, 3 Reprovada, 4 EmExecucao, 5 Concluida, 6 Cancelada.
    /// Tipo de movimentação: 0 Entrada, 1 SaidaOrdemServico, 2 EstornoOrdemServico, 3 Ajuste.
    /// </summary>
    public partial class PimIV_TriggersProceduresViews : Migration
    {
        // CREATE TRIGGER/VIEW/PROCEDURE precisam ser o primeiro comando do lote no SQL Server.
        // Executar via EXEC(N'...') garante isso tanto na aplicação da migration quanto no script .sql gerado.
        private static void Executar(MigrationBuilder migrationBuilder, string sql) =>
            migrationBuilder.Sql($"EXEC(N'{sql.Trim().Replace("'", "''")}');");

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ================================================================
            // TRIGGERS
            // ================================================================

            // 1) Linha do tempo: grava cada mudança de status da O.S. (e quem fez, via SESSION_CONTEXT)
            Executar(migrationBuilder, @"
CREATE OR ALTER TRIGGER dbo.trg_OS_HistoricoStatus
ON dbo.OrdensServicos
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.HistoricoStatusOS (OrdemServicoId, StatusAnterior, StatusNovo, DataAlteracao, UsuarioId)
    SELECT i.Id,
           d.Status,
           i.Status,
           GETDATE(),
           CAST(SESSION_CONTEXT(N'UserId') AS NVARCHAR(450))
    FROM inserted i
    LEFT JOIN deleted d ON d.Id = i.Id
    WHERE d.Id IS NULL OR d.Status <> i.Status;
END");

            // 2) Integridade do orçamento: peças de O.S. aprovada/em execução/concluída não podem mudar
            Executar(migrationBuilder, @"
CREATE OR ALTER TRIGGER dbo.trg_OSPecas_BloqueiaAposAprovacao
ON dbo.OrdemServicoPecas
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM (SELECT OrdemServicoId FROM inserted
              UNION
              SELECT OrdemServicoId FROM deleted) alteradas
        INNER JOIN dbo.OrdensServicos os ON os.Id = alteradas.OrdemServicoId
        WHERE os.Status IN (2, 4, 5))
    BEGIN
        THROW 50002, N'As peças de uma O.S. aprovada, em execução ou concluída não podem ser alteradas.', 1;
    END
END");

            // 3) Estoque nunca negativo (proteção extra contra aprovações simultâneas)
            Executar(migrationBuilder, @"
CREATE OR ALTER TRIGGER dbo.trg_Pecas_ImpedeEstoqueNegativo
ON dbo.Pecas
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE QuantidadeEstoque < 0)
    BEGIN
        THROW 50001, N'Operação cancelada: o estoque da peça ficaria negativo.', 1;
    END
END");

            // 4) Movimentações de estoque são um registro histórico: não podem ser alteradas nem excluídas
            Executar(migrationBuilder, @"
CREATE OR ALTER TRIGGER dbo.trg_MovimentacoesEstoque_Imutavel
ON dbo.MovimentacoesEstoque
INSTEAD OF UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    THROW 50003, N'Movimentações de estoque não podem ser alteradas nem excluídas. Registre um ajuste de inventário.', 1;
END");

            // ================================================================
            // VIEW
            // ================================================================

            // Resumo de cada O.S. com cliente, veículo, mecânico e valores calculados
            Executar(migrationBuilder, @"
CREATE OR ALTER VIEW dbo.vw_OrdemServicoResumo
AS
SELECT os.Id,
       os.DataAbertura,
       os.DataAprovacao,
       os.DataConclusao,
       os.Status,
       CASE os.Status
            WHEN 0 THEN N'Aberta'
            WHEN 1 THEN N'Aguardando Aprovação'
            WHEN 2 THEN N'Aprovada'
            WHEN 3 THEN N'Reprovada'
            WHEN 4 THEN N'Em Execução'
            WHEN 5 THEN N'Concluída'
            WHEN 6 THEN N'Cancelada'
       END AS StatusDescricao,
       COALESCE(p.NomeSocial, p.Nome) AS Cliente,
       v.Placa,
       v.Marca + N' ' + v.Modelo AS Veiculo,
       m.Nome AS Mecanico,
       os.HorasTrabalhadas,
       os.ValorHoraAplicado,
       ISNULL(pc.ValorPecas, 0) AS ValorPecas,
       ISNULL(pc.CustoPecas, 0) AS CustoPecas,
       os.HorasTrabalhadas * os.ValorHoraAplicado AS ValorMaoDeObra,
       ISNULL(pc.ValorPecas, 0) + os.HorasTrabalhadas * os.ValorHoraAplicado AS ValorTotal,
       ISNULL(pc.ValorPecas, 0) + os.HorasTrabalhadas * os.ValorHoraAplicado - ISNULL(pc.CustoPecas, 0) AS LucroBruto,
       os.NotaAvaliacao
FROM dbo.OrdensServicos os
INNER JOIN dbo.Proprietarios p ON p.Id = os.ProprietarioId
INNER JOIN dbo.Veiculos v ON v.Id = os.VeiculoId
LEFT JOIN dbo.Mecanicos m ON m.Id = os.MecanicoId
OUTER APPLY (
    SELECT SUM(osp.Quantidade * osp.PrecoUnitario) AS ValorPecas,
           SUM(osp.Quantidade * osp.CustoUnitario) AS CustoPecas
    FROM dbo.OrdemServicoPecas osp
    WHERE osp.OrdemServicoId = os.Id
) pc;");

            // ================================================================
            // PROCEDURES
            // ================================================================

            // 1) Receita, custo e lucro por mês de conclusão (relatório gerencial)
            Executar(migrationBuilder, @"
CREATE OR ALTER PROCEDURE dbo.sp_ReceitaLucroPorMes
    @Meses INT = 6
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Inicio DATE = DATEADD(MONTH, -(@Meses - 1), DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1));

    SELECT YEAR(r.DataConclusao)  AS Ano,
           MONTH(r.DataConclusao) AS Mes,
           COUNT(*)               AS QuantidadeOS,
           SUM(r.ValorTotal)      AS Receita,
           SUM(r.CustoPecas)      AS CustoPecas,
           SUM(r.LucroBruto)      AS LucroBruto
    FROM dbo.vw_OrdemServicoResumo r
    WHERE r.Status = 5 AND r.DataConclusao >= @Inicio
    GROUP BY YEAR(r.DataConclusao), MONTH(r.DataConclusao)
    ORDER BY Ano, Mes;
END");

            // 2) Produtividade dos mecânicos em um período
            Executar(migrationBuilder, @"
CREATE OR ALTER PROCEDURE dbo.sp_ProdutividadeMecanicos
    @Inicio DATE = NULL,
    @Fim    DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @Inicio = ISNULL(@Inicio, DATEADD(MONTH, -6, CAST(GETDATE() AS DATE)));
    SET @Fim    = ISNULL(@Fim, CAST(GETDATE() AS DATE));

    SELECT m.Id,
           m.Nome,
           m.Especialidade,
           COUNT(os.Id)                                  AS OSConcluidas,
           ISNULL(SUM(os.HorasTrabalhadas), 0)           AS HorasTrabalhadas,
           ISNULL(SUM(os.HorasTrabalhadas * os.ValorHoraAplicado), 0) AS ReceitaMaoDeObra,
           AVG(CAST(os.NotaAvaliacao AS DECIMAL(4, 2)))  AS NotaMedia
    FROM dbo.Mecanicos m
    LEFT JOIN dbo.OrdensServicos os
           ON os.MecanicoId = m.Id
          AND os.Status = 5
          AND CAST(os.DataConclusao AS DATE) BETWEEN @Inicio AND @Fim
    WHERE m.Ativo = 1
    GROUP BY m.Id, m.Nome, m.Especialidade
    ORDER BY OSConcluidas DESC, m.Nome;
END");

            // 3) Lista de reposição: peças ativas no estoque mínimo ou abaixo dele
            Executar(migrationBuilder, @"
CREATE OR ALTER PROCEDURE dbo.sp_PecasAbaixoMinimo
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id,
           p.Codigo,
           p.Descricao,
           p.QuantidadeEstoque,
           p.EstoqueMinimo,
           (p.EstoqueMinimo * 2) - p.QuantidadeEstoque AS SugestaoCompra,
           p.PrecoCusto
    FROM dbo.Pecas p
    WHERE p.Ativo = 1 AND p.QuantidadeEstoque <= p.EstoqueMinimo
    ORDER BY p.QuantidadeEstoque, p.Descricao;
END");

            // 4) Entrada de mercadoria com custo médio ponderado (transação única)
            Executar(migrationBuilder, @"
CREATE OR ALTER PROCEDURE dbo.sp_EntradaEstoque
    @PecaId        INT,
    @Quantidade    INT,
    @CustoUnitario DECIMAL(18, 2),
    @UsuarioId     NVARCHAR(450) = NULL,
    @Observacao    NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Quantidade <= 0
        THROW 50010, N'A quantidade de entrada deve ser maior que zero.', 1;
    IF @CustoUnitario < 0
        THROW 50011, N'O custo unitário não pode ser negativo.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Pecas WHERE Id = @PecaId)
        THROW 50012, N'Peça não encontrada.', 1;

    BEGIN TRANSACTION;

        UPDATE dbo.Pecas
        SET PrecoCusto = ROUND((QuantidadeEstoque * PrecoCusto + @Quantidade * @CustoUnitario)
                               / (QuantidadeEstoque + @Quantidade), 2),
            QuantidadeEstoque = QuantidadeEstoque + @Quantidade
        WHERE Id = @PecaId;

        INSERT INTO dbo.MovimentacoesEstoque (PecaId, Tipo, Quantidade, CustoUnitario, Data, UsuarioId, Observacao)
        VALUES (@PecaId, 0, @Quantidade, @CustoUnitario, GETDATE(), @UsuarioId, @Observacao);

    COMMIT TRANSACTION;

    SELECT Id, Codigo, Descricao, QuantidadeEstoque, PrecoCusto FROM dbo.Pecas WHERE Id = @PecaId;
END");

            // 5) Orçamento completo de uma O.S. (cabeçalho + itens), usado em relatórios e impressão
            Executar(migrationBuilder, @"
CREATE OR ALTER PROCEDURE dbo.sp_ResumoOrdemServico
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT * FROM dbo.vw_OrdemServicoResumo WHERE Id = @Id;

    SELECT p.Codigo,
           p.Descricao,
           osp.Quantidade,
           osp.PrecoUnitario,
           osp.Quantidade * osp.PrecoUnitario AS Subtotal
    FROM dbo.OrdemServicoPecas osp
    INNER JOIN dbo.Pecas p ON p.Id = osp.PecaId
    WHERE osp.OrdemServicoId = @Id
    ORDER BY p.Descricao;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_ResumoOrdemServico;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_EntradaEstoque;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_PecasAbaixoMinimo;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_ProdutividadeMecanicos;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_ReceitaLucroPorMes;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_OrdemServicoResumo;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_MovimentacoesEstoque_Imutavel;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_Pecas_ImpedeEstoqueNegativo;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_OSPecas_BloqueiaAposAprovacao;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_OS_HistoricoStatus;");
        }
    }
}

using Microsoft.EntityFrameworkCore;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Application.Estoque;

public record ResumoEstoque(int TotalPecasAtivas, int PecasAbaixoMinimo, int PecasSemEstoque, decimal ValorTotalEmEstoque);

// Controle de estoque: entradas de mercadoria, ajustes de inventário e consulta de movimentações.
// As saídas/estornos por O.S. acontecem automaticamente no OrdemServicoService (aprovação/cancelamento).
public class EstoqueService
{
    private readonly IApplicationDbContext _db;
    private readonly IUsuarioAtual _usuario;

    public EstoqueService(IApplicationDbContext db, IUsuarioAtual usuario)
    {
        _db = db;
        _usuario = usuario;
    }

    public async Task<MovimentacaoEstoque> RegistrarEntradaAsync(int pecaId, int quantidade, decimal custoUnitario, string? observacao)
    {
        GarantirAdmin();
        var peca = await ObterPecaAsync(pecaId);

        var movimentacao = peca.RegistrarEntrada(quantidade, custoUnitario, _usuario.UserId, observacao);
        _db.MovimentacoesEstoque.Add(movimentacao);
        await _db.SaveChangesAsync();
        return movimentacao;
    }

    public async Task<MovimentacaoEstoque> AjustarInventarioAsync(int pecaId, int saldoContado, string? observacao)
    {
        GarantirAdmin();
        var peca = await ObterPecaAsync(pecaId);

        var movimentacao = peca.AjustarInventario(saldoContado, _usuario.UserId, observacao);
        _db.MovimentacoesEstoque.Add(movimentacao);
        await _db.SaveChangesAsync();
        return movimentacao;
    }

    public async Task<List<MovimentacaoEstoque>> ListarMovimentacoesAsync(int? pecaId = null, int limite = 200)
    {
        GarantirAdmin();
        var query = _db.MovimentacoesEstoque
            .Include(m => m.Peca)
            .Include(m => m.OrdemServico)
            .AsQueryable();

        if (pecaId.HasValue)
            query = query.Where(m => m.PecaId == pecaId.Value);

        return await query.OrderByDescending(m => m.Data).ThenByDescending(m => m.Id).Take(limite).ToListAsync();
    }

    public async Task<List<Peca>> PecasAbaixoDoMinimoAsync()
    {
        GarantirAdmin();
        return await _db.Pecas
            .Where(p => p.Ativo && p.QuantidadeEstoque <= p.EstoqueMinimo)
            .OrderBy(p => p.QuantidadeEstoque)
            .ToListAsync();
    }

    public async Task<ResumoEstoque> ObterResumoAsync()
    {
        GarantirAdmin();
        var pecas = await _db.Pecas.Where(p => p.Ativo).ToListAsync();

        return new ResumoEstoque(
            pecas.Count,
            pecas.Count(p => p.EstoqueBaixo),
            pecas.Count(p => p.QuantidadeEstoque == 0),
            pecas.Sum(p => p.ValorEmEstoque));
    }

    private async Task<Peca> ObterPecaAsync(int pecaId) =>
        await _db.Pecas.FindAsync(pecaId) ?? throw new NaoEncontradoException("Peça não encontrada.");

    private void GarantirAdmin()
    {
        if (!_usuario.EhAdmin)
            throw new AcessoNegadoException("Operação permitida somente para a administração.");
    }
}

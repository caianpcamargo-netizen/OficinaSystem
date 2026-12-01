using Microsoft.EntityFrameworkCore;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Application.Estoque;

// Cadastro de peças. Consulta liberada para Admin e Mecânico (montar orçamento); alterações só Admin.
public class PecaService
{
    private readonly IApplicationDbContext _db;
    private readonly IUsuarioAtual _usuario;

    public PecaService(IApplicationDbContext db, IUsuarioAtual usuario)
    {
        _db = db;
        _usuario = usuario;
    }

    public async Task<List<Peca>> ListarAsync(string? busca = null, bool apenasAtivas = false)
    {
        GarantirOficina();
        var query = _db.Pecas.AsQueryable();

        if (apenasAtivas)
            query = query.Where(p => p.Ativo);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            busca = busca.Trim();
            query = query.Where(p => p.Codigo.Contains(busca) || p.Descricao.Contains(busca));
        }

        return await query.OrderBy(p => p.Descricao).ToListAsync();
    }

    public async Task<Peca> ObterAsync(int id)
    {
        GarantirOficina();
        return await _db.Pecas.FindAsync(id) ?? throw new NaoEncontradoException("Peça não encontrada.");
    }

    public async Task<Peca> CriarAsync(Peca peca, int estoqueInicial)
    {
        GarantirAdmin();
        peca.Codigo = peca.Codigo.Trim().ToUpperInvariant();
        await GarantirCodigoUnicoAsync(peca.Codigo, null);

        if (estoqueInicial < 0)
            throw new RegraNegocioException("O estoque inicial não pode ser negativo.");

        _db.Pecas.Add(peca);
        if (estoqueInicial > 0)
            _db.MovimentacoesEstoque.Add(peca.RegistrarEntrada(estoqueInicial, peca.PrecoCusto, _usuario.UserId, "Estoque inicial"));

        await _db.SaveChangesAsync();
        return peca;
    }

    // O saldo NÃO é alterado aqui: só por entrada, ajuste ou O.S. (fica registrado no histórico)
    public async Task AtualizarAsync(int id, string codigo, string descricao, decimal precoCusto, decimal margemLucro, int estoqueMinimo, bool ativo)
    {
        GarantirAdmin();
        var peca = await _db.Pecas.FindAsync(id) ?? throw new NaoEncontradoException("Peça não encontrada.");

        codigo = codigo.Trim().ToUpperInvariant();
        await GarantirCodigoUnicoAsync(codigo, id);

        peca.Codigo = codigo;
        peca.Descricao = descricao.Trim();
        peca.PrecoCusto = precoCusto;
        peca.MargemLucro = margemLucro;
        peca.EstoqueMinimo = estoqueMinimo;
        peca.Ativo = ativo;

        await _db.SaveChangesAsync();
    }

    // Peça com histórico (usada em O.S. ou com movimentações) é apenas inativada.
    // Retorna true se foi excluída de fato, false se foi inativada.
    public async Task<bool> ExcluirAsync(int id)
    {
        GarantirAdmin();
        var peca = await _db.Pecas.FindAsync(id) ?? throw new NaoEncontradoException("Peça não encontrada.");

        var temHistorico = await _db.OrdemServicoPecas.AnyAsync(x => x.PecaId == id)
                           || await _db.MovimentacoesEstoque.AnyAsync(m => m.PecaId == id);

        if (temHistorico)
        {
            peca.Ativo = false;
            await _db.SaveChangesAsync();
            return false;
        }

        _db.Pecas.Remove(peca);
        await _db.SaveChangesAsync();
        return true;
    }

    private async Task GarantirCodigoUnicoAsync(string codigo, int? ignorarId)
    {
        if (await _db.Pecas.AnyAsync(p => p.Codigo == codigo && p.Id != ignorarId))
            throw new RegraNegocioException($"Já existe uma peça com o código {codigo}.");
    }

    private void GarantirOficina()
    {
        if (!_usuario.EhAdmin && !_usuario.EhMecanico)
            throw new AcessoNegadoException();
    }

    private void GarantirAdmin()
    {
        if (!_usuario.EhAdmin)
            throw new AcessoNegadoException("Operação permitida somente para a administração.");
    }
}

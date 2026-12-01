using Microsoft.EntityFrameworkCore;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;
using OficinaSystem.Domain.Enums;

namespace OficinaSystem.Application.OrdensServico;

// Casos de uso da Ordem de Serviço. Usado tanto pela aplicação Web quanto pela API (mobile).
//
// Permissões:
//   - Admin: tudo.
//   - Mecânico: só as O.S. atribuídas a ele; lança orçamento, inicia e conclui. Não aprova nem exclui.
//   - Cliente: só as próprias O.S.; aprova, reprova e avalia.
public class OrdemServicoService
{
    private readonly IApplicationDbContext _db;
    private readonly IUsuarioAtual _usuario;

    public OrdemServicoService(IApplicationDbContext db, IUsuarioAtual usuario)
    {
        _db = db;
        _usuario = usuario;
    }

    // ===== Consultas =====

    public async Task<List<OrdemServico>> ListarAsync(string? busca = null, StatusOrdemServico? status = null)
    {
        var query = ConsultaCompleta();

        if (_usuario.EhAdmin)
        {
            // vê todas
        }
        else if (_usuario.EhMecanico)
            query = query.Where(o => o.Mecanico != null && o.Mecanico.UserId == _usuario.UserId);
        else if (_usuario.EhCliente)
            query = query.Where(o => o.Proprietario != null && o.Proprietario.UserId == _usuario.UserId);
        else
            return new List<OrdemServico>();

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            busca = busca.Trim();
            query = query.Where(o =>
                (o.Veiculo != null && o.Veiculo.Placa != null && o.Veiculo.Placa.Contains(busca)) ||
                (o.Proprietario != null && o.Proprietario.Nome != null && o.Proprietario.Nome.Contains(busca)) ||
                (o.Mecanico != null && o.Mecanico.Nome != null && o.Mecanico.Nome.Contains(busca)));
        }

        return await query.OrderByDescending(o => o.DataAbertura).ToListAsync();
    }

    public async Task<OrdemServico> ObterAsync(int id)
    {
        var ordem = await ConsultaCompleta()
            .Include(o => o.Fotos)
            .Include(o => o.Historico)
            .FirstOrDefaultAsync(o => o.Id == id)
            ?? throw new NaoEncontradoException("Ordem de serviço não encontrada.");

        GarantirLeitura(ordem);
        return ordem;
    }

    public async Task<List<HistoricoStatusOS>> ObterHistoricoAsync(int id)
    {
        var ordem = await ObterAsync(id);
        return ordem.Historico.OrderBy(h => h.DataAlteracao).ThenBy(h => h.Id).ToList();
    }

    public async Task<List<Proprietario>> ProprietariosDoVeiculoAsync(int veiculoId)
    {
        GarantirAdmin();
        return await _db.VeiculoProprietarios
            .Where(vp => vp.VeiculoId == veiculoId && vp.Proprietario!.Ativo)
            .Select(vp => vp.Proprietario!)
            .OrderBy(p => p.Nome)
            .ToListAsync();
    }

    // ===== Abertura (Admin) =====

    public async Task<OrdemServico> AbrirAsync(int veiculoId, int proprietarioId, int? mecanicoId, string? descricaoProblema)
    {
        GarantirAdmin();
        await ValidarDadosAberturaAsync(veiculoId, proprietarioId, mecanicoId);

        var ordem = new OrdemServico(veiculoId, proprietarioId, mecanicoId, descricaoProblema ?? string.Empty);
        _db.OrdensServicos.Add(ordem);
        await _db.SaveChangesAsync();
        return ordem;
    }

    public async Task AtualizarAberturaAsync(int id, int veiculoId, int proprietarioId, int? mecanicoId, string? descricaoProblema)
    {
        GarantirAdmin();
        var ordem = await CarregarAsync(id);
        await ValidarDadosAberturaAsync(veiculoId, proprietarioId, mecanicoId);

        ordem.AtualizarAbertura(veiculoId, proprietarioId, mecanicoId, descricaoProblema ?? string.Empty);
        await _db.SaveChangesAsync();
    }

    // ===== Orçamento (Admin ou mecânico responsável) =====

    public async Task<Peca> AdicionarPecaAsync(int id, int pecaId, int quantidade)
    {
        var ordem = await CarregarAsync(id);
        GarantirOficina(ordem);

        var peca = await _db.Pecas.FindAsync(pecaId)
            ?? throw new NaoEncontradoException("Peça não encontrada.");

        ordem.AdicionarPeca(peca, quantidade);
        await _db.SaveChangesAsync();
        return peca;
    }

    public async Task<OrdemServicoPeca> RemoverPecaAsync(int id, int itemId)
    {
        var ordem = await CarregarAsync(id);
        GarantirOficina(ordem);

        var item = ordem.RemoverPeca(itemId);
        _db.OrdemServicoPecas.Remove(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task EnviarOrcamentoAsync(int id, string? diagnostico, decimal horasTrabalhadas)
    {
        var ordem = await CarregarAsync(id);
        GarantirOficina(ordem);

        ordem.EnviarOrcamento(diagnostico, horasTrabalhadas, ordem.Mecanico?.ValorHora ?? 0);
        await _db.SaveChangesAsync();
    }

    public async Task RefazerOrcamentoAsync(int id)
    {
        var ordem = await CarregarAsync(id);
        GarantirOficina(ordem);

        ordem.RefazerOrcamento();
        await _db.SaveChangesAsync();
    }

    // ===== Decisão (Admin registrando por telefone, ou o próprio cliente) =====

    public async Task AprovarAsync(int id)
    {
        var ordem = await CarregarAsync(id);
        GarantirDecisaoDoCliente(ordem);

        // Confere todo o estoque antes de mexer em qualquer coisa
        foreach (var item in ordem.PecasUsadas)
            item.Peca!.GarantirDisponivel(item.Quantidade);

        ordem.Aprovar();

        // Baixa das peças: tudo é gravado no mesmo SaveChanges (transação única)
        foreach (var item in ordem.PecasUsadas)
            _db.MovimentacoesEstoque.Add(item.Peca!.BaixarParaOrdemServico(item.Quantidade, ordem.Id, _usuario.UserId));

        await _db.SaveChangesAsync();
    }

    public async Task ReprovarAsync(int id, string? justificativa)
    {
        var ordem = await CarregarAsync(id);
        GarantirDecisaoDoCliente(ordem);

        ordem.Reprovar(justificativa);
        await _db.SaveChangesAsync();
    }

    // ===== Execução (Admin ou mecânico responsável) =====

    public async Task IniciarExecucaoAsync(int id)
    {
        var ordem = await CarregarAsync(id);
        GarantirOficina(ordem);

        ordem.IniciarExecucao();
        await _db.SaveChangesAsync();
    }

    public async Task ConcluirAsync(int id)
    {
        var ordem = await CarregarAsync(id);
        GarantirOficina(ordem);

        ordem.Concluir();
        await _db.SaveChangesAsync();
    }

    // ===== Encerramento =====

    public async Task CancelarAsync(int id)
    {
        GarantirAdmin();
        var ordem = await CarregarAsync(id);

        if (ordem.Cancelar())
        {
            foreach (var item in ordem.PecasUsadas)
                _db.MovimentacoesEstoque.Add(item.Peca!.EstornarDeOrdemServico(item.Quantidade, ordem.Id, _usuario.UserId));
        }

        await _db.SaveChangesAsync();
    }

    public async Task AvaliarAsync(int id, int nota, string? comentario)
    {
        var ordem = await CarregarAsync(id);
        if (!_usuario.EhCliente || ordem.Proprietario?.UserId != _usuario.UserId)
            throw new AcessoNegadoException("Somente o cliente da O.S. pode avaliar o serviço.");

        ordem.Avaliar(nota, comentario);
        await _db.SaveChangesAsync();
    }

    public async Task<FotoOrdemServico> AdicionarFotoAsync(int id, string caminhoArquivo, string? descricao)
    {
        var ordem = await CarregarAsync(id);
        GarantirOficina(ordem);

        var foto = ordem.AdicionarFoto(caminhoArquivo, descricao, _usuario.UserId);
        await _db.SaveChangesAsync();
        return foto;
    }

    public async Task ExcluirAsync(int id)
    {
        GarantirAdmin();
        var ordem = await CarregarAsync(id);

        if (!ordem.PodeExcluir)
            throw new RegraNegocioException("Esta O.S. já movimentou o estoque e não pode ser excluída. Use o cancelamento.");

        _db.OrdensServicos.Remove(ordem);
        await _db.SaveChangesAsync();
    }

    // ===== Auxiliares =====

    private IQueryable<OrdemServico> ConsultaCompleta() =>
        _db.OrdensServicos
            .Include(o => o.Veiculo)
            .Include(o => o.Proprietario)
            .Include(o => o.Mecanico)
            .Include(o => o.PecasUsadas).ThenInclude(p => p.Peca);

    private async Task<OrdemServico> CarregarAsync(int id)
    {
        var ordem = await ConsultaCompleta().FirstOrDefaultAsync(o => o.Id == id)
            ?? throw new NaoEncontradoException("Ordem de serviço não encontrada.");

        GarantirLeitura(ordem);
        return ordem;
    }

    private async Task ValidarDadosAberturaAsync(int veiculoId, int proprietarioId, int? mecanicoId)
    {
        var vinculo = await _db.VeiculoProprietarios
            .Include(vp => vp.Veiculo).Include(vp => vp.Proprietario)
            .FirstOrDefaultAsync(vp => vp.VeiculoId == veiculoId && vp.ProprietarioId == proprietarioId);

        if (vinculo == null)
            throw new RegraNegocioException("Este proprietário não está vinculado ao veículo selecionado.");
        if (vinculo.Veiculo?.Ativo == false || vinculo.Proprietario?.Ativo == false)
            throw new RegraNegocioException("Veículo ou proprietário inativo.");

        if (mecanicoId.HasValue && !await _db.Mecanicos.AnyAsync(m => m.Id == mecanicoId && m.Ativo))
            throw new RegraNegocioException("Mecânico não encontrado ou inativo.");
    }

    private bool EhMecanicoResponsavel(OrdemServico o) =>
        _usuario.EhMecanico && o.Mecanico != null && o.Mecanico.UserId == _usuario.UserId;

    private bool EhClienteDono(OrdemServico o) =>
        _usuario.EhCliente && o.Proprietario != null && o.Proprietario.UserId == _usuario.UserId;

    // Quem não pode ver a O.S. recebe "não encontrada", para não revelar que ela existe
    private void GarantirLeitura(OrdemServico o)
    {
        if (!_usuario.EhAdmin && !EhMecanicoResponsavel(o) && !EhClienteDono(o))
            throw new NaoEncontradoException("Ordem de serviço não encontrada.");
    }

    private void GarantirOficina(OrdemServico o)
    {
        if (!_usuario.EhAdmin && !EhMecanicoResponsavel(o))
            throw new AcessoNegadoException("Somente o mecânico responsável ou a administração pode realizar esta operação.");
    }

    private void GarantirDecisaoDoCliente(OrdemServico o)
    {
        if (!_usuario.EhAdmin && !EhClienteDono(o))
            throw new AcessoNegadoException("Somente o cliente da O.S. ou a administração pode aprovar ou reprovar o orçamento.");
    }

    private void GarantirAdmin()
    {
        if (!_usuario.EhAdmin)
            throw new AcessoNegadoException("Operação permitida somente para a administração.");
    }
}

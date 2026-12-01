using OficinaSystem.Application.Abstractions;
using OficinaSystem.Contracts;
using OficinaSystem.Domain.Entities;
using OficinaSystem.Domain.Enums;

namespace OficinaSystem.Web.Controllers.Api;

// Converte as entidades do domínio nos contratos (DTOs) expostos pela API
public static class Mapeamento
{
    public static string Descricao(StatusOrdemServico status) => status switch
    {
        StatusOrdemServico.Aberta => "Em análise",
        StatusOrdemServico.AguardandoAprovacao => "Aguardando aprovação",
        StatusOrdemServico.Aprovada => "Aprovada",
        StatusOrdemServico.Reprovada => "Reprovada",
        StatusOrdemServico.EmExecucao => "Em execução",
        StatusOrdemServico.Concluida => "Concluída",
        StatusOrdemServico.Cancelada => "Cancelada",
        _ => status.ToString()
    };

    public static OrdemServicoResumoDto ParaResumo(OrdemServico o) => new(
        o.Id,
        o.DataAbertura,
        o.Status.ToString(),
        Descricao(o.Status),
        $"{o.Veiculo?.Marca} {o.Veiculo?.Modelo}".Trim(),
        o.Veiculo?.Placa ?? "-",
        o.Proprietario?.NomeExibicao ?? "-",
        o.Mecanico?.Nome,
        o.ValorTotal);

    public static OrdemServicoDetalheDto ParaDetalhe(OrdemServico o, IUsuarioAtual usuario) => new(
        o.Id,
        o.DataAbertura,
        o.DataAprovacao,
        o.DataConclusao,
        o.Status.ToString(),
        Descricao(o.Status),
        $"{o.Veiculo?.Marca} {o.Veiculo?.Modelo} ({o.Veiculo?.Ano})",
        o.Veiculo?.Placa ?? "-",
        o.Proprietario?.NomeExibicao ?? "-",
        o.Mecanico?.Nome,
        o.DescricaoProblema,
        o.DiagnosticoResponsavel,
        o.JustificativaReprovacao,
        o.HorasTrabalhadas,
        o.ValorHoraAplicado,
        o.ValorPecas,
        o.ValorMaoDeObra,
        o.ValorTotal,
        o.NotaAvaliacao,
        o.FeedbackCliente,
        o.PecasUsadas
            .Select(p => new ItemPecaDto(p.Id, p.PecaId, p.Peca?.Codigo ?? "", p.Peca?.Descricao ?? "", p.Quantidade, p.PrecoUnitario, p.Subtotal))
            .ToList(),
        o.Historico
            .OrderBy(h => h.DataAlteracao).ThenBy(h => h.Id)
            .Select(h => new HistoricoDto(h.StatusNovo.ToString(), Descricao(h.StatusNovo), h.DataAlteracao))
            .ToList(),
        Acoes(o, usuario));

    // Quais botões o app deve mostrar para o usuário logado
    private static AcoesDto Acoes(OrdemServico o, IUsuarioAtual usuario)
    {
        var cliente = usuario.EhCliente || usuario.EhAdmin;
        var oficina = usuario.EhMecanico || usuario.EhAdmin;

        return new AcoesDto(
            PodeAprovar: cliente && o.Status == StatusOrdemServico.AguardandoAprovacao,
            PodeReprovar: cliente && o.Status == StatusOrdemServico.AguardandoAprovacao,
            PodeAvaliar: usuario.EhCliente && o.Status == StatusOrdemServico.Concluida && o.NotaAvaliacao == null,
            PodeEditarOrcamento: oficina && o.PodeAlterarOrcamento,
            PodeRefazerOrcamento: oficina && o.Status == StatusOrdemServico.Reprovada,
            PodeIniciar: oficina && o.Status == StatusOrdemServico.Aprovada,
            PodeConcluir: oficina && o.Status == StatusOrdemServico.EmExecucao);
    }

    public static PecaDto ParaDto(Peca p) => new(p.Id, p.Codigo, p.Descricao, p.PrecoVenda, p.QuantidadeEstoque);
}

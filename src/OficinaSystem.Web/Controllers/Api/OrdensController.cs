using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Application.OrdensServico;
using OficinaSystem.Contracts;

namespace OficinaSystem.Web.Controllers.Api;

/// <summary>
/// Ordens de serviço do usuário logado.
/// Cliente: vê as próprias O.S., aprova/reprova e avalia.
/// Mecânico: vê as O.S. atribuídas, monta o orçamento, inicia e conclui.
/// As permissões são conferidas na camada de aplicação (OrdemServicoService).
/// </summary>
[ApiController]
[Route("api/v1/ordens")]
[Produces("application/json")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class OrdensController : ControllerBase
{
    private readonly OrdemServicoService _ordens;
    private readonly IUsuarioAtual _usuario;

    public OrdensController(OrdemServicoService ordens, IUsuarioAtual usuario)
    {
        _ordens = ordens;
        _usuario = usuario;
    }

    /// <summary>Lista as O.S. visíveis para o usuário logado.</summary>
    [HttpGet]
    public async Task<List<OrdemServicoResumoDto>> Listar([FromQuery] string? busca) =>
        (await _ordens.ListarAsync(busca)).Select(Mapeamento.ParaResumo).ToList();

    /// <summary>Detalhe completo da O.S., com peças, linha do tempo e ações permitidas.</summary>
    [HttpGet("{id:int}")]
    public async Task<OrdemServicoDetalheDto> Obter(int id) => await Detalhe(id);

    // ===== Cliente =====

    /// <summary>Aprova o orçamento (as peças são baixadas do estoque).</summary>
    [HttpPost("{id:int}/aprovar")]
    public async Task<OrdemServicoDetalheDto> Aprovar(int id)
    {
        await _ordens.AprovarAsync(id);
        return await Detalhe(id);
    }

    /// <summary>Reprova o orçamento informando o motivo.</summary>
    [HttpPost("{id:int}/reprovar")]
    public async Task<OrdemServicoDetalheDto> Reprovar(int id, ReprovarRequest requisicao)
    {
        await _ordens.ReprovarAsync(id, requisicao.Justificativa);
        return await Detalhe(id);
    }

    /// <summary>Avalia o serviço concluído (nota de 1 a 5).</summary>
    [HttpPost("{id:int}/avaliacao")]
    public async Task<OrdemServicoDetalheDto> Avaliar(int id, AvaliacaoRequest requisicao)
    {
        await _ordens.AvaliarAsync(id, requisicao.Nota, requisicao.Comentario);
        return await Detalhe(id);
    }

    // ===== Mecânico =====

    /// <summary>Adiciona uma peça ao orçamento (confere o estoque).</summary>
    [HttpPost("{id:int}/pecas")]
    public async Task<OrdemServicoDetalheDto> AdicionarPeca(int id, AdicionarPecaRequest requisicao)
    {
        await _ordens.AdicionarPecaAsync(id, requisicao.PecaId, requisicao.Quantidade);
        return await Detalhe(id);
    }

    /// <summary>Remove uma peça do orçamento.</summary>
    [HttpDelete("{id:int}/pecas/{itemId:int}")]
    public async Task<OrdemServicoDetalheDto> RemoverPeca(int id, int itemId)
    {
        await _ordens.RemoverPecaAsync(id, itemId);
        return await Detalhe(id);
    }

    /// <summary>Lança diagnóstico e horas e envia o orçamento ao cliente.</summary>
    [HttpPut("{id:int}/orcamento")]
    public async Task<OrdemServicoDetalheDto> EnviarOrcamento(int id, OrcamentoRequest requisicao)
    {
        await _ordens.EnviarOrcamentoAsync(id, requisicao.Diagnostico, requisicao.HorasTrabalhadas);
        return await Detalhe(id);
    }

    /// <summary>Reabre uma O.S. reprovada para refazer o orçamento.</summary>
    [HttpPost("{id:int}/refazer-orcamento")]
    public async Task<OrdemServicoDetalheDto> RefazerOrcamento(int id)
    {
        await _ordens.RefazerOrcamentoAsync(id);
        return await Detalhe(id);
    }

    /// <summary>Inicia a execução de uma O.S. aprovada.</summary>
    [HttpPost("{id:int}/iniciar")]
    public async Task<OrdemServicoDetalheDto> Iniciar(int id)
    {
        await _ordens.IniciarExecucaoAsync(id);
        return await Detalhe(id);
    }

    /// <summary>Conclui uma O.S. em execução.</summary>
    [HttpPost("{id:int}/concluir")]
    public async Task<OrdemServicoDetalheDto> Concluir(int id)
    {
        await _ordens.ConcluirAsync(id);
        return await Detalhe(id);
    }

    private async Task<OrdemServicoDetalheDto> Detalhe(int id) =>
        Mapeamento.ParaDetalhe(await _ordens.ObterAsync(id), _usuario);
}

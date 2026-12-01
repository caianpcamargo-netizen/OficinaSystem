using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OficinaSystem.Application.Cadastros;
using OficinaSystem.Application.Common;
using OficinaSystem.Application.Estoque;
using OficinaSystem.Application.OrdensServico;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Enums;
using OficinaSystem.Web.Models;

namespace OficinaSystem.Web.Controllers;

// Telas da O.S. para Admin e Mecânico. O serviço garante que o mecânico só acesse as O.S. dele.
[Authorize(Roles = Perfis.Admin + "," + Perfis.Mecanico)]
public class OrdensServicosController : AppController
{
    private readonly OrdemServicoService _ordens;
    private readonly PecaService _pecas;
    private readonly VeiculoService _veiculos;
    private readonly MecanicoService _mecanicos;

    public OrdensServicosController(OrdemServicoService ordens, PecaService pecas, VeiculoService veiculos, MecanicoService mecanicos)
    {
        _ordens = ordens;
        _pecas = pecas;
        _veiculos = veiculos;
        _mecanicos = mecanicos;
    }

    public async Task<IActionResult> Index(string? busca, StatusOrdemServico? status)
    {
        ViewBag.Busca = busca;
        ViewBag.Status = status;
        return View(await _ordens.ListarAsync(busca, status));
    }

    public async Task<IActionResult> Details(int id) => View(await _ordens.ObterAsync(id));

    // ===== Abertura (Admin) =====

    [Authorize(Roles = Perfis.Admin)]
    public async Task<IActionResult> Create()
    {
        await CarregarListasAsync(null);
        return View(new OrdemServicoFormViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Perfis.Admin)]
    public async Task<IActionResult> Create(OrdemServicoFormViewModel form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var ordem = await _ordens.AbrirAsync(form.VeiculoId!.Value, form.ProprietarioId!.Value, form.MecanicoId, form.DescricaoProblema);
                Sucesso($"Ordem de serviço #{ordem.Id} aberta com sucesso!");
                return RedirectToAction(nameof(Details), new { id = ordem.Id });
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarListasAsync(form.VeiculoId);
        return View(form);
    }

    [Authorize(Roles = Perfis.Admin)]
    public async Task<IActionResult> Edit(int id)
    {
        var ordem = await _ordens.ObterAsync(id);
        if (!ordem.PodeEditarAbertura)
        {
            Erro("Os dados da abertura só podem ser alterados enquanto a O.S. está aberta ou reprovada.");
            return RedirectToAction(nameof(Details), new { id });
        }

        await CarregarListasAsync(ordem.VeiculoId);
        return View(new OrdemServicoFormViewModel
        {
            Id = ordem.Id,
            VeiculoId = ordem.VeiculoId,
            ProprietarioId = ordem.ProprietarioId,
            MecanicoId = ordem.MecanicoId,
            DescricaoProblema = ordem.DescricaoProblema
        });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Perfis.Admin)]
    public async Task<IActionResult> Edit(int id, OrdemServicoFormViewModel form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _ordens.AtualizarAberturaAsync(id, form.VeiculoId!.Value, form.ProprietarioId!.Value, form.MecanicoId, form.DescricaoProblema);
                Sucesso("Alterações salvas.");
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        form.Id = id;
        await CarregarListasAsync(form.VeiculoId);
        return View(form);
    }

    // ===== Diagnóstico / orçamento (Admin ou mecânico responsável) =====

    public async Task<IActionResult> Diagnostico(int id)
    {
        var ordem = await _ordens.ObterAsync(id);
        if (!ordem.PodeAlterarOrcamento)
        {
            Erro("Esta O.S. não está mais em fase de diagnóstico.");
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(new DiagnosticoViewModel
        {
            Ordem = ordem,
            PecasDisponiveis = await _pecas.ListarAsync(apenasAtivas: true),
            Input = new DiagnosticoInput { Id = id, Diagnostico = ordem.DiagnosticoResponsavel, HorasTrabalhadas = ordem.HorasTrabalhadas }
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Diagnostico(int id, [Bind(Prefix = "Input")] DiagnosticoInput input)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _ordens.EnviarOrcamentoAsync(id, input.Diagnostico, input.HorasTrabalhadas);
                Sucesso("Orçamento enviado! Aguardando aprovação do cliente.");
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        return View(new DiagnosticoViewModel
        {
            Ordem = await _ordens.ObterAsync(id),
            PecasDisponiveis = await _pecas.ListarAsync(apenasAtivas: true),
            Input = input
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarPeca(int ordemServicoId, int pecaId, int quantidade)
    {
        var peca = await _ordens.AdicionarPecaAsync(ordemServicoId, pecaId, quantidade);
        Sucesso($"Peça \"{peca.Descricao}\" adicionada ({quantidade}x).");
        return RedirectToAction(nameof(Diagnostico), new { id = ordemServicoId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverPeca(int ordemServicoId, int itemId)
    {
        var item = await _ordens.RemoverPecaAsync(ordemServicoId, itemId);
        Sucesso($"Peça \"{item.Peca?.Descricao}\" removida.");
        return RedirectToAction(nameof(Diagnostico), new { id = ordemServicoId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RefazerOrcamento(int id)
    {
        await _ordens.RefazerOrcamentoAsync(id);
        Sucesso("O.S. reaberta para refazer o orçamento.");
        return RedirectToAction(nameof(Diagnostico), new { id });
    }

    // ===== Decisão do cliente registrada pela administração (ex.: aprovação por telefone) =====

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Perfis.Admin)]
    public async Task<IActionResult> Aprovar(int id)
    {
        await _ordens.AprovarAsync(id);
        Sucesso("Orçamento aprovado! As peças foram baixadas do estoque.");
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Perfis.Admin)]
    public async Task<IActionResult> Reprovar(int id, string? justificativa)
    {
        await _ordens.ReprovarAsync(id, justificativa);
        Sucesso("Orçamento reprovado. O mecânico pode refazer o orçamento ou a O.S. pode ser cancelada.");
        return RedirectToAction(nameof(Details), new { id });
    }

    // ===== Execução =====

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> IniciarExecucao(int id)
    {
        await _ordens.IniciarExecucaoAsync(id);
        Sucesso("Execução iniciada.");
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Concluir(int id)
    {
        await _ordens.ConcluirAsync(id);
        Sucesso("O.S. concluída!");
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Perfis.Admin)]
    public async Task<IActionResult> Cancelar(int id)
    {
        await _ordens.CancelarAsync(id);
        Sucesso("O.S. cancelada. Se havia peças baixadas, elas voltaram para o estoque.");
        return RedirectToAction(nameof(Details), new { id });
    }

    // ===== Exclusão (Admin; só O.S. que nunca movimentou estoque) =====

    [Authorize(Roles = Perfis.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var ordem = await _ordens.ObterAsync(id);
        if (!ordem.PodeExcluir)
        {
            Erro("Esta O.S. já movimentou o estoque e não pode ser excluída. Use o cancelamento.");
            return RedirectToAction(nameof(Details), new { id });
        }
        return View(ordem);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = Perfis.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _ordens.ExcluirAsync(id);
        Sucesso($"O.S. #{id} excluída.");
        return RedirectToAction(nameof(Index));
    }

    // Usado pelo formulário: ao escolher o veículo, carrega os proprietários vinculados
    [HttpGet, Authorize(Roles = Perfis.Admin)]
    public async Task<IActionResult> ProprietariosPorVeiculo(int veiculoId)
    {
        var proprietarios = await _ordens.ProprietariosDoVeiculoAsync(veiculoId);
        return Json(proprietarios.Select(p => new { id = p.Id, nome = p.NomeExibicao }));
    }

    private async Task CarregarListasAsync(int? veiculoId)
    {
        var veiculos = await _veiculos.ListarAtivosAsync();
        ViewBag.Veiculos = new SelectList(veiculos.Select(v => new { v.Id, Texto = $"{v.Placa} · {v.Marca} {v.Modelo}" }), "Id", "Texto");
        ViewBag.Mecanicos = new SelectList(await _mecanicos.ListarAtivosAsync(), "Id", "Nome");

        var proprietarios = veiculoId.HasValue
            ? await _ordens.ProprietariosDoVeiculoAsync(veiculoId.Value)
            : new();
        ViewBag.Proprietarios = new SelectList(proprietarios.Select(p => new { p.Id, Nome = p.NomeExibicao }), "Id", "Nome");
    }
}

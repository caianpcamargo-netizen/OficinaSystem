using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OficinaSystem.Application.Cadastros;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Web.Controllers;

[Authorize(Roles = Perfis.Admin)]
public class VeiculosController : AppController
{
    private readonly VeiculoService _service;
    private readonly ProprietarioService _proprietarios;

    public VeiculosController(VeiculoService service, ProprietarioService proprietarios)
    {
        _service = service;
        _proprietarios = proprietarios;
    }

    public async Task<IActionResult> Index(string? busca)
    {
        ViewBag.Busca = busca;
        return View(await _service.ListarAsync(busca));
    }

    public async Task<IActionResult> Details(int id)
    {
        var veiculo = await _service.ObterAsync(id);
        var vinculados = veiculo.ProprietariosVinculados.Select(v => v.ProprietarioId).ToHashSet();
        var disponiveis = (await _proprietarios.ListarAtivosAsync()).Where(p => !vinculados.Contains(p.Id));
        ViewBag.ProprietariosDisponiveis = new SelectList(disponiveis.Select(p => new { p.Id, Nome = p.NomeExibicao }), "Id", "Nome");
        return View(veiculo);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarProprietariosAsync(null);
        return View(new Veiculo { Ano = DateTime.Today.Year });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Placa,Modelo,Marca,Ano")] Veiculo veiculo, int? proprietarioId)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.CriarAsync(veiculo, proprietarioId);
                Sucesso($"Veículo {veiculo.Placa} cadastrado.");
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarProprietariosAsync(proprietarioId);
        return View(veiculo);
    }

    public async Task<IActionResult> Edit(int id) => View(await _service.ObterAsync(id));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Placa,Modelo,Marca,Ano,Ativo")] Veiculo dados)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.AtualizarAsync(id, dados);
                Sucesso("Veículo atualizado.");
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        dados.Id = id;
        return View(dados);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> VincularProprietario(int veiculoId, int proprietarioId)
    {
        await _service.VincularProprietarioAsync(veiculoId, proprietarioId);
        Sucesso("Proprietário vinculado ao veículo.");
        return RedirectToAction(nameof(Details), new { id = veiculoId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DesvincularProprietario(int veiculoId, int proprietarioId)
    {
        await _service.DesvincularProprietarioAsync(veiculoId, proprietarioId);
        Sucesso("Vínculo removido.");
        return RedirectToAction(nameof(Details), new { id = veiculoId });
    }

    public async Task<IActionResult> Delete(int id) => View(await _service.ObterAsync(id));

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _service.ExcluirAsync(id))
            Sucesso("Veículo excluído.");
        else
            Aviso("O veículo possui ordens de serviço no histórico, então foi inativado.");

        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarProprietariosAsync(int? selecionado)
    {
        var proprietarios = await _proprietarios.ListarAtivosAsync();
        ViewBag.Proprietarios = new SelectList(proprietarios.Select(p => new { p.Id, Nome = p.NomeExibicao }), "Id", "Nome", selecionado);
    }
}

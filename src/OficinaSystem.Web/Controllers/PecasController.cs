using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaSystem.Application.Common;
using OficinaSystem.Application.Estoque;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Web.Controllers;

[Authorize(Roles = Perfis.Admin)]
public class PecasController : AppController
{
    private readonly PecaService _pecas;
    private readonly EstoqueService _estoque;

    public PecasController(PecaService pecas, EstoqueService estoque)
    {
        _pecas = pecas;
        _estoque = estoque;
    }

    public async Task<IActionResult> Index(string? busca, bool abaixoMinimo = false)
    {
        var pecas = await _pecas.ListarAsync(busca);
        if (abaixoMinimo)
            pecas = pecas.Where(p => p.Ativo && p.EstoqueBaixo).ToList();

        ViewBag.Busca = busca;
        ViewBag.AbaixoMinimo = abaixoMinimo;
        return View(pecas);
    }

    public async Task<IActionResult> Details(int id)
    {
        var peca = await _pecas.ObterAsync(id);
        ViewBag.Movimentacoes = await _estoque.ListarMovimentacoesAsync(id, 50);
        return View(peca);
    }

    public IActionResult Create() => View(new Peca());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Codigo,Descricao,PrecoCusto,MargemLucro,EstoqueMinimo")] Peca peca, int estoqueInicial)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _pecas.CriarAsync(peca, estoqueInicial);
                Sucesso($"Peça {peca.Codigo} cadastrada.");
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        ViewBag.EstoqueInicial = estoqueInicial;
        return View(peca);
    }

    public async Task<IActionResult> Edit(int id) => View(await _pecas.ObterAsync(id));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Codigo,Descricao,PrecoCusto,MargemLucro,EstoqueMinimo,Ativo")] Peca dados)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _pecas.AtualizarAsync(id, dados.Codigo, dados.Descricao, dados.PrecoCusto, dados.MargemLucro, dados.EstoqueMinimo, dados.Ativo);
                Sucesso("Peça atualizada. Orçamentos já enviados mantêm o preço da época.");
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        // Recarrega a peça original para exibir o saldo atual
        var original = await _pecas.ObterAsync(id);
        ViewBag.SaldoAtual = original.QuantidadeEstoque;
        dados.Id = id;
        return View(dados);
    }

    public async Task<IActionResult> Delete(int id) => View(await _pecas.ObterAsync(id));

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _pecas.ExcluirAsync(id))
            Sucesso("Peça excluída.");
        else
            Aviso("A peça possui histórico (O.S. ou movimentações de estoque), então foi inativada.");

        return RedirectToAction(nameof(Index));
    }
}

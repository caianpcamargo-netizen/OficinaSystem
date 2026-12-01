using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OficinaSystem.Application.Common;
using OficinaSystem.Application.Estoque;
using OficinaSystem.Domain.Common;
using OficinaSystem.Web.Models;

namespace OficinaSystem.Web.Controllers;

// Controle de estoque: visão geral, entrada de mercadoria e ajuste de inventário
[Authorize(Roles = Perfis.Admin)]
public class EstoqueController : AppController
{
    private readonly EstoqueService _estoque;
    private readonly PecaService _pecas;

    public EstoqueController(EstoqueService estoque, PecaService pecas)
    {
        _estoque = estoque;
        _pecas = pecas;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Resumo = await _estoque.ObterResumoAsync();
        ViewBag.AbaixoMinimo = await _estoque.PecasAbaixoDoMinimoAsync();
        return View(await _estoque.ListarMovimentacoesAsync(limite: 30));
    }

    public async Task<IActionResult> Entrada(int? pecaId)
    {
        await CarregarPecasAsync(pecaId);
        var input = new EntradaEstoqueInput { PecaId = pecaId };
        if (pecaId.HasValue)
            input.CustoUnitario = (await _pecas.ObterAsync(pecaId.Value)).PrecoCusto;
        return View(input);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Entrada(EntradaEstoqueInput input)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _estoque.RegistrarEntradaAsync(input.PecaId!.Value, input.Quantidade, input.CustoUnitario, input.Observacao);
                Sucesso("Entrada registrada. Saldo e custo médio da peça foram atualizados.");
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarPecasAsync(input.PecaId);
        return View(input);
    }

    public async Task<IActionResult> Ajuste(int? pecaId)
    {
        await CarregarPecasAsync(pecaId);
        var input = new AjusteEstoqueInput { PecaId = pecaId };
        if (pecaId.HasValue)
            input.SaldoContado = (await _pecas.ObterAsync(pecaId.Value)).QuantidadeEstoque;
        return View(input);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ajuste(AjusteEstoqueInput input)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _estoque.AjustarInventarioAsync(input.PecaId!.Value, input.SaldoContado, input.Observacao);
                Sucesso("Inventário ajustado.");
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarPecasAsync(input.PecaId);
        return View(input);
    }

    private async Task CarregarPecasAsync(int? selecionada)
    {
        var pecas = await _pecas.ListarAsync(apenasAtivas: true);
        ViewBag.Pecas = new SelectList(
            pecas.Select(p => new { p.Id, Texto = $"{p.Codigo} · {p.Descricao} (saldo: {p.QuantidadeEstoque})" }),
            "Id", "Texto", selecionada);
    }
}

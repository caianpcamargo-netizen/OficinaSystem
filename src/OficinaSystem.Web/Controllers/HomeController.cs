using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Application.Analise;
using OficinaSystem.Application.Estoque;
using OficinaSystem.Application.OrdensServico;
using OficinaSystem.Web.Models;

namespace OficinaSystem.Web.Controllers;

public class HomeController : AppController
{
    private readonly IUsuarioAtual _usuario;
    private readonly AnaliseService _analise;
    private readonly EstoqueService _estoque;
    private readonly OrdemServicoService _ordens;

    public HomeController(IUsuarioAtual usuario, AnaliseService analise, EstoqueService estoque, OrdemServicoService ordens)
    {
        _usuario = usuario;
        _analise = analise;
        _estoque = estoque;
        _ordens = ordens;
    }

    // Cada perfil cai na sua tela inicial
    public async Task<IActionResult> Index()
    {
        if (_usuario.EhCliente)
            return RedirectToAction("MinhasOS", "Cliente");
        if (_usuario.EhMecanico)
            return RedirectToAction("MinhasOS", "Mecanico");
        if (!_usuario.EhAdmin)
            return Forbid();

        var resultadoMensal = await _analise.ResultadoPorMesAsync();
        var previsao = AnaliseService.PreverProximoMes(resultadoMensal);

        var modelo = new DashboardViewModel
        {
            Resumo = await _analise.ObterResumoAsync(),
            Estoque = await _estoque.ObterResumoAsync(),
            ResultadoMensal = resultadoMensal,
            OrdensPorStatus = await _analise.OrdensPorStatusAsync(),
            PecasMaisUsadas = await _analise.PecasMaisUsadasAsync(),
            ProdutividadeMecanicos = await _analise.ProdutividadeMecanicosAsync(),
            PecasAbaixoMinimo = (await _estoque.PecasAbaixoDoMinimoAsync()).Take(5).ToList(),
            UltimasOrdens = (await _ordens.ListarAsync()).Take(5).ToList(),
            Previsao = previsao,
            Meta = AnaliseService.MetaProximoMes(previsao),
            MesesComReceita = resultadoMensal.Count(m => m.Receita > 0)
        };

        return View(modelo);
    }

    [AllowAnonymous]
    public IActionResult Privacy() => View();

    [AllowAnonymous]
    public IActionResult CodigoStatus(int codigo)
    {
        ViewBag.Codigo = codigo;
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaSystem.Application.Cadastros;
using OficinaSystem.Application.Common;
using OficinaSystem.Application.OrdensServico;

namespace OficinaSystem.Web.Controllers;

// Portal do mecânico: lista as O.S. atribuídas a ele
[Authorize(Roles = Perfis.Mecanico)]
public class MecanicoController : AppController
{
    private readonly OrdemServicoService _ordens;
    private readonly MecanicoService _mecanicos;

    public MecanicoController(OrdemServicoService ordens, MecanicoService mecanicos)
    {
        _ordens = ordens;
        _mecanicos = mecanicos;
    }

    public async Task<IActionResult> MinhasOS()
    {
        var mecanico = await _mecanicos.ObterDoUsuarioAtualAsync();
        if (mecanico == null)
            ViewBag.Mensagem = "Seu cadastro ainda não foi vinculado. Entre em contato com a administração.";

        ViewBag.NomeMecanico = mecanico?.Nome;
        return View(await _ordens.ListarAsync());
    }
}

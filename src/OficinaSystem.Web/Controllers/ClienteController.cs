using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaSystem.Application.Cadastros;
using OficinaSystem.Application.Common;
using OficinaSystem.Application.OrdensServico;

namespace OficinaSystem.Web.Controllers;

// Portal do cliente: acompanha as próprias O.S., aprova/reprova orçamentos e avalia o serviço
[Authorize(Roles = Perfis.Cliente)]
public class ClienteController : AppController
{
    private readonly OrdemServicoService _ordens;
    private readonly ProprietarioService _proprietarios;

    public ClienteController(OrdemServicoService ordens, ProprietarioService proprietarios)
    {
        _ordens = ordens;
        _proprietarios = proprietarios;
    }

    public async Task<IActionResult> MinhasOS()
    {
        var proprietario = await _proprietarios.ObterDoUsuarioAtualAsync();
        if (proprietario == null)
            ViewBag.Mensagem = "Seu cadastro ainda não foi vinculado. Entre em contato com a oficina.";

        ViewBag.NomeCliente = proprietario?.NomeExibicao;
        return View(await _ordens.ListarAsync());
    }

    public async Task<IActionResult> Detalhes(int id) => View(await _ordens.ObterAsync(id));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Aprovar(int id)
    {
        await _ordens.AprovarAsync(id);
        Sucesso("Orçamento aprovado! A oficina já pode executar o serviço.");
        return RedirectToAction(nameof(Detalhes), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reprovar(int id, string? justificativa)
    {
        await _ordens.ReprovarAsync(id, justificativa);
        Sucesso("Orçamento reprovado. A oficina vai refazer o orçamento ou cancelar a O.S.");
        return RedirectToAction(nameof(Detalhes), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Avaliar(int id, int nota, string? comentario)
    {
        await _ordens.AvaliarAsync(id, nota, comentario);
        Sucesso("Obrigado pela sua avaliação!");
        return RedirectToAction(nameof(Detalhes), new { id });
    }
}

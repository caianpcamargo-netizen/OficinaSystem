using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaSystem.Application.Cadastros;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Web.Controllers;

[Authorize(Roles = Perfis.Admin)]
public class ProprietariosController : AppController
{
    private readonly ProprietarioService _service;

    public ProprietariosController(ProprietarioService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index(string? busca)
    {
        ViewBag.Busca = busca;
        return View(await _service.ListarAsync(busca));
    }

    public async Task<IActionResult> Details(int id)
    {
        var proprietario = await _service.ObterAsync(id);
        ViewBag.EmailVinculado = await _service.ObterEmailAsync(proprietario);
        return View(proprietario);
    }

    public IActionResult Create() => View(new Proprietario());

    // Cria o proprietário E o login de acesso (perfil Cliente)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nome,NomeSocial,CPF,Contato,Ativo,ConsentimentoLgpd")] Proprietario proprietario,
        string? email, string? senha)
    {
        ValidarAcesso(email, senha);

        if (ModelState.IsValid)
        {
            try
            {
                await _service.CriarAsync(proprietario, email!, senha!);
                Sucesso($"Proprietário cadastrado! Login: {email}");
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        ViewBag.Email = email;
        return View(proprietario);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var proprietario = await _service.ObterAsync(id);
        ViewBag.EmailVinculado = await _service.ObterEmailAsync(proprietario);
        return View(proprietario);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,NomeSocial,CPF,Contato,Ativo,ConsentimentoLgpd")] Proprietario dados)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.AtualizarAsync(id, dados);
                Sucesso("Proprietário atualizado.");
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

    public async Task<IActionResult> Delete(int id) => View(await _service.ObterAsync(id));

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _service.ExcluirAsync(id))
            Sucesso("Proprietário e login excluídos.");
        else
            Aviso("O proprietário possui ordens de serviço no histórico, então foi inativado e o login bloqueado.");

        return RedirectToAction(nameof(Index));
    }

    private void ValidarAcesso(string? email, string? senha)
    {
        if (string.IsNullOrWhiteSpace(email))
            ModelState.AddModelError("Email", "O e-mail de acesso é obrigatório.");
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 8)
            ModelState.AddModelError("Senha", "A senha deve ter no mínimo 8 caracteres, com letras e números.");
    }
}

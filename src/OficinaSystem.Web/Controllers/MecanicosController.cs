using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaSystem.Application.Cadastros;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Web.Controllers;

[Authorize(Roles = Perfis.Admin)]
public class MecanicosController : AppController
{
    private readonly MecanicoService _service;

    public MecanicosController(MecanicoService service)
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
        var mecanico = await _service.ObterAsync(id);
        ViewBag.EmailVinculado = await _service.ObterEmailAsync(mecanico);
        return View(mecanico);
    }

    public IActionResult Create() => View(new Mecanico());

    // Cria o mecânico E o login de acesso (perfil Mecanico)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Especialidade,ValorHora")] Mecanico mecanico, string? email, string? senha)
    {
        if (string.IsNullOrWhiteSpace(email))
            ModelState.AddModelError("Email", "O e-mail de acesso é obrigatório.");
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 8)
            ModelState.AddModelError("Senha", "A senha deve ter no mínimo 8 caracteres, com letras e números.");

        if (ModelState.IsValid)
        {
            try
            {
                await _service.CriarAsync(mecanico, email!, senha!);
                Sucesso($"Mecânico cadastrado! Login: {email}");
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        ViewBag.Email = email;
        return View(mecanico);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var mecanico = await _service.ObterAsync(id);
        ViewBag.EmailVinculado = await _service.ObterEmailAsync(mecanico);
        return View(mecanico);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Especialidade,ValorHora,Ativo")] Mecanico dados)
    {
        if (ModelState.IsValid)
        {
            await _service.AtualizarAsync(id, dados);
            Sucesso("Mecânico atualizado. O novo valor/hora vale para os próximos orçamentos.");
            return RedirectToAction(nameof(Index));
        }

        dados.Id = id;
        return View(dados);
    }

    public async Task<IActionResult> Delete(int id) => View(await _service.ObterAsync(id));

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _service.ExcluirAsync(id))
            Sucesso("Mecânico e login excluídos.");
        else
            Aviso("O mecânico possui ordens de serviço no histórico, então foi inativado e o login bloqueado.");

        return RedirectToAction(nameof(Index));
    }
}

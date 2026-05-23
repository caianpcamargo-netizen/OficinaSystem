using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Data;
using OficinaSystem.Models;

namespace OficinaSystem.Controllers
{
    [Authorize(Roles = "Cliente")]
    public class ClienteController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ClienteController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Lista as O.S. do cliente logado
        public async Task<IActionResult> MinhasOS()
        {
            var userId = _userManager.GetUserId(User);
            var proprietario = await _context.Proprietarios.FirstOrDefaultAsync(p => p.UserId == userId);

            if (proprietario == null)
            {
                ViewBag.Mensagem = "Seu cadastro ainda não foi vinculado. Entre em contato com a oficina.";
                return View(new List<OrdemServico>());
            }

            var ordens = await _context.OrdensServicos
                .Include(o => o.Veiculo).Include(o => o.Mecanico).Include(o => o.Proprietario)
                .Include(o => o.PecasUsadas!).ThenInclude(pu => pu.Peca)
                .Where(o => o.ProprietarioId == proprietario.Id)
                .OrderByDescending(o => o.DataAbertura)
                .ToListAsync();

            ViewBag.NomeCliente = proprietario.Nome;
            return View(ordens);
        }

        // Detalhe de uma O.S. dele
        public async Task<IActionResult> Detalhes(int id)
        {
            var userId = _userManager.GetUserId(User);
            var proprietario = await _context.Proprietarios.FirstOrDefaultAsync(p => p.UserId == userId);
            if (proprietario == null) return Forbid();

            var ordem = await _context.OrdensServicos
                .Include(o => o.Veiculo).Include(o => o.Mecanico).Include(o => o.Proprietario)
                .Include(o => o.PecasUsadas!).ThenInclude(pu => pu.Peca)
                .FirstOrDefaultAsync(o => o.Id == id && o.ProprietarioId == proprietario.Id);

            if (ordem == null) return NotFound();

            return View(ordem);
        }

        // Aprovar orçamento
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Aprovar(int id)
        {
            var userId = _userManager.GetUserId(User);
            var proprietario = await _context.Proprietarios.FirstOrDefaultAsync(p => p.UserId == userId);
            if (proprietario == null) return Forbid();

            var ordem = await _context.OrdensServicos
                .FirstOrDefaultAsync(o => o.Id == id && o.ProprietarioId == proprietario.Id);
            if (ordem == null) return NotFound();

            if (ordem.Status != StatusOrdemServico.AguardandoAprovacao)
            {
                TempData["Erro"] = "Esta O.S. não está aguardando aprovação.";
                return RedirectToAction(nameof(Detalhes), new { id });
            }

            ordem.Status = StatusOrdemServico.Aprovada;
            ordem.JustificativaReprovacao = null;
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Orçamento aprovado! A oficina irá executar o serviço.";
            return RedirectToAction(nameof(Detalhes), new { id });
        }

        // Reprovar orçamento com justificativa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reprovar(int id, string justificativa)
        {
            var userId = _userManager.GetUserId(User);
            var proprietario = await _context.Proprietarios.FirstOrDefaultAsync(p => p.UserId == userId);
            if (proprietario == null) return Forbid();

            var ordem = await _context.OrdensServicos
                .FirstOrDefaultAsync(o => o.Id == id && o.ProprietarioId == proprietario.Id);
            if (ordem == null) return NotFound();

            if (ordem.Status != StatusOrdemServico.AguardandoAprovacao)
            {
                TempData["Erro"] = "Esta O.S. não está aguardando aprovação.";
                return RedirectToAction(nameof(Detalhes), new { id });
            }

            if (string.IsNullOrWhiteSpace(justificativa))
            {
                TempData["Erro"] = "A justificativa da reprovação é obrigatória.";
                return RedirectToAction(nameof(Detalhes), new { id });
            }

            ordem.Status = StatusOrdemServico.Reprovada;
            ordem.JustificativaReprovacao = justificativa;
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Orçamento reprovado. A oficina irá refazer ou cancelar.";
            return RedirectToAction(nameof(Detalhes), new { id });
        }
    }
}
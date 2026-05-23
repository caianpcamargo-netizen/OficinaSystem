using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Data;
using OficinaSystem.Models;

namespace OficinaSystem.Controllers
{
    [Authorize(Roles = "Mecanico")]
    public class MecanicoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public MecanicoController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> MinhasOS()
        {
            var userId = _userManager.GetUserId(User);
            var mecanico = await _context.Mecanicos.FirstOrDefaultAsync(m => m.UserId == userId);

            if (mecanico == null)
            {
                ViewBag.Mensagem = "Seu cadastro ainda não foi vinculado. Entre em contato com a administração.";
                return View(new List<OrdemServico>());
            }

            var ordens = await _context.OrdensServicos
                .Include(o => o.Veiculo).Include(o => o.Proprietario).Include(o => o.Mecanico)
                .Include(o => o.PecasUsadas!).ThenInclude(pu => pu.Peca)
                .Where(o => o.MecanicoId == mecanico.Id)
                .OrderByDescending(o => o.DataAbertura)
                .ToListAsync();

            ViewBag.NomeMecanico = mecanico.Nome;
            return View(ordens);
        }
    }
}
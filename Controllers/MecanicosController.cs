using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Data;
using OficinaSystem.Models;

namespace OficinaSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MecanicosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public MecanicosController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string busca)
        {
            var query = _context.Mecanicos.AsQueryable();

            if (!string.IsNullOrEmpty(busca))
            {
                query = query.Where(m =>
                    (m.Nome != null && m.Nome.Contains(busca)) ||
                    (m.Especialidade != null && m.Especialidade.Contains(busca)));
            }

            ViewBag.Busca = busca;
            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var mecanico = await _context.Mecanicos.FirstOrDefaultAsync(m => m.Id == id);
            return mecanico == null ? NotFound() : View(mecanico);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Mecanico mecanico, string Email, string Senha)
        {
            if (string.IsNullOrWhiteSpace(Email))
                ModelState.AddModelError("Email", "O e-mail de acesso é obrigatório.");
            if (string.IsNullOrWhiteSpace(Senha) || Senha.Length < 6)
                ModelState.AddModelError("Senha", "A senha deve ter no mínimo 6 caracteres.");

            if (ModelState.IsValid)
            {
                var existente = await _userManager.FindByEmailAsync(Email);
                if (existente != null)
                {
                    ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
                    return View(mecanico);
                }

                var novoUser = new IdentityUser
                {
                    UserName = Email,
                    Email = Email,
                    EmailConfirmed = true
                };
                var result = await _userManager.CreateAsync(novoUser, Senha);
                if (!result.Succeeded)
                {
                    foreach (var err in result.Errors)
                        ModelState.AddModelError("", err.Description);
                    return View(mecanico);
                }

                await _userManager.AddToRoleAsync(novoUser, "Mecanico");

                mecanico.UserId = novoUser.Id;
                _context.Add(mecanico);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = $"Mecânico cadastrado! Login: {Email}";
                return RedirectToAction(nameof(Index));
            }
            return View(mecanico);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var mecanico = await _context.Mecanicos.FindAsync(id);
            if (mecanico == null) return NotFound();

            if (!string.IsNullOrEmpty(mecanico.UserId))
            {
                var user = await _userManager.FindByIdAsync(mecanico.UserId);
                ViewBag.EmailVinculado = user?.Email;
            }

            return View(mecanico);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Mecanico mecanico)
        {
            if (id != mecanico.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(mecanico);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Mecânico atualizado.";
                return RedirectToAction(nameof(Index));
            }
            return View(mecanico);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var mecanico = await _context.Mecanicos.FirstOrDefaultAsync(m => m.Id == id);
            return mecanico == null ? NotFound() : View(mecanico);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mecanico = await _context.Mecanicos.FindAsync(id);
            if (mecanico != null)
            {
                if (!string.IsNullOrEmpty(mecanico.UserId))
                {
                    var user = await _userManager.FindByIdAsync(mecanico.UserId);
                    if (user != null) await _userManager.DeleteAsync(user);
                }
                _context.Mecanicos.Remove(mecanico);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
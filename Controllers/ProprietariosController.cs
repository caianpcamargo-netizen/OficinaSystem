using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Data;
using OficinaSystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace OficinaSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProprietariosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ProprietariosController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Proprietarios
        public async Task<IActionResult> Index(string busca)
        {
            var query = _context.Proprietarios.AsQueryable();

            if (!string.IsNullOrEmpty(busca))
            {
                query = query.Where(p =>
                    (p.Nome != null && p.Nome.Contains(busca)) ||
                    (p.CPF != null && p.CPF.Contains(busca)) ||
                    (p.Contato != null && p.Contato.Contains(busca)));
            }

            ViewBag.Busca = busca;
            return View(await query.ToListAsync());
        }

        // GET: Proprietarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var proprietario = await _context.Proprietarios.FirstOrDefaultAsync(m => m.Id == id);
            if (proprietario == null) return NotFound();

            return View(proprietario);
        }

        // GET: Proprietarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Proprietarios/Create
        // Cria o Proprietário E o login no Identity ao mesmo tempo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Proprietario proprietario, string Email, string Senha)
        {
            if (string.IsNullOrWhiteSpace(Email))
                ModelState.AddModelError("Email", "O e-mail de acesso é obrigatório.");
            if (string.IsNullOrWhiteSpace(Senha) || Senha.Length < 6)
                ModelState.AddModelError("Senha", "A senha deve ter no mínimo 6 caracteres.");

            if (ModelState.IsValid)
            {
                // Verifica se o email já está em uso
                var existente = await _userManager.FindByEmailAsync(Email);
                if (existente != null)
                {
                    ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
                    return View(proprietario);
                }

                // Cria o usuário Identity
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
                    return View(proprietario);
                }

                // Adiciona à role Cliente
                await _userManager.AddToRoleAsync(novoUser, "Cliente");

                // Vincula no Proprietario
                proprietario.UserId = novoUser.Id;
                _context.Add(proprietario);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = $"Proprietário cadastrado! Login: {Email}";
                return RedirectToAction(nameof(Index));
            }

            return View(proprietario);
        }

        // GET: Proprietarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var proprietario = await _context.Proprietarios.FindAsync(id);
            if (proprietario == null) return NotFound();

            // Pega o e-mail vinculado pra exibir
            if (!string.IsNullOrEmpty(proprietario.UserId))
            {
                var user = await _userManager.FindByIdAsync(proprietario.UserId);
                ViewBag.EmailVinculado = user?.Email;
            }

            return View(proprietario);
        }

        // POST: Proprietarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Proprietario proprietario)
        {
            if (id != proprietario.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(proprietario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Proprietarios.Any(e => e.Id == proprietario.Id)) return NotFound();
                    throw;
                }
                TempData["Sucesso"] = "Proprietário atualizado.";
                return RedirectToAction(nameof(Index));
            }
            return View(proprietario);
        }

        // GET: Proprietarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var proprietario = await _context.Proprietarios.FirstOrDefaultAsync(m => m.Id == id);
            if (proprietario == null) return NotFound();

            return View(proprietario);
        }

        // POST: Proprietarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proprietario = await _context.Proprietarios.FindAsync(id);
            if (proprietario != null)
            {
                // Remove o login vinculado se houver
                if (!string.IsNullOrEmpty(proprietario.UserId))
                {
                    var user = await _userManager.FindByIdAsync(proprietario.UserId);
                    if (user != null) await _userManager.DeleteAsync(user);
                }

                _context.Proprietarios.Remove(proprietario);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
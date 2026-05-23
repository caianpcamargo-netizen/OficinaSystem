using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Data;
using OficinaSystem.Models;

namespace OficinaSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PecasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PecasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: PECAS
        public async Task<IActionResult> Index(string busca)
        {
            var query = _context.Pecas.AsQueryable();

            if (!string.IsNullOrEmpty(busca))
            {
                query = query.Where(p =>
                    p.Codigo.Contains(busca) ||
                    p.Descricao.Contains(busca));
            }

            ViewBag.Busca = busca;
            return View(await query.ToListAsync());
        }

        // GET: PECAS/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var peca = await _context.Pecas.FirstOrDefaultAsync(m => m.Id == id);
            if (peca == null) return NotFound();

            return View(peca);
        }

        // GET: PECAS/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PECAS/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Codigo,Descricao,PrecoCusto")] Peca peca)
        {
            if (ModelState.IsValid)
            {
                _context.Add(peca);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(peca);
        }

        // GET: PECAS/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var peca = await _context.Pecas.FindAsync(id);
            if (peca == null) return NotFound();

            return View(peca);
        }

        // POST: PECAS/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Codigo,Descricao,PrecoCusto")] Peca peca)
        {
            if (id != peca.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(peca);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PecaExists(peca.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(peca);
        }

        // GET: PECAS/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var peca = await _context.Pecas.FirstOrDefaultAsync(m => m.Id == id);
            if (peca == null) return NotFound();

            return View(peca);
        }

        // POST: PECAS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var peca = await _context.Pecas.FindAsync(id);
            if (peca != null)
            {
                _context.Pecas.Remove(peca);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PecaExists(int id)
        {
            return _context.Pecas.Any(e => e.Id == id);
        }
    }
}
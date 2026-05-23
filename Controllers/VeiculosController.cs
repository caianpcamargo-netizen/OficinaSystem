using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Data;
using OficinaSystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace OficinaSystem.Controllers
{   
    [Authorize(Roles = "Admin")]
    public class VeiculosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VeiculosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Veiculos
        public async Task<IActionResult> Index(string busca)
        {
            var query = _context.Veiculos
                .Include(v => v.ProprietariosVinculados!)
                .ThenInclude(pv => pv.Proprietario)
                .AsQueryable();

            if (!string.IsNullOrEmpty(busca))
            {
                query = query.Where(v =>
                    (v.Placa != null && v.Placa.Contains(busca)) ||
                    (v.Modelo != null && v.Modelo.Contains(busca)) ||
                    (v.Marca != null && v.Marca.Contains(busca)));
            }

            ViewBag.Busca = busca;
            return View(await query.ToListAsync());
        }

        // GET: Veiculos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var veiculo = await _context.Veiculos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (veiculo == null)
            {
                return NotFound();
            }

            return View(veiculo);
        }

        // GET: Veiculos/Create
        public IActionResult Create()
        {
            // // Busca todos os proprietários para exibir no formulário
            ViewData["ProprietarioId"] = new SelectList(_context.Proprietarios, "Id", "Nome");
            return View();
        }

        // POST: Veiculos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Placa,Modelo,Marca")] Veiculo veiculo, int ProprietarioId)
        {
            if (ModelState.IsValid)
            {
                // 1. Adiciona o veículo primeiro
                _context.Add(veiculo);
                await _context.SaveChangesAsync();

                // 2. Se um proprietário foi selecionado na tela, cria o vínculo
                if (ProprietarioId > 0)
                {
                    var vinculo = new VeiculoProprietario
                    {
                        VeiculoId = veiculo.Id,
                        ProprietarioId = ProprietarioId
                    };
                    _context.Add(vinculo);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            // Se der erro, recarrega a lista de proprietários para a tela não quebrar
            ViewData["ProprietarioId"] = new SelectList(_context.Proprietarios, "Id", "Nome", ProprietarioId);
            return View(veiculo);
        }

        // GET: Veiculos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var veiculo = await _context.Veiculos.FindAsync(id);
            if (veiculo == null)
            {
                return NotFound();
            }
            return View(veiculo);
        }

        // POST: Veiculos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Placa,Modelo,Marca,Ano")] Veiculo veiculo)
        {
            if (id != veiculo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(veiculo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VeiculoExists(veiculo.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(veiculo);
        }

        // GET: Veiculos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var veiculo = await _context.Veiculos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (veiculo == null)
            {
                return NotFound();
            }

            return View(veiculo);
        }

        // POST: Veiculos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var veiculo = await _context.Veiculos.FindAsync(id);
            if (veiculo != null)
            {
                _context.Veiculos.Remove(veiculo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VeiculoExists(int id)
        {
            return _context.Veiculos.Any(e => e.Id == id);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Data;
using OficinaSystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace OficinaSystem.Controllers
{    
    [Authorize(Roles = "Admin,Mecanico")]
    public class OrdensServicosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdensServicosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. LISTAGEM
        public async Task<IActionResult> Index(string busca)
        {
            var query = _context.OrdensServicos
                .Include(o => o.Veiculo)
                .Include(o => o.Mecanico)
                .Include(o => o.Proprietario)
                .Include(o => o.PecasUsadas)
                .AsQueryable();

            if (!string.IsNullOrEmpty(busca))
            {
                query = query.Where(o =>
                    (o.Veiculo != null && o.Veiculo.Placa != null && o.Veiculo.Placa.Contains(busca)) ||
                    (o.Proprietario != null && o.Proprietario.Nome != null && o.Proprietario.Nome.Contains(busca)) ||
                    (o.Mecanico != null && o.Mecanico.Nome != null && o.Mecanico.Nome.Contains(busca)));
            }

            ViewBag.Busca = busca;
            return View(await query.OrderByDescending(o => o.DataAbertura).ToListAsync());
        }

        // 2. DETALHES
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ordem = await _context.OrdensServicos
                .Include(o => o.Veiculo)
                .Include(o => o.Mecanico)
                .Include(o => o.Proprietario)
                .Include(o => o.PecasUsadas!).ThenInclude(pu => pu.Peca)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ordem == null) return NotFound();
            return View(ordem);
        }

        // 3. ABERTURA - GET
        public IActionResult Create()
        {
            ViewBag.VeiculoId = new SelectList(_context.Veiculos, "Id", "Placa");
            ViewBag.MecanicoId = new SelectList(_context.Mecanicos, "Id", "Nome");
            ViewBag.ProprietarioId = new SelectList(Enumerable.Empty<Proprietario>(), "Id", "Nome");
            return View();
        }

        // 3. ABERTURA - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VeiculoId,ProprietarioId,MecanicoId,DescricaoProblema")] OrdemServico ordemServico)
        {
            if (ModelState.IsValid)
            {
                var vinculoValido = await _context.VeiculoProprietarios
                    .AnyAsync(vp => vp.VeiculoId == ordemServico.VeiculoId && vp.ProprietarioId == ordemServico.ProprietarioId);

                if (!vinculoValido)
                {
                    ModelState.AddModelError("ProprietarioId", "Este proprietário não está vinculado ao veículo selecionado.");
                }
                else
                {
                    ordemServico.Status = StatusOrdemServico.Aberta;
                    ordemServico.DataAbertura = DateTime.Now;
                    _context.Add(ordemServico);
                    await _context.SaveChangesAsync();
                    TempData["Sucesso"] = "Ordem de serviço aberta com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.VeiculoId = new SelectList(_context.Veiculos, "Id", "Placa", ordemServico.VeiculoId);
            ViewBag.MecanicoId = new SelectList(_context.Mecanicos, "Id", "Nome", ordemServico.MecanicoId);
            var proprietariosDoVeiculo = await _context.VeiculoProprietarios
                .Where(vp => vp.VeiculoId == ordemServico.VeiculoId)
                .Include(vp => vp.Proprietario)
                .Select(vp => vp.Proprietario!).ToListAsync();
            ViewBag.ProprietarioId = new SelectList(proprietariosDoVeiculo, "Id", "Nome", ordemServico.ProprietarioId);

            return View(ordemServico);
        }

        // 4. DIAGNÓSTICO - GET
        public async Task<IActionResult> Diagnostico(int? id)
        {
            if (id == null) return NotFound();

            var ordem = await _context.OrdensServicos
                .Include(o => o.Veiculo).Include(o => o.Proprietario).Include(o => o.Mecanico)
                .Include(o => o.PecasUsadas!).ThenInclude(pu => pu.Peca)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (ordem == null) return NotFound();

            if (ordem.Status != StatusOrdemServico.Aberta && ordem.Status != StatusOrdemServico.AguardandoAprovacao)
            {
                TempData["Erro"] = "Esta O.S. não está mais em fase de diagnóstico.";
                return RedirectToAction(nameof(Details), new { id = ordem.Id });
            }

            ViewBag.PecasDisponiveis = new SelectList(_context.Pecas, "Id", "Descricao");
            return View(ordem);
        }

        // 4. DIAGNÓSTICO - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Diagnostico(int id, [Bind("Id,DiagnosticoResponsavel,HorasTrabalhadas")] OrdemServico dadosForm)
        {
            if (id != dadosForm.Id) return NotFound();

            var ordem = await _context.OrdensServicos.FindAsync(id);
            if (ordem == null) return NotFound();

            ModelState.Remove("VeiculoId");
            ModelState.Remove("ProprietarioId");
            ModelState.Remove("DescricaoProblema");

            if (ModelState.IsValid)
            {
                ordem.DiagnosticoResponsavel = dadosForm.DiagnosticoResponsavel;
                ordem.HorasTrabalhadas = dadosForm.HorasTrabalhadas;
                ordem.Status = StatusOrdemServico.AguardandoAprovacao;
                ordem.JustificativaReprovacao = null;

                _context.Update(ordem);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Diagnóstico lançado! Aguardando aprovação do cliente.";
                return RedirectToAction(nameof(Details), new { id = ordem.Id });
            }

            var ordemCompleta = await _context.OrdensServicos
                .Include(o => o.Veiculo).Include(o => o.Proprietario).Include(o => o.Mecanico)
                .Include(o => o.PecasUsadas!).ThenInclude(pu => pu.Peca)
                .FirstOrDefaultAsync(o => o.Id == id);
            ViewBag.PecasDisponiveis = new SelectList(_context.Pecas, "Id", "Descricao");
            return View(ordemCompleta);
        }

        // 4.1 ADICIONAR PEÇA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdicionarPeca(int ordemServicoId, int pecaId, int quantidade)
        {
            var ordem = await _context.OrdensServicos.FindAsync(ordemServicoId);
            if (ordem == null) return NotFound();

            if (ordem.Status != StatusOrdemServico.Aberta && ordem.Status != StatusOrdemServico.AguardandoAprovacao)
            {
                TempData["Erro"] = "Não é possível alterar peças nesta etapa da O.S.";
                return RedirectToAction(nameof(Details), new { id = ordemServicoId });
            }

            var peca = await _context.Pecas.FindAsync(pecaId);
            if (peca == null)
            {
                TempData["Erro"] = "Peça não encontrada.";
                return RedirectToAction(nameof(Diagnostico), new { id = ordemServicoId });
            }

            if (quantidade < 1) quantidade = 1;

            _context.OrdemServicoPecas.Add(new OrdemServicoPeca
            {
                OrdemServicoId = ordemServicoId,
                PecaId = pecaId,
                Quantidade = quantidade,
                PrecoUnitario = peca.PrecoVenda
            });
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Peça \"{peca.Descricao}\" adicionada ({quantidade}x).";
            return RedirectToAction(nameof(Diagnostico), new { id = ordemServicoId });
        }

        // 4.2 REMOVER PEÇA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoverPeca(int id)
        {
            var item = await _context.OrdemServicoPecas
                .Include(osp => osp.OrdemServico).Include(osp => osp.Peca)
                .FirstOrDefaultAsync(osp => osp.Id == id);

            if (item == null) return NotFound();

            var ordemId = item.OrdemServicoId;
            var status = item.OrdemServico?.Status;

            if (status != StatusOrdemServico.Aberta && status != StatusOrdemServico.AguardandoAprovacao)
            {
                TempData["Erro"] = "Não é possível remover peças nesta etapa da O.S.";
                return RedirectToAction(nameof(Details), new { id = ordemId });
            }

            _context.OrdemServicoPecas.Remove(item);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Peça \"{item.Peca?.Descricao}\" removida.";
            return RedirectToAction(nameof(Diagnostico), new { id = ordemId });
        }

        // ========== TRANSIÇÕES DE STATUS ==========

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Aprovar(int id)
        {
            var ordem = await _context.OrdensServicos.FindAsync(id);
            if (ordem == null) return NotFound();

            if (ordem.Status != StatusOrdemServico.AguardandoAprovacao)
            {
                TempData["Erro"] = "Esta O.S. não está aguardando aprovação.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ordem.Status = StatusOrdemServico.Aprovada;
            ordem.JustificativaReprovacao = null;
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Orçamento aprovado! O serviço pode iniciar.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reprovar(int id, string justificativa)
        {
            var ordem = await _context.OrdensServicos.FindAsync(id);
            if (ordem == null) return NotFound();

            if (ordem.Status != StatusOrdemServico.AguardandoAprovacao)
            {
                TempData["Erro"] = "Esta O.S. não está aguardando aprovação.";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (string.IsNullOrWhiteSpace(justificativa))
            {
                TempData["Erro"] = "A justificativa da reprovação é obrigatória.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ordem.Status = StatusOrdemServico.Reprovada;
            ordem.JustificativaReprovacao = justificativa;
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Orçamento reprovado. O mecânico pode refazer o orçamento ou o admin pode cancelar a O.S.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IniciarExecucao(int id)
        {
            var ordem = await _context.OrdensServicos.FindAsync(id);
            if (ordem == null) return NotFound();

            if (ordem.Status != StatusOrdemServico.Aprovada)
            {
                TempData["Erro"] = "Só é possível iniciar execução de uma O.S. aprovada.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ordem.Status = StatusOrdemServico.EmExecucao;
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Execução iniciada.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Concluir(int id)
        {
            var ordem = await _context.OrdensServicos.FindAsync(id);
            if (ordem == null) return NotFound();

            if (ordem.Status != StatusOrdemServico.EmExecucao)
            {
                TempData["Erro"] = "Só é possível concluir uma O.S. em execução.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ordem.Status = StatusOrdemServico.Concluida;
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "O.S. concluída!";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RefazerOrcamento(int id)
        {
            var ordem = await _context.OrdensServicos.FindAsync(id);
            if (ordem == null) return NotFound();

            if (ordem.Status != StatusOrdemServico.Reprovada)
            {
                TempData["Erro"] = "Só é possível refazer orçamento de uma O.S. reprovada.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ordem.Status = StatusOrdemServico.Aberta;
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "O.S. reaberta para refazer o orçamento.";
            return RedirectToAction(nameof(Diagnostico), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var ordem = await _context.OrdensServicos.FindAsync(id);
            if (ordem == null) return NotFound();

            if (ordem.Status == StatusOrdemServico.EmExecucao || ordem.Status == StatusOrdemServico.Concluida)
            {
                TempData["Erro"] = "Não é possível cancelar uma O.S. em execução ou já concluída.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ordem.Status = StatusOrdemServico.Cancelada;
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "O.S. cancelada.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // ========== EDIT / DELETE / AJAX ==========

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ordem = await _context.OrdensServicos.FindAsync(id);
            if (ordem == null) return NotFound();

            ViewBag.VeiculoId = new SelectList(_context.Veiculos, "Id", "Placa", ordem.VeiculoId);
            ViewBag.MecanicoId = new SelectList(_context.Mecanicos, "Id", "Nome", ordem.MecanicoId);

            var proprietariosDoVeiculo = await _context.VeiculoProprietarios
                .Where(vp => vp.VeiculoId == ordem.VeiculoId)
                .Include(vp => vp.Proprietario)
                .Select(vp => vp.Proprietario!).ToListAsync();
            ViewBag.ProprietarioId = new SelectList(proprietariosDoVeiculo, "Id", "Nome", ordem.ProprietarioId);

            return View(ordem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,VeiculoId,ProprietarioId,MecanicoId,DescricaoProblema,DiagnosticoResponsavel,Status,HorasTrabalhadas,DataAbertura,JustificativaReprovacao")] OrdemServico ordemServico)
        {
            if (id != ordemServico.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ordemServico);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.OrdensServicos.Any(e => e.Id == ordemServico.Id)) return NotFound();
                    throw;
                }
                TempData["Sucesso"] = "Alterações salvas.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.VeiculoId = new SelectList(_context.Veiculos, "Id", "Placa", ordemServico.VeiculoId);
            ViewBag.MecanicoId = new SelectList(_context.Mecanicos, "Id", "Nome", ordemServico.MecanicoId);
            var proprietariosDoVeiculo = await _context.VeiculoProprietarios
                .Where(vp => vp.VeiculoId == ordemServico.VeiculoId)
                .Include(vp => vp.Proprietario)
                .Select(vp => vp.Proprietario!).ToListAsync();
            ViewBag.ProprietarioId = new SelectList(proprietariosDoVeiculo, "Id", "Nome", ordemServico.ProprietarioId);
            return View(ordemServico);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ordem = await _context.OrdensServicos
                .Include(o => o.Veiculo).Include(o => o.Mecanico).Include(o => o.Proprietario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ordem == null) return NotFound();
            return View(ordem);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ordem = await _context.OrdensServicos.FindAsync(id);
            if (ordem != null) _context.OrdensServicos.Remove(ordem);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ProprietariosPorVeiculo(int veiculoId)
        {
            var proprietarios = await _context.VeiculoProprietarios
                .Where(vp => vp.VeiculoId == veiculoId)
                .Include(vp => vp.Proprietario)
                .Select(vp => new { id = vp.Proprietario!.Id, nome = vp.Proprietario.Nome })
                .ToListAsync();
            return Json(proprietarios);
        }
    }
}
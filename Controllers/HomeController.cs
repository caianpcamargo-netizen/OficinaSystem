using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Data;
using OficinaSystem.Models;
using OficinaSystem.Services;

namespace OficinaSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AnaliseService _analise;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            AnaliseService analise)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
            _analise = analise;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account", new { area = "Identity" });

            if (await _userManager.IsInRoleAsync(user, "Cliente"))
                return RedirectToAction("MinhasOS", "Cliente");

            if (await _userManager.IsInRoleAsync(user, "Mecanico"))
                return RedirectToAction("MinhasOS", "Mecanico");

            return await DashboardAdmin();
        }

        private async Task<IActionResult> DashboardAdmin()
        {
            ViewBag.TotalOS = await _context.OrdensServicos.CountAsync();
            ViewBag.TotalProprietarios = await _context.Proprietarios.CountAsync();
            ViewBag.TotalVeiculos = await _context.Veiculos.CountAsync();
            ViewBag.TotalPecas = await _context.Pecas.CountAsync();
            ViewBag.TotalMecanicos = await _context.Mecanicos.CountAsync();

            ViewBag.OSAguardando = await _context.OrdensServicos.CountAsync(o => o.Status == StatusOrdemServico.AguardandoAprovacao);
            ViewBag.OSEmExecucao = await _context.OrdensServicos.CountAsync(o => o.Status == StatusOrdemServico.EmExecucao);
            ViewBag.OSConcluidas = await _context.OrdensServicos.CountAsync(o => o.Status == StatusOrdemServico.Concluida);

            var (labelsReceita, valoresReceita) = await _analise.ReceitaPorMesAsync();
            ViewBag.ReceitaLabels = labelsReceita;
            ViewBag.ReceitaValores = valoresReceita;

            var (labelsStatus, valoresStatus) = await _analise.OrdensPorStatusAsync();
            ViewBag.StatusLabels = labelsStatus;
            ViewBag.StatusValores = valoresStatus;

            var (labelsPecas, valoresPecas) = await _analise.PecasMaisUsadasAsync();
            ViewBag.PecasLabels = labelsPecas;
            ViewBag.PecasValores = valoresPecas;

            var (labelsMec, valoresMec) = await _analise.ProdutividadeMecanicosAsync();
            ViewBag.MecLabels = labelsMec;
            ViewBag.MecValores = valoresMec;

            ViewBag.PrevisaoProximoMes = await _analise.PreverReceitaProximoMesAsync();
            ViewBag.MetaProximoMes = await _analise.MetaProximoMesAsync();
            ViewBag.QtdMesesReceita = await _analise.QtdMesesComReceitaAsync();

            var ultimasOS = await _context.OrdensServicos
                .Include(o => o.Veiculo).Include(o => o.Proprietario)
                .OrderByDescending(o => o.DataAbertura).Take(5).ToListAsync();

            return View("Index", ultimasOS);
        }

        [AllowAnonymous]
        public IActionResult Privacy() => View();

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
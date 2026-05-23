using Microsoft.EntityFrameworkCore;
using OficinaSystem.Data;
using OficinaSystem.Models;

namespace OficinaSystem.Services
{
    // Service responsável pela análise de dados e indicadores do negócio
    public class AnaliseService
    {
        private readonly ApplicationDbContext _context;

        public AnaliseService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===== 1) RECEITA POR MÊS (últimos 6 meses) =====
        public async Task<(List<string> Labels, List<decimal> Valores)> ReceitaPorMesAsync()
        {
            var concluidas = await _context.OrdensServicos
                .Include(o => o.Mecanico)
                .Include(o => o.PecasUsadas!).ThenInclude(p => p.Peca)
                .Where(o => o.Status == StatusOrdemServico.Concluida)
                .ToListAsync();

            var labels = new List<string>();
            var valores = new List<decimal>();

            var hoje = DateTime.Now;
            for (int i = 5; i >= 0; i--)
            {
                var mesRef = hoje.AddMonths(-i);
                var nomeMes = mesRef.ToString("MMM/yy", new System.Globalization.CultureInfo("pt-BR"));
                labels.Add(nomeMes);

                var totalMes = concluidas
                    .Where(o => o.DataAbertura.Year == mesRef.Year && o.DataAbertura.Month == mesRef.Month)
                    .Sum(o => o.ValorTotal);

                valores.Add(totalMes);
            }

            return (labels, valores);
        }

        // ===== 2) CONTAGEM POR STATUS =====
        public async Task<(List<string> Labels, List<int> Valores)> OrdensPorStatusAsync()
        {
            var ordens = await _context.OrdensServicos.ToListAsync();

            var grupos = new Dictionary<string, int>
            {
                { "Aberta", ordens.Count(o => o.Status == StatusOrdemServico.Aberta) },
                { "Aguardando", ordens.Count(o => o.Status == StatusOrdemServico.AguardandoAprovacao) },
                { "Aprovada", ordens.Count(o => o.Status == StatusOrdemServico.Aprovada) },
                { "Em Execução", ordens.Count(o => o.Status == StatusOrdemServico.EmExecucao) },
                { "Concluída", ordens.Count(o => o.Status == StatusOrdemServico.Concluida) },
                { "Reprovada", ordens.Count(o => o.Status == StatusOrdemServico.Reprovada) },
                { "Cancelada", ordens.Count(o => o.Status == StatusOrdemServico.Cancelada) }
            };

            var filtrados = grupos.Where(g => g.Value > 0).ToList();
            return (filtrados.Select(g => g.Key).ToList(), filtrados.Select(g => g.Value).ToList());
        }

        // ===== 3) PEÇAS MAIS USADAS (top 5) =====
        public async Task<(List<string> Labels, List<int> Valores)> PecasMaisUsadasAsync()
        {
            var topPecas = await _context.OrdemServicoPecas
                .Include(osp => osp.Peca)
                .GroupBy(osp => osp.Peca!.Descricao)
                .Select(g => new { Peca = g.Key, Total = g.Sum(x => x.Quantidade) })
                .OrderByDescending(x => x.Total)
                .Take(5)
                .ToListAsync();

            return (topPecas.Select(p => p.Peca!).ToList(), topPecas.Select(p => p.Total).ToList());
        }

        // ===== 4) PRODUTIVIDADE DOS MECÂNICOS =====
        public async Task<(List<string> Labels, List<int> Valores)> ProdutividadeMecanicosAsync()
        {
            var dados = await _context.OrdensServicos
                .Include(o => o.Mecanico)
                .Where(o => o.MecanicoId != null)
                .GroupBy(o => o.Mecanico!.Nome)
                .Select(g => new { Mecanico = g.Key, Total = g.Count() })
                .OrderByDescending(x => x.Total)
                .ToListAsync();

            return (dados.Select(d => d.Mecanico!).ToList(), dados.Select(d => d.Total).ToList());
        }

        // ===== 5) PREVISÃO DE RECEITA (média dos meses com movimento) =====
        public async Task<decimal> PreverReceitaProximoMesAsync()
        {
            var (_, valores) = await ReceitaPorMesAsync();
            var mesesComReceita = valores.Where(v => v > 0).ToList();

            if (!mesesComReceita.Any())
                return 0;

            return mesesComReceita.Average();
        }

        // ===== 6) META DO PRÓXIMO MÊS (10% acima da média) =====
        public async Task<decimal> MetaProximoMesAsync()
        {
            var previsao = await PreverReceitaProximoMesAsync();
            return previsao * 1.10m;
        }

        // ===== 7) QUANTIDADE DE MESES COM RECEITA (pra exibir na tela) =====
        public async Task<int> QtdMesesComReceitaAsync()
        {
            var (_, valores) = await ReceitaPorMesAsync();
            return valores.Count(v => v > 0);
        }
    }
}
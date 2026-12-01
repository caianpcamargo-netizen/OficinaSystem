using System.Globalization;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Enums;

namespace OficinaSystem.Application.Analise;

public record ResultadoMensal(string Mes, decimal Receita, decimal CustoPecas, decimal Lucro);

public record ItemGrafico(string Rotulo, decimal Valor);

public record ResumoDashboard(
    int TotalOS, int TotalProprietarios, int TotalVeiculos, int TotalMecanicos, int TotalPecas,
    int OSAguardando, int OSEmExecucao, int OSConcluidas, double? NotaMediaAvaliacao, int TotalAvaliacoes);

// Indicadores de negócio do dashboard (receita, lucro, produtividade, previsão)
public class AnaliseService
{
    private static readonly CultureInfo PtBr = new("pt-BR");

    private readonly IApplicationDbContext _db;
    private readonly IUsuarioAtual _usuario;

    public AnaliseService(IApplicationDbContext db, IUsuarioAtual usuario)
    {
        _db = db;
        _usuario = usuario;
    }

    public async Task<ResumoDashboard> ObterResumoAsync()
    {
        GarantirAdmin();
        var notas = await _db.OrdensServicos
            .Where(o => o.NotaAvaliacao != null)
            .Select(o => o.NotaAvaliacao!.Value)
            .ToListAsync();

        return new ResumoDashboard(
            await _db.OrdensServicos.CountAsync(),
            await _db.Proprietarios.CountAsync(p => p.Ativo),
            await _db.Veiculos.CountAsync(v => v.Ativo),
            await _db.Mecanicos.CountAsync(m => m.Ativo),
            await _db.Pecas.CountAsync(p => p.Ativo),
            await _db.OrdensServicos.CountAsync(o => o.Status == StatusOrdemServico.AguardandoAprovacao),
            await _db.OrdensServicos.CountAsync(o => o.Status == StatusOrdemServico.EmExecucao),
            await _db.OrdensServicos.CountAsync(o => o.Status == StatusOrdemServico.Concluida),
            notas.Count > 0 ? notas.Average() : null,
            notas.Count);
    }

    // Receita, custo das peças e lucro das O.S. concluídas, agrupados pelo mês de CONCLUSÃO
    public async Task<List<ResultadoMensal>> ResultadoPorMesAsync(int meses = 6)
    {
        GarantirAdmin();
        var inicio = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(meses - 1));

        var concluidas = await _db.OrdensServicos
            .Include(o => o.PecasUsadas)
            .Where(o => o.Status == StatusOrdemServico.Concluida && o.DataConclusao >= inicio)
            .ToListAsync();

        var resultado = new List<ResultadoMensal>();
        for (var i = 0; i < meses; i++)
        {
            var mes = inicio.AddMonths(i);
            var doMes = concluidas.Where(o => o.DataConclusao!.Value.Year == mes.Year && o.DataConclusao.Value.Month == mes.Month).ToList();

            var receita = doMes.Sum(o => o.ValorTotal);
            var custo = doMes.Sum(o => o.CustoPecas);
            resultado.Add(new ResultadoMensal(mes.ToString("MMM/yy", PtBr), receita, custo, receita - custo));
        }

        return resultado;
    }

    public async Task<List<ItemGrafico>> OrdensPorStatusAsync()
    {
        GarantirAdmin();
        var contagem = await _db.OrdensServicos
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Total = g.Count() })
            .ToListAsync();

        return contagem
            .OrderBy(c => c.Status)
            .Select(c => new ItemGrafico(NomeStatus(c.Status), c.Total))
            .ToList();
    }

    // Considera só peças de O.S. aprovadas em diante (as que realmente saíram do estoque)
    public async Task<List<ItemGrafico>> PecasMaisUsadasAsync(int top = 5)
    {
        GarantirAdmin();
        var statusConsumo = new[] { StatusOrdemServico.Aprovada, StatusOrdemServico.EmExecucao, StatusOrdemServico.Concluida };

        var dados = await _db.OrdemServicoPecas
            .Where(x => statusConsumo.Contains(x.OrdemServico!.Status))
            .GroupBy(x => x.Peca!.Descricao)
            .Select(g => new { Peca = g.Key, Total = g.Sum(x => x.Quantidade) })
            .OrderByDescending(x => x.Total)
            .Take(top)
            .ToListAsync();

        return dados.Select(d => new ItemGrafico(d.Peca, d.Total)).ToList();
    }

    public async Task<List<ItemGrafico>> ProdutividadeMecanicosAsync()
    {
        GarantirAdmin();
        var dados = await _db.OrdensServicos
            .Where(o => o.MecanicoId != null && o.Status == StatusOrdemServico.Concluida)
            .GroupBy(o => o.Mecanico!.Nome)
            .Select(g => new { Mecanico = g.Key, Total = g.Count() })
            .OrderByDescending(x => x.Total)
            .ToListAsync();

        return dados.Select(d => new ItemGrafico(d.Mecanico ?? "-", d.Total)).ToList();
    }

    // Previsão simples: média da receita dos meses que tiveram movimento
    public static decimal PreverProximoMes(IEnumerable<ResultadoMensal> historico)
    {
        var comReceita = historico.Where(m => m.Receita > 0).Select(m => m.Receita).ToList();
        return comReceita.Count == 0 ? 0 : Math.Round(comReceita.Average(), 2);
    }

    // Meta: 10% acima da previsão
    public static decimal MetaProximoMes(decimal previsao) => Math.Round(previsao * 1.10m, 2);

    public static string NomeStatus(StatusOrdemServico status) => status switch
    {
        StatusOrdemServico.Aberta => "Aberta",
        StatusOrdemServico.AguardandoAprovacao => "Aguardando",
        StatusOrdemServico.Aprovada => "Aprovada",
        StatusOrdemServico.Reprovada => "Reprovada",
        StatusOrdemServico.EmExecucao => "Em Execução",
        StatusOrdemServico.Concluida => "Concluída",
        StatusOrdemServico.Cancelada => "Cancelada",
        _ => status.ToString()
    };

    private void GarantirAdmin()
    {
        if (!_usuario.EhAdmin)
            throw new AcessoNegadoException("Operação permitida somente para a administração.");
    }
}

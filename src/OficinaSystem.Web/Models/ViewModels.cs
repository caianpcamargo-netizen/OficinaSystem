using System.ComponentModel.DataAnnotations;
using OficinaSystem.Application.Analise;
using OficinaSystem.Application.Estoque;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Web.Models;

public class DashboardViewModel
{
    public required ResumoDashboard Resumo { get; init; }
    public required ResumoEstoque Estoque { get; init; }
    public required List<ResultadoMensal> ResultadoMensal { get; init; }
    public required List<ItemGrafico> OrdensPorStatus { get; init; }
    public required List<ItemGrafico> PecasMaisUsadas { get; init; }
    public required List<ItemGrafico> ProdutividadeMecanicos { get; init; }
    public required List<Peca> PecasAbaixoMinimo { get; init; }
    public required List<OrdemServico> UltimasOrdens { get; init; }
    public decimal Previsao { get; init; }
    public decimal Meta { get; init; }
    public int MesesComReceita { get; init; }
}

// Abertura e edição dos dados da abertura da O.S.
public class OrdemServicoFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Selecione o veículo.")]
    [Display(Name = "Veículo")]
    public int? VeiculoId { get; set; }

    [Required(ErrorMessage = "Selecione o proprietário.")]
    [Display(Name = "Proprietário")]
    public int? ProprietarioId { get; set; }

    [Display(Name = "Mecânico Responsável")]
    public int? MecanicoId { get; set; }

    [Required(ErrorMessage = "O relato do problema é obrigatório.")]
    [StringLength(1000)]
    [Display(Name = "Relato do Cliente")]
    public string? DescricaoProblema { get; set; }
}

public class DiagnosticoViewModel
{
    public required OrdemServico Ordem { get; init; }
    public required List<Peca> PecasDisponiveis { get; init; }
    public DiagnosticoInput Input { get; set; } = new();
}

public class DiagnosticoInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Descreva o diagnóstico.")]
    [StringLength(2000)]
    [Display(Name = "Diagnóstico")]
    public string? Diagnostico { get; set; }

    [Range(0, 500, ErrorMessage = "Informe as horas entre 0 e 500.")]
    [Display(Name = "Horas Estimadas")]
    public decimal HorasTrabalhadas { get; set; }
}

public class EntradaEstoqueInput
{
    [Required(ErrorMessage = "Selecione a peça.")]
    [Display(Name = "Peça")]
    public int? PecaId { get; set; }

    [Range(1, 100000, ErrorMessage = "Informe uma quantidade maior que zero.")]
    public int Quantidade { get; set; } = 1;

    [Range(0, 1000000, ErrorMessage = "O custo não pode ser negativo.")]
    [Display(Name = "Custo Unitário (R$)")]
    public decimal CustoUnitario { get; set; }

    [StringLength(300)]
    [Display(Name = "Observação (ex.: nota fiscal, fornecedor)")]
    public string? Observacao { get; set; }
}

public class AjusteEstoqueInput
{
    [Required(ErrorMessage = "Selecione a peça.")]
    [Display(Name = "Peça")]
    public int? PecaId { get; set; }

    [Range(0, 100000, ErrorMessage = "O saldo não pode ser negativo.")]
    [Display(Name = "Saldo Contado")]
    public int SaldoContado { get; set; }

    [Required(ErrorMessage = "Informe o motivo do ajuste.")]
    [StringLength(300)]
    [Display(Name = "Motivo do Ajuste")]
    public string? Observacao { get; set; }
}

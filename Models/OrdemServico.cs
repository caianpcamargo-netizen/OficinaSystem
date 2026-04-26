using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OficinaSystem.Models;

public class OrdemServico
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Toda Ordem de Serviço deve estar vinculada a um veículo.")]
    public int VeiculoId { get; set; }

    // ADICIONADO O '?' PARA LIMPAR O AVISO DE 'Veiculo'
    public virtual Veiculo? Veiculo { get; set; }

    [Required(ErrorMessage = "O relato do problema pelo cliente é obrigatório para iniciar o atendimento.")]
    // ADICIONADO O '?' PARA LIMPAR O AVISO DE 'DescricaoProblema'
    public string? DescricaoProblema { get; set; }

    public string? DiagnosticoMecanico { get; set; }

    public string Status { get; set; } = "Aberta";

    [Column(TypeName = "decimal(18,2)")]
    public decimal ValorPecas { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ValorMaoDeObra { get; set; }

    [NotMapped]
    public decimal ValorTotalOrcamento => (ValorPecas + ValorMaoDeObra) * 1.30m;

    public DateTime DataAbertura { get; set; } = DateTime.Now;

    public string? CaminhoFotoPecas { get; set; }

    public string? FeedbackCliente { get; set; }
}
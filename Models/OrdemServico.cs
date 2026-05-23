using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OficinaSystem.Models
{
    public class OrdemServico
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vincule um veículo.")]
        [Display(Name = "Veículo")]
        public int VeiculoId { get; set; }
        public virtual Veiculo? Veiculo { get; set; }

        [Required(ErrorMessage = "Vincule o proprietário.")]
        [Display(Name = "Proprietário")]
        public int ProprietarioId { get; set; }
        public virtual Proprietario? Proprietario { get; set; }

        [Display(Name = "Mecânico Responsável")]
        public int? MecanicoId { get; set; }
        public virtual Mecanico? Mecanico { get; set; }

        [Required(ErrorMessage = "O relato do problema é obrigatório.")]
        [Display(Name = "Relato do Cliente")]
        public string? DescricaoProblema { get; set; }

        [Display(Name = "Diagnóstico do Mecânico")]
        public string? DiagnosticoResponsavel { get; set; }

        public StatusOrdemServico Status { get; set; } = StatusOrdemServico.Aberta;

        [Display(Name = "Justificativa da Reprovação")]
        public string? JustificativaReprovacao { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Horas Trabalhadas")]
        public decimal HorasTrabalhadas { get; set; }

        public virtual ICollection<OrdemServicoPeca>? PecasUsadas { get; set; }

        [NotMapped]
        [Display(Name = "Valor das Peças")]
        public decimal ValorPecas => PecasUsadas?.Sum(p => p.Subtotal) ?? 0;

        [NotMapped]
        [Display(Name = "Mão de Obra")]
        public decimal ValorMaoDeObra => (Mecanico?.ValorHora ?? 0) * HorasTrabalhadas;

        [NotMapped]
        [Display(Name = "Valor Total")]
        public decimal ValorTotal => (ValorPecas + ValorMaoDeObra) * 1.30m;

        [Display(Name = "Data de Abertura")]
        public DateTime DataAbertura { get; set; } = DateTime.Now;

        public string? CaminhoFotoPecas { get; set; }
        public string? FeedbackCliente { get; set; }
    }
}
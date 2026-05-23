using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OficinaSystem.Models
{
    public class Peca
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O código da peça é obrigatório.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "A descrição da peça é obrigatória.")]
        [Display(Name = "Descrição")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O preço de custo é obrigatório.")]
        [Display(Name = "Preço de Custo")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecoCusto { get; set; }

        // Cálculo automático de 30% de lucro
        [Display(Name = "Preço de Venda")]
        public decimal PrecoVenda => PrecoCusto * 1.30m;
    }
}
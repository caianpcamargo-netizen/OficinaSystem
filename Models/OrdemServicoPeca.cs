using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OficinaSystem.Models
{
    public class OrdemServicoPeca
    {
        [Key]
        public int Id { get; set; }

        // Vínculo com a O.S.
        public int OrdemServicoId { get; set; }
        public virtual OrdemServico? OrdemServico { get; set; }

        // Vínculo com a Peça (do cadastro)
        public int PecaId { get; set; }
        public virtual Peca? Peca { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser pelo menos 1.")]
        public int Quantidade { get; set; } = 1;

        // PREÇO CONGELADO no momento da adição (mesmo se o cadastro da peça mudar depois,
        // este valor permanece o que estava valendo)
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Preço Unitário")]
        public decimal PrecoUnitario { get; set; }

        // Subtotal = quantidade × preço congelado
        [NotMapped]
        [Display(Name = "Subtotal")]
        public decimal Subtotal => Quantidade * PrecoUnitario;
    }
}
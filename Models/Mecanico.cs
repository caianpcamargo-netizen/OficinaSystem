using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OficinaSystem.Models
{
    public class Mecanico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        public string? Nome { get; set; }

        public string? Especialidade { get; set; }

        [Required(ErrorMessage = "Defina o valor da hora")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Valor/Hora")]
        public decimal ValorHora { get; set; }

        // Vínculo com o login do Identity
        [Display(Name = "Usuário do Sistema")]
        public string? UserId { get; set; }

        public virtual ICollection<OrdemServico>? OrdensServicos { get; set; }
    }
}
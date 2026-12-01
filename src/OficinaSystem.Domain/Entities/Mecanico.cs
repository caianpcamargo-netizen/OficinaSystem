using System.ComponentModel.DataAnnotations;

namespace OficinaSystem.Domain.Entities;

public class Mecanico
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(150)]
    public string? Nome { get; set; }

    [StringLength(60)]
    public string? Especialidade { get; set; }

    [Required(ErrorMessage = "Defina o valor da hora")]
    [Range(0.01, 10000, ErrorMessage = "O valor da hora deve ser maior que zero.")]
    [Display(Name = "Valor/Hora")]
    public decimal ValorHora { get; set; }

    public bool Ativo { get; set; } = true;

    // Vínculo com o login do Identity
    [Display(Name = "Usuário do Sistema")]
    public string? UserId { get; set; }

    public ICollection<OrdemServico> OrdensServicos { get; set; } = new List<OrdemServico>();
}

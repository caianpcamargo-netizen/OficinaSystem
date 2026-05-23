using System.ComponentModel.DataAnnotations;

namespace OficinaSystem.Models;

public class Proprietario
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome completo é obrigatório.")]
    public string? Nome { get; set; }

    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve ter exatamente 11 números.")]
    public string? CPF { get; set; }

    [Required(ErrorMessage = "O contato é necessário para avisar sobre a conclusão do serviço.")]
    public string? Contato { get; set; }

    [Required]
    public bool Ativo { get; set; } = true;

    // Vínculo com o login do Identity (UserId do AspNetUsers)
    [Display(Name = "Usuário do Sistema")]
    public string? UserId { get; set; }

    public virtual ICollection<VeiculoProprietario>? VeiculosVinculados { get; set; }
}
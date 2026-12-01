using System.ComponentModel.DataAnnotations;

namespace OficinaSystem.Domain.Entities;

public class Proprietario
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome completo é obrigatório.")]
    [StringLength(150)]
    [Display(Name = "Nome Completo")]
    public string? Nome { get; set; }

    // Inclusão: permite que a pessoa seja tratada pelo nome com o qual se identifica
    [StringLength(150)]
    [Display(Name = "Nome Social")]
    public string? NomeSocial { get; set; }

    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve ter exatamente 11 números.")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "Informe somente os 11 números do CPF.")]
    public string? CPF { get; set; }

    [Required(ErrorMessage = "O contato é necessário para avisar sobre a conclusão do serviço.")]
    [StringLength(100)]
    public string? Contato { get; set; }

    public bool Ativo { get; set; } = true;

    // LGPD: registro do consentimento para tratamento dos dados pessoais
    [Display(Name = "Consentimento LGPD")]
    public bool ConsentimentoLgpd { get; set; }

    [Display(Name = "Data do Consentimento")]
    public DateTime? DataConsentimento { get; set; }

    // Vínculo com o login do Identity (Id da tabela AspNetUsers)
    public string? UserId { get; set; }

    public ICollection<VeiculoProprietario> VeiculosVinculados { get; set; } = new List<VeiculoProprietario>();

    // Nome usado em telas e comunicações: respeita o nome social quando informado
    public string NomeExibicao => string.IsNullOrWhiteSpace(NomeSocial) ? Nome ?? string.Empty : NomeSocial;

    public void RegistrarConsentimento(bool consentiu)
    {
        if (consentiu && !ConsentimentoLgpd)
            DataConsentimento = DateTime.Now;
        else if (!consentiu)
            DataConsentimento = null;

        ConsentimentoLgpd = consentiu;
    }
}

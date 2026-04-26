using System.ComponentModel.DataAnnotations;

namespace OficinaSystem.Models;

public class Proprietario
{
    [Key] // Chave Primária: O banco garante que o ID nunca se repita
    public int Id { get; set; } // Identificador interno do sistema

    [Required(ErrorMessage = "O nome completo é obrigatório.")] // Valida se o campo está vazio
    public string? Nome { get; set; } // Nome do cliente

    [Required(ErrorMessage = "O CPF é obrigatório.")] // Valida se o campo está vazio
    [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve ter exatamente 11 números.")] // Valida tamanho
    // REGRA DE UNICIDADE: No banco de dados, definiremos este campo como UNIQUE INDEX.
    // Isso impede que dois cadastros usem o mesmo CPF.
    public string? CPF { get; set; } // Documento do proprietário (Chave de busca única)

    [Required(ErrorMessage = "O contato é necessário para avisar sobre a conclusão do serviço.")] // Valida se o campo está vazio
    public string? Contato { get; set; } // Telefone ou E-mail

    [Required] // Campo obrigatório para controle de fluxo
    public bool Ativo { get; set; } = true; // Define se o usuário pode acessar o sistema

    // RELACIONAMENTO: Conecta o proprietário à tabela intermediária de veículos
    public virtual ICollection<VeiculoProprietario>? VeiculosVinculados { get; set; }
}
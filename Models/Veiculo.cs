using System.ComponentModel.DataAnnotations;

namespace OficinaSystem.Models;

public class Veiculo
{
    [Key] // Chave Primária única
    public int Id { get; set; } // Identificador interno do veículo

    [Required(ErrorMessage = "A placa é o identificador principal do veículo e deve ser informada.")] // Valida obrigatoriedade
    [StringLength(7, ErrorMessage = "A placa deve seguir o padrão de 7 caracteres.")] // Valida tamanho padrão
    // REGRA DE UNICIDADE: Assim como o CPF, a Placa terá um índice único no banco de dados.
    // Se tentarem cadastrar a placa 'ABC1234' duas vezes, o sistema bloqueará.
    public string? Placa { get; set; } // Identificação única do veículo

    [Required(ErrorMessage = "O modelo do carro é obrigatório.")] // Valida se o campo está vazio
    public string? Modelo { get; set; } // Exemplo: Corolla

    [Required(ErrorMessage = "A marca do veículo é obrigatória.")] // Valida se o campo está vazio
    public string? Marca { get; set; } // Exemplo: Toyota

    [Required(ErrorMessage = "O ano de fabricação é necessário para a cotação de peças.")] // Valida se o campo está vazio
    public int Ano { get; set; } // Ano do veículo

    // RELACIONAMENTO: Conecta o veículo à tabela intermediária de proprietários
    public virtual ICollection<VeiculoProprietario>? ProprietariosVinculados { get; set; }
}
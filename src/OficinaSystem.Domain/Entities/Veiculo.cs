using System.ComponentModel.DataAnnotations;

namespace OficinaSystem.Domain.Entities;

public class Veiculo
{
    public int Id { get; set; }

    // Aceita o padrão antigo (ABC1234) e o Mercosul (ABC1D23). Placa é única no banco.
    [Required(ErrorMessage = "A placa é o identificador principal do veículo e deve ser informada.")]
    [RegularExpression(@"^[A-Za-z]{3}[0-9][A-Za-z0-9][0-9]{2}$", ErrorMessage = "Placa inválida. Use o padrão ABC1234 ou Mercosul ABC1D23.")]
    public string? Placa { get; set; }

    [Required(ErrorMessage = "O modelo do carro é obrigatório.")]
    [StringLength(60)]
    public string? Modelo { get; set; }

    [Required(ErrorMessage = "A marca do veículo é obrigatória.")]
    [StringLength(60)]
    public string? Marca { get; set; }

    [Required(ErrorMessage = "O ano de fabricação é necessário para a cotação de peças.")]
    [Range(1950, 2100, ErrorMessage = "Informe um ano entre 1950 e 2100.")]
    public int Ano { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<VeiculoProprietario> ProprietariosVinculados { get; set; } = new List<VeiculoProprietario>();

    public void NormalizarPlaca() => Placa = Placa?.Trim().Replace("-", "").ToUpperInvariant();
}

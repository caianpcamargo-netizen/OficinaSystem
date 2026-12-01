namespace OficinaSystem.Domain.Entities;

// Tabela de ligação N:N entre veículos e proprietários (um carro pode ter mais de um dono e vice-versa)
public class VeiculoProprietario
{
    public int VeiculoId { get; set; }
    public Veiculo? Veiculo { get; set; }

    public int ProprietarioId { get; set; }
    public Proprietario? Proprietario { get; set; }
}

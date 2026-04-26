namespace OficinaSystem.Models;

public class VeiculoProprietario
{
    // CHAVE ESTRANGEIRA: Este campo armazena o ID do Veículo que vem da tabela Veiculo
    public int VeiculoId { get; set; } // Identificador do veículo vinculado

    // PROPRIEDADE DE NAVEGAÇÃO: Permite que o C# acesse os dados do veículo (Marca, Placa) através desta ligação
    public virtual Veiculo? Veiculo { get; set; }

    // CHAVE ESTRANGEIRA: Este campo armazena o ID do Proprietário que vem da tabela Proprietario
    public int ProprietarioId { get; set; } // Identificador do dono vinculado

    // PROPRIEDADE DE NAVEGAÇÃO: Permite que o C# acesse os dados do proprietário (Nome, CPF) através desta ligação
    public virtual Proprietario? Proprietario { get; set; }
}
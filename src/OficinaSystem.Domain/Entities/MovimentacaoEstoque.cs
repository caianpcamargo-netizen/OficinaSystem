using OficinaSystem.Domain.Enums;

namespace OficinaSystem.Domain.Entities;

// Registro imutável de cada entrada/saída de estoque (o banco impede alteração via trigger).
// Quantidade é positiva para entradas/estornos e negativa para saídas: o saldo é a soma das movimentações.
public class MovimentacaoEstoque
{
    public int Id { get; private set; }

    public int PecaId { get; private set; }
    public Peca? Peca { get; private set; }

    public TipoMovimentacaoEstoque Tipo { get; private set; }

    public int Quantidade { get; private set; }

    public decimal CustoUnitario { get; private set; }

    public DateTime Data { get; private set; } = DateTime.Now;

    public int? OrdemServicoId { get; private set; }
    public OrdemServico? OrdemServico { get; private set; }

    public string? UsuarioId { get; private set; }

    public string? Observacao { get; private set; }

    // Construtor usado pelo EF Core
    private MovimentacaoEstoque()
    {
    }

    // Recebe a peça (e não só o Id) para funcionar também com peça nova + estoque inicial no mesmo SaveChanges
    internal MovimentacaoEstoque(Peca peca, TipoMovimentacaoEstoque tipo, int quantidade, decimal custoUnitario,
        int? ordemServicoId, string? usuarioId, string? observacao)
    {
        Peca = peca;
        PecaId = peca.Id;
        Tipo = tipo;
        Quantidade = quantidade;
        CustoUnitario = custoUnitario;
        OrdemServicoId = ordemServicoId;
        UsuarioId = usuarioId;
        Observacao = observacao;
    }
}

namespace OficinaSystem.Domain.Entities;

// Peça usada em uma O.S. Custo e preço são CONGELADOS no momento da inclusão:
// se o cadastro da peça mudar depois, o orçamento já enviado ao cliente não muda.
public class OrdemServicoPeca
{
    public int Id { get; private set; }

    public int OrdemServicoId { get; private set; }
    public OrdemServico? OrdemServico { get; private set; }

    public int PecaId { get; private set; }
    public Peca? Peca { get; private set; }

    public int Quantidade { get; private set; }

    public decimal PrecoUnitario { get; private set; }

    public decimal CustoUnitario { get; private set; }

    public decimal Subtotal => Quantidade * PrecoUnitario;

    public decimal CustoTotal => Quantidade * CustoUnitario;

    // Construtor usado pelo EF Core
    private OrdemServicoPeca()
    {
    }

    internal OrdemServicoPeca(Peca peca, int quantidade)
    {
        Peca = peca;
        PecaId = peca.Id;
        Quantidade = quantidade;
        PrecoUnitario = peca.PrecoVenda;
        CustoUnitario = peca.PrecoCusto;
    }

    internal void Acrescentar(int quantidade) => Quantidade += quantidade;
}

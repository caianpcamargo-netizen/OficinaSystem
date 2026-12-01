using System.ComponentModel.DataAnnotations;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Enums;

namespace OficinaSystem.Domain.Entities;

public class Peca
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O código da peça é obrigatório.")]
    [StringLength(30)]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição da peça é obrigatória.")]
    [StringLength(150)]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    // Custo médio ponderado: recalculado a cada entrada de estoque
    [Range(0, 1000000, ErrorMessage = "O preço de custo não pode ser negativo.")]
    [Display(Name = "Preço de Custo")]
    public decimal PrecoCusto { get; set; }

    // Margem de lucro própria de cada peça, em % (ex.: 30 = 30%)
    [Range(0, 1000, ErrorMessage = "A margem deve estar entre 0% e 1000%.")]
    [Display(Name = "Margem de Lucro (%)")]
    public decimal MargemLucro { get; set; } = 30m;

    // Só muda por movimentação de estoque (entrada, saída, estorno, ajuste)
    [Display(Name = "Estoque")]
    public int QuantidadeEstoque { get; private set; }

    [Range(0, 100000, ErrorMessage = "O estoque mínimo não pode ser negativo.")]
    [Display(Name = "Estoque Mínimo")]
    public int EstoqueMinimo { get; set; }

    public bool Ativo { get; set; } = true;

    [Display(Name = "Preço de Venda")]
    public decimal PrecoVenda => Math.Round(PrecoCusto * (1 + MargemLucro / 100m), 2);

    public bool EstoqueBaixo => QuantidadeEstoque <= EstoqueMinimo;

    public decimal ValorEmEstoque => QuantidadeEstoque * PrecoCusto;

    public MovimentacaoEstoque RegistrarEntrada(int quantidade, decimal custoUnitario, string? usuarioId, string? observacao = null)
    {
        if (quantidade <= 0)
            throw new RegraNegocioException("A quantidade de entrada deve ser maior que zero.");
        if (custoUnitario < 0)
            throw new RegraNegocioException("O custo unitário não pode ser negativo.");

        // Custo médio ponderado entre o saldo atual e a nova entrada
        var novoSaldo = QuantidadeEstoque + quantidade;
        PrecoCusto = Math.Round((QuantidadeEstoque * PrecoCusto + quantidade * custoUnitario) / novoSaldo, 2);
        QuantidadeEstoque = novoSaldo;

        return new MovimentacaoEstoque(this, TipoMovimentacaoEstoque.Entrada, quantidade, custoUnitario, null, usuarioId, observacao);
    }

    public MovimentacaoEstoque BaixarParaOrdemServico(int quantidade, int ordemServicoId, string? usuarioId)
    {
        GarantirDisponivel(quantidade);
        QuantidadeEstoque -= quantidade;
        return new MovimentacaoEstoque(this, TipoMovimentacaoEstoque.SaidaOrdemServico, -quantidade, PrecoCusto, ordemServicoId, usuarioId, null);
    }

    public MovimentacaoEstoque EstornarDeOrdemServico(int quantidade, int ordemServicoId, string? usuarioId)
    {
        if (quantidade <= 0)
            throw new RegraNegocioException("A quantidade do estorno deve ser maior que zero.");

        QuantidadeEstoque += quantidade;
        return new MovimentacaoEstoque(this, TipoMovimentacaoEstoque.EstornoOrdemServico, quantidade, PrecoCusto, ordemServicoId, usuarioId, "Estorno por cancelamento da O.S.");
    }

    public MovimentacaoEstoque AjustarInventario(int saldoContado, string? usuarioId, string? observacao)
    {
        if (saldoContado < 0)
            throw new RegraNegocioException("O saldo contado não pode ser negativo.");
        if (saldoContado == QuantidadeEstoque)
            throw new RegraNegocioException("O saldo informado é igual ao saldo atual. Nenhum ajuste necessário.");
        if (string.IsNullOrWhiteSpace(observacao))
            throw new RegraNegocioException("Informe o motivo do ajuste de inventário.");

        var diferenca = saldoContado - QuantidadeEstoque;
        QuantidadeEstoque = saldoContado;
        return new MovimentacaoEstoque(this, TipoMovimentacaoEstoque.Ajuste, diferenca, PrecoCusto, null, usuarioId, observacao);
    }

    public void GarantirDisponivel(int quantidade)
    {
        if (quantidade <= 0)
            throw new RegraNegocioException("A quantidade deve ser maior que zero.");
        if (quantidade > QuantidadeEstoque)
            throw new RegraNegocioException($"Estoque insuficiente de \"{Descricao}\": disponível {QuantidadeEstoque}, necessário {quantidade}.");
    }
}

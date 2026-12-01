using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;
using OficinaSystem.Domain.Enums;

namespace OficinaSystem.Tests.Dominio;

// Regras de estoque da peça e validações de dados
public class PecaEValidacoesTests
{
    [Fact]
    public void PrecoVenda_AplicaAMargemDaPeca()
    {
        var peca = new Peca { PrecoCusto = 200m, MargemLucro = 25m };
        Assert.Equal(250m, peca.PrecoVenda);
    }

    [Fact]
    public void Entrada_RecalculaCustoMedioPonderado()
    {
        var peca = new Peca { Descricao = "Filtro", PrecoCusto = 10m };
        peca.RegistrarEntrada(10, 10m, null);
        peca.RegistrarEntrada(10, 20m, null);

        Assert.Equal(20, peca.QuantidadeEstoque);
        Assert.Equal(15m, peca.PrecoCusto);
    }

    [Fact]
    public void Entrada_GeraMovimentacaoPositiva()
    {
        var peca = new Peca { Descricao = "Filtro" };
        var movimentacao = peca.RegistrarEntrada(5, 12m, "admin");

        Assert.Equal(TipoMovimentacaoEstoque.Entrada, movimentacao.Tipo);
        Assert.Equal(5, movimentacao.Quantidade);
    }

    [Fact]
    public void Baixa_SemSaldoSuficiente_LancaErro()
    {
        var peca = new Peca { Descricao = "Bateria" };
        peca.RegistrarEntrada(1, 300m, null);

        Assert.Throws<RegraNegocioException>(() => peca.BaixarParaOrdemServico(2, 1, null));
    }

    [Fact]
    public void Baixa_GeraMovimentacaoNegativaEReduzSaldo()
    {
        var peca = new Peca { Descricao = "Bateria" };
        peca.RegistrarEntrada(3, 300m, null);

        var movimentacao = peca.BaixarParaOrdemServico(2, ordemServicoId: 7, null);

        Assert.Equal(1, peca.QuantidadeEstoque);
        Assert.Equal(-2, movimentacao.Quantidade);
        Assert.Equal(7, movimentacao.OrdemServicoId);
    }

    [Fact]
    public void AjusteDeInventario_SemMotivo_LancaErro()
    {
        var peca = new Peca { Descricao = "Vela" };
        peca.RegistrarEntrada(10, 18m, null);

        Assert.Throws<RegraNegocioException>(() => peca.AjustarInventario(8, null, ""));
    }

    [Fact]
    public void AjusteDeInventario_RegistraDiferenca()
    {
        var peca = new Peca { Descricao = "Vela" };
        peca.RegistrarEntrada(10, 18m, null);

        var movimentacao = peca.AjustarInventario(8, null, "Contagem mensal");

        Assert.Equal(8, peca.QuantidadeEstoque);
        Assert.Equal(-2, movimentacao.Quantidade);
    }

    [Theory]
    [InlineData("52998224725", true)]
    [InlineData("529.982.247-25", true)]
    [InlineData("52998224724", false)]
    [InlineData("11111111111", false)]
    [InlineData("123", false)]
    public void ValidadorCpf_ConfereDigitosVerificadores(string cpf, bool esperado)
    {
        Assert.Equal(esperado, ValidadorCpf.EhValido(cpf));
    }

    [Fact]
    public void Veiculo_NormalizaPlaca()
    {
        var veiculo = new Veiculo { Placa = "abc-1d23" };
        veiculo.NormalizarPlaca();
        Assert.Equal("ABC1D23", veiculo.Placa);
    }

    [Fact]
    public void Proprietario_UsaNomeSocialQuandoInformado()
    {
        var cliente = new Proprietario { Nome = "Ana Ferreira", NomeSocial = "Ana Clara Ferreira" };
        Assert.Equal("Ana Clara Ferreira", cliente.NomeExibicao);
    }
}

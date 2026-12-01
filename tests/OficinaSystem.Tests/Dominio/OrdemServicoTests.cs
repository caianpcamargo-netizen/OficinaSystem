using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;
using OficinaSystem.Domain.Enums;

namespace OficinaSystem.Tests.Dominio;

// Regras do fluxo da Ordem de Serviço (camada Domain)
public class OrdemServicoTests
{
    private static Peca NovaPeca(decimal custo = 100m, decimal margem = 30m, int estoque = 10)
    {
        var peca = new Peca { Id = 1, Codigo = "P001", Descricao = "Pastilha de freio", PrecoCusto = custo, MargemLucro = margem };
        if (estoque > 0)
            peca.RegistrarEntrada(estoque, custo, null);
        return peca;
    }

    private static OrdemServico NovaOS(int? mecanicoId = 1) => new(veiculoId: 1, proprietarioId: 1, mecanicoId, "Barulho ao frear");

    private static OrdemServico OSAguardandoAprovacao(Peca? peca = null)
    {
        var os = NovaOS();
        os.AdicionarPeca(peca ?? NovaPeca(), 1);
        os.EnviarOrcamento("Pastilhas gastas", 2m, 50m);
        return os;
    }

    [Fact]
    public void NovaOS_ComecaComStatusAberta()
    {
        var os = NovaOS();
        Assert.Equal(StatusOrdemServico.Aberta, os.Status);
    }

    [Fact]
    public void NovaOS_SemRelato_LancaErro()
    {
        Assert.Throws<RegraNegocioException>(() => new OrdemServico(1, 1, 1, "   "));
    }

    [Fact]
    public void EnviarOrcamento_SemMecanico_LancaErro()
    {
        var os = NovaOS(mecanicoId: null);
        Assert.Throws<RegraNegocioException>(() => os.EnviarOrcamento("Diagnóstico", 1m, 50m));
    }

    [Fact]
    public void EnviarOrcamento_SemDiagnostico_LancaErro()
    {
        var os = NovaOS();
        Assert.Throws<RegraNegocioException>(() => os.EnviarOrcamento("", 1m, 50m));
    }

    [Fact]
    public void EnviarOrcamento_SemHorasESemPecas_LancaErro()
    {
        var os = NovaOS();
        Assert.Throws<RegraNegocioException>(() => os.EnviarOrcamento("Diagnóstico", 0m, 50m));
    }

    [Fact]
    public void EnviarOrcamento_CongelaValorHoraEAguardaAprovacao()
    {
        var os = NovaOS();
        os.EnviarOrcamento("Revisão", 2m, 80m);

        Assert.Equal(StatusOrdemServico.AguardandoAprovacao, os.Status);
        Assert.Equal(80m, os.ValorHoraAplicado);
        Assert.Equal(160m, os.ValorMaoDeObra);
    }

    [Fact]
    public void ValorTotal_SomaPecasComMargemEMaoDeObra_SemMargemDupla()
    {
        // Peça: custo R$ 100 + 30% = R$ 130. Mão de obra: 2h x R$ 50 = R$ 100. Total = R$ 230.
        var os = OSAguardandoAprovacao(NovaPeca(custo: 100m, margem: 30m));

        Assert.Equal(130m, os.ValorPecas);
        Assert.Equal(100m, os.ValorMaoDeObra);
        Assert.Equal(230m, os.ValorTotal);
        Assert.Equal(130m, os.LucroBruto);
    }

    [Fact]
    public void FluxoCompleto_AberturaAteConclusao()
    {
        var os = OSAguardandoAprovacao();

        os.Aprovar();
        Assert.Equal(StatusOrdemServico.Aprovada, os.Status);
        Assert.NotNull(os.DataAprovacao);

        os.IniciarExecucao();
        Assert.Equal(StatusOrdemServico.EmExecucao, os.Status);

        os.Concluir();
        Assert.Equal(StatusOrdemServico.Concluida, os.Status);
        Assert.NotNull(os.DataConclusao);
    }

    [Fact]
    public void Aprovar_OSQueNaoEstaAguardando_LancaErro()
    {
        var os = NovaOS();
        Assert.Throws<RegraNegocioException>(() => os.Aprovar());
    }

    [Fact]
    public void Concluir_SemIniciarExecucao_LancaErro()
    {
        var os = OSAguardandoAprovacao();
        os.Aprovar();
        Assert.Throws<RegraNegocioException>(() => os.Concluir());
    }

    [Fact]
    public void Reprovar_SemJustificativa_LancaErro()
    {
        var os = OSAguardandoAprovacao();
        Assert.Throws<RegraNegocioException>(() => os.Reprovar(" "));
    }

    [Fact]
    public void Reprovar_DepoisRefazerOrcamento_VoltaParaAberta()
    {
        var os = OSAguardandoAprovacao();
        os.Reprovar("Valor alto");
        Assert.Equal(StatusOrdemServico.Reprovada, os.Status);

        os.RefazerOrcamento();
        Assert.Equal(StatusOrdemServico.Aberta, os.Status);
    }

    [Fact]
    public void AlterarPecas_ComOrcamentoJaEnviado_VoltaParaAberta()
    {
        var os = OSAguardandoAprovacao();
        os.AdicionarPeca(NovaPeca(), 1);
        Assert.Equal(StatusOrdemServico.Aberta, os.Status);
    }

    [Fact]
    public void AdicionarPeca_SemEstoqueSuficiente_LancaErro()
    {
        var os = NovaOS();
        var peca = NovaPeca(estoque: 2);
        Assert.Throws<RegraNegocioException>(() => os.AdicionarPeca(peca, 3));
    }

    [Fact]
    public void AdicionarPeca_DepoisDeAprovada_LancaErro()
    {
        var os = OSAguardandoAprovacao();
        os.Aprovar();
        Assert.Throws<RegraNegocioException>(() => os.AdicionarPeca(NovaPeca(), 1));
    }

    [Fact]
    public void PrecoDaPecaNaOS_FicaCongelado()
    {
        var peca = NovaPeca(custo: 100m);
        var os = NovaOS();
        os.AdicionarPeca(peca, 1);

        peca.PrecoCusto = 200m; // reajuste no cadastro depois do orçamento

        Assert.Equal(130m, os.ValorPecas);
    }

    [Fact]
    public void Cancelar_OSAprovada_IndicaQueDeveEstornarEstoque()
    {
        var os = OSAguardandoAprovacao();
        os.Aprovar();

        Assert.True(os.Cancelar());
        Assert.Equal(StatusOrdemServico.Cancelada, os.Status);
    }

    [Fact]
    public void Cancelar_OSConcluida_LancaErro()
    {
        var os = OSAguardandoAprovacao();
        os.Aprovar();
        os.IniciarExecucao();
        os.Concluir();

        Assert.Throws<RegraNegocioException>(() => os.Cancelar());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Avaliar_NotaForaDe1a5_LancaErro(int nota)
    {
        var os = OSAguardandoAprovacao();
        os.Aprovar();
        os.IniciarExecucao();
        os.Concluir();

        Assert.Throws<RegraNegocioException>(() => os.Avaliar(nota, null));
    }

    [Fact]
    public void Avaliar_DuasVezes_LancaErro()
    {
        var os = OSAguardandoAprovacao();
        os.Aprovar();
        os.IniciarExecucao();
        os.Concluir();
        os.Avaliar(5, "Ótimo atendimento");

        Assert.Equal(5, os.NotaAvaliacao);
        Assert.Throws<RegraNegocioException>(() => os.Avaliar(4, null));
    }
}

using Microsoft.EntityFrameworkCore;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Application.Common;
using OficinaSystem.Application.OrdensServico;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;
using OficinaSystem.Domain.Enums;
using OficinaSystem.Infrastructure.Persistence;

namespace OficinaSystem.Tests.Aplicacao;

// Casos de uso com banco em memória: permissões por perfil, estoque e histórico
public class OrdemServicoServiceTests
{
    private class UsuarioFalso : IUsuarioAtual
    {
        public string? UserId { get; init; }
        public string Perfil { get; init; } = "";
        public bool EstaNoPerfil(string perfil) => perfil == Perfil;
    }

    private static readonly UsuarioFalso Admin = new() { UserId = "admin", Perfil = Perfis.Admin };
    private static readonly UsuarioFalso ClienteDono = new() { UserId = "cliente-1", Perfil = Perfis.Cliente };
    private static readonly UsuarioFalso OutroCliente = new() { UserId = "cliente-2", Perfil = Perfis.Cliente };
    private static readonly UsuarioFalso MecanicoResponsavel = new() { UserId = "mecanico-1", Perfil = Perfis.Mecanico };
    private static readonly UsuarioFalso OutroMecanico = new() { UserId = "mecanico-2", Perfil = Perfis.Mecanico };

    // Cria um banco em memória com uma O.S. já orçada (2 peças, aguardando aprovação)
    private static (string Banco, int OrdemId, int PecaId) PrepararCenario()
    {
        var banco = Guid.NewGuid().ToString();
        using var db = NovoContexto(banco);

        var peca = new Peca { Codigo = "P004", Descricao = "Pastilha", PrecoCusto = 100m, MargemLucro = 30m };
        db.Pecas.Add(peca);
        db.MovimentacoesEstoque.Add(peca.RegistrarEntrada(5, 100m, null));

        var mecanico1 = new Mecanico { Nome = "Carlos", ValorHora = 80m, UserId = "mecanico-1" };
        var mecanico2 = new Mecanico { Nome = "Roberto", ValorHora = 70m, UserId = "mecanico-2" };
        var cliente1 = new Proprietario { Nome = "Maria", CPF = "52998224725", Contato = "11 99999-0000", UserId = "cliente-1" };
        var cliente2 = new Proprietario { Nome = "João", CPF = "11144477735", Contato = "11 98888-0000", UserId = "cliente-2" };
        var veiculo = new Veiculo { Placa = "ABC1D23", Marca = "Fiat", Modelo = "Uno", Ano = 2018 };
        veiculo.ProprietariosVinculados.Add(new VeiculoProprietario { Proprietario = cliente1 });

        db.AddRange(mecanico1, mecanico2, cliente1, cliente2, veiculo);
        db.SaveChanges();

        var ordem = new OrdemServico(veiculo.Id, cliente1.Id, mecanico1.Id, "Barulho ao frear");
        db.OrdensServicos.Add(ordem);
        db.SaveChanges();

        ordem.AdicionarPeca(peca, 2);
        ordem.EnviarOrcamento("Pastilhas gastas", 1.5m, mecanico1.ValorHora);
        db.SaveChanges();

        return (banco, ordem.Id, peca.Id);
    }

    private static ApplicationDbContext NovoContexto(string banco) =>
        new(new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(banco).Options);

    private static OrdemServicoService Servico(ApplicationDbContext db, IUsuarioAtual usuario) => new(db, usuario);

    [Fact]
    public async Task ClienteDono_AprovaOrcamento_BaixaEstoqueERegistraMovimentacao()
    {
        var (banco, ordemId, pecaId) = PrepararCenario();
        using var db = NovoContexto(banco);

        await Servico(db, ClienteDono).AprovarAsync(ordemId);

        var ordem = await db.OrdensServicos.FindAsync(ordemId);
        var peca = await db.Pecas.FindAsync(pecaId);
        Assert.Equal(StatusOrdemServico.Aprovada, ordem!.Status);
        Assert.Equal(3, peca!.QuantidadeEstoque); // 5 - 2
        Assert.True(await db.MovimentacoesEstoque.AnyAsync(m => m.OrdemServicoId == ordemId && m.Quantidade == -2));
    }

    [Fact]
    public async Task OutroCliente_NaoEnxergaAOS()
    {
        var (banco, ordemId, _) = PrepararCenario();
        using var db = NovoContexto(banco);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => Servico(db, OutroCliente).ObterAsync(ordemId));
    }

    [Fact]
    public async Task Mecanico_NaoPodeAprovarNoLugarDoCliente()
    {
        var (banco, ordemId, _) = PrepararCenario();
        using var db = NovoContexto(banco);

        await Assert.ThrowsAsync<AcessoNegadoException>(() => Servico(db, MecanicoResponsavel).AprovarAsync(ordemId));
    }

    [Fact]
    public async Task OutroMecanico_NaoEnxergaAOS()
    {
        var (banco, ordemId, _) = PrepararCenario();
        using var db = NovoContexto(banco);

        var lista = await Servico(db, OutroMecanico).ListarAsync();
        Assert.Empty(lista);
        await Assert.ThrowsAsync<NaoEncontradoException>(() => Servico(db, OutroMecanico).ObterAsync(ordemId));
    }

    [Fact]
    public async Task MecanicoResponsavel_ListaApenasSuasOS()
    {
        var (banco, ordemId, _) = PrepararCenario();
        using var db = NovoContexto(banco);

        var lista = await Servico(db, MecanicoResponsavel).ListarAsync();
        Assert.Single(lista);
        Assert.Equal(ordemId, lista[0].Id);
    }

    [Fact]
    public async Task Cliente_NaoPodeCancelarOS()
    {
        var (banco, ordemId, _) = PrepararCenario();
        using var db = NovoContexto(banco);

        await Assert.ThrowsAsync<AcessoNegadoException>(() => Servico(db, ClienteDono).CancelarAsync(ordemId));
    }

    [Fact]
    public async Task CancelarOSAprovada_DevolvePecasAoEstoque()
    {
        var (banco, ordemId, pecaId) = PrepararCenario();
        using (var db = NovoContexto(banco))
            await Servico(db, ClienteDono).AprovarAsync(ordemId);

        using (var db = NovoContexto(banco))
            await Servico(db, Admin).CancelarAsync(ordemId);

        using var verificacao = NovoContexto(banco);
        var peca = await verificacao.Pecas.FindAsync(pecaId);
        Assert.Equal(5, peca!.QuantidadeEstoque);
        Assert.True(await verificacao.MovimentacoesEstoque.AnyAsync(m => m.Tipo == TipoMovimentacaoEstoque.EstornoOrdemServico));
    }

    [Fact]
    public async Task AprovarSemEstoque_LancaErroENaoAlteraNada()
    {
        var (banco, ordemId, pecaId) = PrepararCenario();
        using (var db = NovoContexto(banco))
        {
            // Outra O.S. consome o estoque antes da aprovação
            var peca = await db.Pecas.FindAsync(pecaId);
            db.MovimentacoesEstoque.Add(peca!.AjustarInventario(1, null, "Peça danificada"));
            await db.SaveChangesAsync();
        }

        using var contexto = NovoContexto(banco);
        await Assert.ThrowsAsync<RegraNegocioException>(() => Servico(contexto, ClienteDono).AprovarAsync(ordemId));

        using var verificacao = NovoContexto(banco);
        Assert.Equal(StatusOrdemServico.AguardandoAprovacao, (await verificacao.OrdensServicos.FindAsync(ordemId))!.Status);
    }

    [Fact]
    public async Task MudancasDeStatus_FicamRegistradasNaLinhaDoTempo()
    {
        var (banco, ordemId, _) = PrepararCenario();
        using (var db = NovoContexto(banco))
            await Servico(db, ClienteDono).AprovarAsync(ordemId);

        using var verificacao = NovoContexto(banco);
        var historico = await verificacao.HistoricoStatusOS
            .Where(h => h.OrdemServicoId == ordemId)
            .OrderBy(h => h.Id)
            .Select(h => h.StatusNovo)
            .ToListAsync();

        Assert.Equal(new[] { StatusOrdemServico.Aberta, StatusOrdemServico.AguardandoAprovacao, StatusOrdemServico.Aprovada }, historico);
    }
}

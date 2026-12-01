using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Common;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Infrastructure.Persistence.Seed;

// Dados de demonstração (apenas desenvolvimento). Tudo passa pelas regras do domínio,
// então as O.S. de exemplo seguem o mesmo fluxo real: orçamento → aprovação (baixa de estoque) → conclusão.
public static class DadosDemoSeeder
{
    private const string SenhaPadrao = "Oficina@123";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        // Evita duplicar a cada inicialização
        if (await context.Proprietarios.AnyAsync())
            return;

        var hoje = DateTime.Now;

        // ===== 1) PEÇAS com estoque inicial =====
        var pecasComEstoque = new List<(Peca Peca, int Estoque)>
        {
            (NovaPeca("P001", "Filtro de Óleo", 25.00m, 30, 10), 40),
            (NovaPeca("P002", "Filtro de Ar", 35.00m, 30, 8), 25),
            (NovaPeca("P003", "Vela de Ignição", 18.00m, 35, 16), 60),
            (NovaPeca("P004", "Pastilha de Freio Dianteira", 120.00m, 30, 4), 12),
            (NovaPeca("P005", "Disco de Freio", 180.00m, 30, 4), 6),
            (NovaPeca("P006", "Correia Dentada", 95.00m, 30, 3), 8),
            (NovaPeca("P007", "Óleo Motor 5W30 (litro)", 38.00m, 25, 20), 80),
            (NovaPeca("P008", "Bateria 60Ah", 320.00m, 20, 2), 5),
            (NovaPeca("P009", "Amortecedor Dianteiro", 210.00m, 30, 4), 8),
            (NovaPeca("P010", "Pneu Aro 15", 280.00m, 20, 8), 12),
            (NovaPeca("P011", "Lâmpada Farol H4", 22.00m, 40, 10), 30),
            (NovaPeca("P012", "Fluido de Freio DOT4", 28.00m, 30, 5), 15),
            (NovaPeca("P013", "Filtro de Combustível", 42.00m, 30, 5), 3),   // abaixo do mínimo (alerta)
            (NovaPeca("P014", "Kit Embreagem", 480.00m, 25, 2), 4),
            (NovaPeca("P015", "Radiador", 350.00m, 25, 1), 0)                // sem estoque (alerta)
        };

        var pecas = pecasComEstoque.Select(x => x.Peca).ToList();
        context.Pecas.AddRange(pecas);
        foreach (var (peca, estoque) in pecasComEstoque)
        {
            if (estoque > 0)
                context.MovimentacoesEstoque.Add(peca.RegistrarEntrada(estoque, peca.PrecoCusto, null, "Estoque inicial (demonstração)"));
        }
        await context.SaveChangesAsync();

        // ===== 2) MECÂNICOS com login =====
        var dadosMecanicos = new[]
        {
            ("Carlos Silva", "Motor", 80.00m),
            ("Roberto Souza", "Suspensão", 75.00m),
            ("Anderson Lima", "Elétrica", 90.00m),
            ("Marcos Pereira", "Freios", 70.00m)
        };

        var mecanicos = new List<Mecanico>();
        for (var i = 0; i < dadosMecanicos.Length; i++)
        {
            var (nome, especialidade, valorHora) = dadosMecanicos[i];
            var userId = await CriarUsuarioAsync(userManager, $"mecanico{i + 1}@teste.com", Perfis.Mecanico);
            mecanicos.Add(new Mecanico { Nome = nome, Especialidade = especialidade, ValorHora = valorHora, UserId = userId });
        }
        context.Mecanicos.AddRange(mecanicos);

        // ===== 3) CLIENTES com login + 1 VEÍCULO cada =====
        var nomesClientes = new[] { "João Oliveira", "Maria Santos", "Pedro Costa", "Ana Ferreira", "Lucas Almeida", "Juliana Rodrigues", "Felipe Carvalho", "Camila Martins" };
        var marcas = new[] { "Volkswagen", "Fiat", "Chevrolet", "Ford", "Toyota", "Honda", "Hyundai", "Renault" };
        var modelos = new[] { "Gol", "Uno", "Onix", "Ka", "Corolla", "Civic", "HB20", "Sandero" };

        var proprietarios = new List<Proprietario>();
        var veiculos = new List<Veiculo>();
        for (var i = 0; i < nomesClientes.Length; i++)
        {
            var userId = await CriarUsuarioAsync(userManager, $"cliente{i + 1}@teste.com", Perfis.Cliente);

            var proprietario = new Proprietario
            {
                Nome = nomesClientes[i],
                NomeSocial = i == 3 ? "Ana Clara Ferreira" : null,
                CPF = ValidadorCpf.CompletarDigitos((123456700 + i * 13).ToString()),
                Contato = $"(11) 9{8100 + i}-{1000 + i * 7}",
                UserId = userId
            };
            proprietario.RegistrarConsentimento(true);
            proprietarios.Add(proprietario);

            var veiculo = new Veiculo { Placa = $"ABC{1000 + i}", Marca = marcas[i], Modelo = modelos[i], Ano = 2015 + i };
            veiculo.ProprietariosVinculados.Add(new VeiculoProprietario { Proprietario = proprietario });
            veiculos.Add(veiculo);
        }
        context.Proprietarios.AddRange(proprietarios);
        context.Veiculos.AddRange(veiculos);
        await context.SaveChangesAsync();

        // ===== 4) ORDENS DE SERVIÇO em todas as etapas do fluxo =====
        OrdemServico NovaOS(int i, int mecanico, string relato, int diasAtras) =>
            new(veiculos[i].Id, proprietarios[i].Id, mecanicos[mecanico].Id, relato, hoje.AddDays(-diasAtras));

        var os1 = NovaOS(0, 0, "Barulho estranho no motor ao acelerar.", 2);                          // Aberta
        var os2 = NovaOS(1, 3, "Freio fazendo barulho ao frear.", 5);                                  // Aguardando
        var os3 = NovaOS(2, 0, "Revisão dos 40 mil km.", 8);                                           // Aprovada
        var os4 = NovaOS(3, 1, "Suspensão dianteira com folga.", 10);                                  // Em execução
        var os5 = NovaOS(4, 2, "Carro não liga pela manhã.", 15);                                      // Concluída (este mês)
        var os6 = NovaOS(5, 2, "Ar condicionado não gela.", 20);                                       // Reprovada
        var os7 = NovaOS(6, 1, "Troca de pneus.", 25);                                                 // Aguardando
        var os8 = NovaOS(7, 3, "Embreagem patinando.", 38);                                            // Concluída (mês passado)
        var os9 = NovaOS(0, 0, "Troca de óleo e filtros.", 65);                                        // Concluída (2 meses)
        var os10 = NovaOS(2, 3, "Pastilhas de freio gastas.", 95);                                     // Concluída (3 meses)

        var ordens = new[] { os1, os2, os3, os4, os5, os6, os7, os8, os9, os10 };
        context.OrdensServicos.AddRange(ordens);
        await context.SaveChangesAsync();

        // Orçamentos (peças + horas)
        Orcar(os2, mecanicos[3], "Pastilhas de freio gastas, necessária troca.", 2, (pecas[3], 1), (pecas[11], 1));
        Orcar(os3, mecanicos[0], "Troca de óleo, filtros e velas.", 3, (pecas[6], 4), (pecas[0], 1), (pecas[1], 1), (pecas[2], 4));
        Orcar(os4, mecanicos[1], "Troca dos amortecedores dianteiros.", 4, (pecas[8], 2));
        Orcar(os5, mecanicos[2], "Bateria sem carga, substituída.", 1, (pecas[7], 1));
        Orcar(os6, mecanicos[2], "Necessária recarga de gás e troca do compressor.", 5);
        Orcar(os7, mecanicos[1], "Pneus carecas, troca dos 4.", 2, (pecas[9], 4));
        Orcar(os8, mecanicos[3], "Kit de embreagem substituído.", 6, (pecas[13], 1));
        Orcar(os9, mecanicos[0], "Troca de óleo e filtro.", 1, (pecas[6], 4), (pecas[0], 1));
        Orcar(os10, mecanicos[3], "Troca das pastilhas e fluido de freio.", 2, (pecas[3], 1), (pecas[11], 1));

        os6.Reprovar("Valor muito alto, vou pensar.");

        // Grava os orçamentos antes das aprovações: no SQL Server a trigger
        // trg_OSPecas_BloqueiaAposAprovacao não aceita incluir peças em O.S. já aprovada
        await context.SaveChangesAsync();

        // Aprovação com baixa de estoque
        Aprovar(context, os3, hoje.AddDays(-7));
        Aprovar(context, os4, hoje.AddDays(-9));
        Aprovar(context, os5, hoje.AddDays(-14));
        Aprovar(context, os8, hoje.AddDays(-37));
        Aprovar(context, os9, hoje.AddDays(-64));
        Aprovar(context, os10, hoje.AddDays(-94));

        foreach (var os in new[] { os4, os5, os8, os9, os10 })
            os.IniciarExecucao();

        os5.Concluir(hoje.AddDays(-12));
        os8.Concluir(hoje.AddDays(-35));
        os9.Concluir(hoje.AddDays(-63));
        os10.Concluir(hoje.AddDays(-92));

        os5.Avaliar(5, "Atendimento rápido e orçamento bem explicado.");
        os9.Avaliar(4, null);

        await context.SaveChangesAsync();
    }

    private static Peca NovaPeca(string codigo, string descricao, decimal custo, decimal margem, int minimo) =>
        new() { Codigo = codigo, Descricao = descricao, PrecoCusto = custo, MargemLucro = margem, EstoqueMinimo = minimo };

    private static void Orcar(OrdemServico os, Mecanico mecanico, string diagnostico, decimal horas, params (Peca Peca, int Qtd)[] itens)
    {
        foreach (var (peca, qtd) in itens)
            os.AdicionarPeca(peca, qtd);
        os.EnviarOrcamento(diagnostico, horas, mecanico.ValorHora);
    }

    private static void Aprovar(ApplicationDbContext context, OrdemServico os, DateTime data)
    {
        os.Aprovar(data);
        foreach (var item in os.PecasUsadas)
            context.MovimentacoesEstoque.Add(item.Peca!.BaixarParaOrdemServico(item.Quantidade, os.Id, null));
    }

    private static async Task<string> CriarUsuarioAsync(UserManager<IdentityUser> userManager, string email, string perfil)
    {
        var usuario = await userManager.FindByEmailAsync(email);
        if (usuario == null)
        {
            usuario = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            await userManager.CreateAsync(usuario, SenhaPadrao);
        }

        if (!await userManager.IsInRoleAsync(usuario, perfil))
            await userManager.AddToRoleAsync(usuario, perfil);

        return usuario.Id;
    }
}

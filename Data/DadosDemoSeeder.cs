using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Models;

namespace OficinaSystem.Data
{
    public static class DadosDemoSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // Se já existem proprietários, não cria de novo (evita duplicar a cada start)
            if (await context.Proprietarios.AnyAsync())
                return;

            const string senhaPadrao = "123456";

            // ===== 1) PEÇAS (15) =====
            var pecas = new List<Peca>
            {
                new() { Codigo = "P001", Descricao = "Filtro de Óleo", PrecoCusto = 25.00m },
                new() { Codigo = "P002", Descricao = "Filtro de Ar", PrecoCusto = 35.00m },
                new() { Codigo = "P003", Descricao = "Vela de Ignição", PrecoCusto = 18.00m },
                new() { Codigo = "P004", Descricao = "Pastilha de Freio Dianteira", PrecoCusto = 120.00m },
                new() { Codigo = "P005", Descricao = "Disco de Freio", PrecoCusto = 180.00m },
                new() { Codigo = "P006", Descricao = "Correia Dentada", PrecoCusto = 95.00m },
                new() { Codigo = "P007", Descricao = "Óleo Motor 5W30 (litro)", PrecoCusto = 38.00m },
                new() { Codigo = "P008", Descricao = "Bateria 60Ah", PrecoCusto = 320.00m },
                new() { Codigo = "P009", Descricao = "Amortecedor Dianteiro", PrecoCusto = 210.00m },
                new() { Codigo = "P010", Descricao = "Pneu Aro 15", PrecoCusto = 280.00m },
                new() { Codigo = "P011", Descricao = "Lâmpada Farol H4", PrecoCusto = 22.00m },
                new() { Codigo = "P012", Descricao = "Fluido de Freio DOT4", PrecoCusto = 28.00m },
                new() { Codigo = "P013", Descricao = "Filtro de Combustível", PrecoCusto = 42.00m },
                new() { Codigo = "P014", Descricao = "Kit Embreagem", PrecoCusto = 480.00m },
                new() { Codigo = "P015", Descricao = "Radiador", PrecoCusto = 350.00m }
            };
            context.Pecas.AddRange(pecas);
            await context.SaveChangesAsync();

            // ===== 2) MECÂNICOS (4) com login =====
            var especialidades = new[] { "Motor", "Suspensão", "Elétrica", "Freios" };
            var valoresHora = new[] { 80.00m, 75.00m, 90.00m, 70.00m };
            var nomesMec = new[] { "Carlos Silva", "Roberto Souza", "Anderson Lima", "Marcos Pereira" };
            var mecanicos = new List<Mecanico>();

            for (int i = 0; i < 4; i++)
            {
                var email = $"mecanico{i + 1}@teste.com";
                var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                await userManager.CreateAsync(user, senhaPadrao);
                await userManager.AddToRoleAsync(user, "Mecanico");

                var mec = new Mecanico
                {
                    Nome = nomesMec[i],
                    Especialidade = especialidades[i],
                    ValorHora = valoresHora[i],
                    UserId = user.Id
                };
                mecanicos.Add(mec);
            }
            context.Mecanicos.AddRange(mecanicos);
            await context.SaveChangesAsync();

            // ===== 3) CLIENTES (8) com login + VEÍCULOS (1 cada) =====
            var nomesClientes = new[]
            {
                "João Oliveira", "Maria Santos", "Pedro Costa", "Ana Ferreira",
                "Lucas Almeida", "Juliana Rodrigues", "Felipe Carvalho", "Camila Martins"
            };
            var marcas = new[] { "Volkswagen", "Fiat", "Chevrolet", "Ford", "Toyota", "Honda", "Hyundai", "Renault" };
            var modelos = new[] { "Gol", "Uno", "Onix", "Ka", "Corolla", "Civic", "HB20", "Sandero" };

            var proprietarios = new List<Proprietario>();
            var veiculos = new List<Veiculo>();

            for (int i = 0; i < 8; i++)
            {
                var email = $"cliente{i + 1}@teste.com";
                var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                await userManager.CreateAsync(user, senhaPadrao);
                await userManager.AddToRoleAsync(user, "Cliente");

                var prop = new Proprietario
                {
                    Nome = nomesClientes[i],
                    CPF = $"{10000000000 + i}",  // CPF fictício de 11 dígitos
                    Contato = $"(11) 9{1000 + i}0-00{i}0",
                    Ativo = true,
                    UserId = user.Id
                };
                proprietarios.Add(prop);

                var veic = new Veiculo
                {
                    Placa = $"ABC{1000 + i}",
                    Marca = marcas[i],
                    Modelo = modelos[i],
                    Ano = 2015 + i
                };
                veiculos.Add(veic);
            }
            context.Proprietarios.AddRange(proprietarios);
            context.Veiculos.AddRange(veiculos);
            await context.SaveChangesAsync();

            // Vincula cada veículo ao seu cliente (1:1 nesse caso)
            var vinculos = new List<VeiculoProprietario>();
            for (int i = 0; i < 8; i++)
            {
                vinculos.Add(new VeiculoProprietario
                {
                    VeiculoId = veiculos[i].Id,
                    ProprietarioId = proprietarios[i].Id
                });
            }
            context.VeiculoProprietarios.AddRange(vinculos);
            await context.SaveChangesAsync();

            // ===== 4) ORDENS DE SERVIÇO (8) em status variados =====
            // Datas espalhadas nos últimos meses para o gráfico de receita
            var hoje = DateTime.Now;

            var ordens = new List<OrdemServico>
            {
                // OS 1 - Aberta (mecânico vai preencher)
                new() {
                    VeiculoId = veiculos[0].Id, ProprietarioId = proprietarios[0].Id, MecanicoId = mecanicos[0].Id,
                    DescricaoProblema = "Barulho estranho no motor ao acelerar.",
                    Status = StatusOrdemServico.Aberta,
                    DataAbertura = hoje.AddDays(-2)
                },
                // OS 2 - Aguardando Aprovação
                new() {
                    VeiculoId = veiculos[1].Id, ProprietarioId = proprietarios[1].Id, MecanicoId = mecanicos[1].Id,
                    DescricaoProblema = "Freio fazendo barulho ao frear.",
                    DiagnosticoResponsavel = "Pastilhas de freio gastas, necessária troca.",
                    HorasTrabalhadas = 2,
                    Status = StatusOrdemServico.AguardandoAprovacao,
                    DataAbertura = hoje.AddDays(-5)
                },
                // OS 3 - Aprovada (autorizado pra realizar)
                new() {
                    VeiculoId = veiculos[2].Id, ProprietarioId = proprietarios[2].Id, MecanicoId = mecanicos[2].Id,
                    DescricaoProblema = "Revisão dos 40 mil km.",
                    DiagnosticoResponsavel = "Troca de óleo, filtros e velas.",
                    HorasTrabalhadas = 3,
                    Status = StatusOrdemServico.Aprovada,
                    DataAbertura = hoje.AddDays(-8)
                },
                // OS 4 - Em Execução
                new() {
                    VeiculoId = veiculos[3].Id, ProprietarioId = proprietarios[3].Id, MecanicoId = mecanicos[3].Id,
                    DescricaoProblema = "Suspensão dianteira com folga.",
                    DiagnosticoResponsavel = "Troca de amortecedores dianteiros.",
                    HorasTrabalhadas = 4,
                    Status = StatusOrdemServico.EmExecucao,
                    DataAbertura = hoje.AddDays(-10)
                },
                // OS 5 - Concluída (mês atual)
                new() {
                    VeiculoId = veiculos[4].Id, ProprietarioId = proprietarios[4].Id, MecanicoId = mecanicos[0].Id,
                    DescricaoProblema = "Troca de bateria.",
                    DiagnosticoResponsavel = "Bateria sem carga, substituída.",
                    HorasTrabalhadas = 1,
                    Status = StatusOrdemServico.Concluida,
                    DataAbertura = hoje.AddDays(-15)
                },
                // OS 6 - Reprovada (não autorizado)
                new() {
                    VeiculoId = veiculos[5].Id, ProprietarioId = proprietarios[5].Id, MecanicoId = mecanicos[1].Id,
                    DescricaoProblema = "Ar condicionado não gela.",
                    DiagnosticoResponsavel = "Necessária recarga de gás e troca do compressor.",
                    HorasTrabalhadas = 5,
                    Status = StatusOrdemServico.Reprovada,
                    JustificativaReprovacao = "Valor muito alto, vou pensar.",
                    DataAbertura = hoje.AddDays(-20)
                },
                // OS 7 - Aguardando Aprovação (outra)
                new() {
                    VeiculoId = veiculos[6].Id, ProprietarioId = proprietarios[6].Id, MecanicoId = mecanicos[2].Id,
                    DescricaoProblema = "Troca de pneus.",
                    DiagnosticoResponsavel = "Pneus carecas, troca dos 4.",
                    HorasTrabalhadas = 2,
                    Status = StatusOrdemServico.AguardandoAprovacao,
                    DataAbertura = hoje.AddDays(-25)
                },
                // OS 8 - Concluída (mês passado, pra ter dado em outro mês no gráfico)
                new() {
                    VeiculoId = veiculos[7].Id, ProprietarioId = proprietarios[7].Id, MecanicoId = mecanicos[3].Id,
                    DescricaoProblema = "Embreagem patinando.",
                    DiagnosticoResponsavel = "Kit de embreagem substituído.",
                    HorasTrabalhadas = 6,
                    Status = StatusOrdemServico.Concluida,
                    DataAbertura = hoje.AddMonths(-1).AddDays(-3)
                }
            };
            context.OrdensServicos.AddRange(ordens);
            await context.SaveChangesAsync();

            // ===== 5) Adiciona PEÇAS em algumas O.S. (pra ter valor e dados pro gráfico) =====
            var osPecas = new List<OrdemServicoPeca>
            {
                // OS 2 (freio): pastilhas + fluido
                new() { OrdemServicoId = ordens[1].Id, PecaId = pecas[3].Id, Quantidade = 1, PrecoUnitario = pecas[3].PrecoVenda },
                new() { OrdemServicoId = ordens[1].Id, PecaId = pecas[11].Id, Quantidade = 1, PrecoUnitario = pecas[11].PrecoVenda },

                // OS 3 (revisão): óleo + filtros + velas
                new() { OrdemServicoId = ordens[2].Id, PecaId = pecas[6].Id, Quantidade = 4, PrecoUnitario = pecas[6].PrecoVenda },
                new() { OrdemServicoId = ordens[2].Id, PecaId = pecas[0].Id, Quantidade = 1, PrecoUnitario = pecas[0].PrecoVenda },
                new() { OrdemServicoId = ordens[2].Id, PecaId = pecas[1].Id, Quantidade = 1, PrecoUnitario = pecas[1].PrecoVenda },
                new() { OrdemServicoId = ordens[2].Id, PecaId = pecas[2].Id, Quantidade = 4, PrecoUnitario = pecas[2].PrecoVenda },

                // OS 4 (suspensão): amortecedores
                new() { OrdemServicoId = ordens[3].Id, PecaId = pecas[8].Id, Quantidade = 2, PrecoUnitario = pecas[8].PrecoVenda },

                // OS 5 (bateria)
                new() { OrdemServicoId = ordens[4].Id, PecaId = pecas[7].Id, Quantidade = 1, PrecoUnitario = pecas[7].PrecoVenda },

                // OS 7 (pneus)
                new() { OrdemServicoId = ordens[6].Id, PecaId = pecas[9].Id, Quantidade = 4, PrecoUnitario = pecas[9].PrecoVenda },

                // OS 8 (embreagem)
                new() { OrdemServicoId = ordens[7].Id, PecaId = pecas[13].Id, Quantidade = 1, PrecoUnitario = pecas[13].PrecoVenda }
            };
            context.OrdemServicoPecas.AddRange(osPecas);
            await context.SaveChangesAsync();
        }
    }
}
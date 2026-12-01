using Microsoft.EntityFrameworkCore;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Application.Abstractions;

// Contrato de acesso a dados usado pelos serviços. A implementação concreta (EF Core + SQL Server)
// fica na camada Infrastructure: a Application não sabe qual banco está por trás.
public interface IApplicationDbContext
{
    DbSet<Proprietario> Proprietarios { get; }
    DbSet<Veiculo> Veiculos { get; }
    DbSet<VeiculoProprietario> VeiculoProprietarios { get; }
    DbSet<Mecanico> Mecanicos { get; }
    DbSet<Peca> Pecas { get; }
    DbSet<OrdemServico> OrdensServicos { get; }
    DbSet<OrdemServicoPeca> OrdemServicoPecas { get; }
    DbSet<MovimentacaoEstoque> MovimentacoesEstoque { get; }
    DbSet<HistoricoStatusOS> HistoricoStatusOS { get; }
    DbSet<FotoOrdemServico> FotosOrdemServico { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

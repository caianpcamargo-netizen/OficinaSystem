using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Domain.Entities;
using OficinaSystem.Domain.Enums;

namespace OficinaSystem.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Proprietario> Proprietarios => Set<Proprietario>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<VeiculoProprietario> VeiculoProprietarios => Set<VeiculoProprietario>();
    public DbSet<Mecanico> Mecanicos => Set<Mecanico>();
    public DbSet<Peca> Pecas => Set<Peca>();
    public DbSet<OrdemServico> OrdensServicos => Set<OrdemServico>();
    public DbSet<OrdemServicoPeca> OrdemServicoPecas => Set<OrdemServicoPeca>();
    public DbSet<MovimentacaoEstoque> MovimentacoesEstoque => Set<MovimentacaoEstoque>();
    public DbSet<HistoricoStatusOS> HistoricoStatusOS => Set<HistoricoStatusOS>();
    public DbSet<FotoOrdemServico> FotosOrdemServico => Set<FotoOrdemServico>();

    // No SQL Server, a trigger trg_OS_HistoricoStatus grava a linha do tempo da O.S.
    // No banco em memória (modo demonstração) não há triggers, então a aplicação faz o mesmo registro.
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        if (Database.IsRelational())
            return base.SaveChanges(acceptAllChangesOnSuccess);

        var mudancas = MudancasDeStatus();
        var resultado = base.SaveChanges(acceptAllChangesOnSuccess);

        if (RegistrarHistorico(mudancas))
            base.SaveChanges(acceptAllChangesOnSuccess);

        return resultado;
    }

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        if (Database.IsRelational())
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

        var mudancas = MudancasDeStatus();
        var resultado = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

        if (RegistrarHistorico(mudancas))
            await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

        return resultado;
    }

    // O.S. novas ou com status alterado neste salvamento (com o status anterior)
    private List<(OrdemServico Ordem, StatusOrdemServico? Anterior)> MudancasDeStatus() =>
        ChangeTracker.Entries<OrdemServico>()
            .Where(e => e.State == EntityState.Added ||
                        (e.State == EntityState.Modified && e.Property(o => o.Status).IsModified &&
                         !Equals(e.Property(o => o.Status).OriginalValue, e.Property(o => o.Status).CurrentValue)))
            .Select(e => (e.Entity, e.State == EntityState.Added ? (StatusOrdemServico?)null : e.Property(o => o.Status).OriginalValue))
            .ToList();

    // Chamado depois do salvamento, quando as O.S. novas já têm Id
    private bool RegistrarHistorico(List<(OrdemServico Ordem, StatusOrdemServico? Anterior)> mudancas)
    {
        foreach (var (ordem, anterior) in mudancas)
            HistoricoStatusOS.Add(new HistoricoStatusOS { OrdemServicoId = ordem.Id, StatusAnterior = anterior, StatusNovo = ordem.Status, DataAlteracao = DateTime.Now });
        return mudancas.Count > 0;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurações de cada tabela ficam em Persistence/Configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}

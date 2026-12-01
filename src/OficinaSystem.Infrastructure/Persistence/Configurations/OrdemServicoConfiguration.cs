using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Infrastructure.Persistence.Configurations;

public class OrdemServicoConfiguration : IEntityTypeConfiguration<OrdemServico>
{
    public void Configure(EntityTypeBuilder<OrdemServico> builder)
    {
        builder.ToTable("OrdensServicos", t => t.HasTrigger("trg_OS_HistoricoStatus"));

        builder.Property(o => o.DescricaoProblema).IsRequired().HasMaxLength(1000);
        builder.Property(o => o.DiagnosticoResponsavel).HasMaxLength(2000);
        builder.Property(o => o.JustificativaReprovacao).HasMaxLength(1000);
        builder.Property(o => o.FeedbackCliente).HasMaxLength(1000);
        builder.Property(o => o.HorasTrabalhadas).HasPrecision(8, 2);
        builder.Property(o => o.ValorHoraAplicado).HasPrecision(18, 2);

        // Restrict: apagar cliente/veículo/mecânico NÃO pode apagar o histórico de O.S.
        builder.HasOne(o => o.Veiculo).WithMany().HasForeignKey(o => o.VeiculoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(o => o.Proprietario).WithMany().HasForeignKey(o => o.ProprietarioId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(o => o.Mecanico).WithMany(m => m.OrdensServicos).HasForeignKey(o => o.MecanicoId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.PecasUsadas).WithOne(p => p.OrdemServico).HasForeignKey(p => p.OrdemServicoId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(o => o.Fotos).WithOne(f => f.OrdemServico).HasForeignKey(f => f.OrdemServicoId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(o => o.Historico).WithOne(h => h.OrdemServico).HasForeignKey(h => h.OrdemServicoId).OnDelete(DeleteBehavior.Cascade);

        // Índices para as consultas mais frequentes (listas, dashboard, portais)
        builder.HasIndex(o => o.Status);
        builder.HasIndex(o => o.DataAbertura);
        builder.HasIndex(o => o.DataConclusao);
    }
}

public class OrdemServicoPecaConfiguration : IEntityTypeConfiguration<OrdemServicoPeca>
{
    public void Configure(EntityTypeBuilder<OrdemServicoPeca> builder)
    {
        builder.ToTable("OrdemServicoPecas", t => t.HasTrigger("trg_OSPecas_BloqueiaAposAprovacao"));

        builder.Property(p => p.PrecoUnitario).HasPrecision(18, 2);
        builder.Property(p => p.CustoUnitario).HasPrecision(18, 2);

        // Restrict: não deixa apagar uma peça que já foi usada em O.S.
        builder.HasOne(p => p.Peca).WithMany().HasForeignKey(p => p.PecaId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class HistoricoStatusOSConfiguration : IEntityTypeConfiguration<HistoricoStatusOS>
{
    public void Configure(EntityTypeBuilder<HistoricoStatusOS> builder)
    {
        builder.ToTable("HistoricoStatusOS");
        builder.Property(h => h.UsuarioId).HasMaxLength(450);
        builder.Property(h => h.DataAlteracao).HasDefaultValueSql("GETDATE()");
        builder.HasIndex(h => new { h.OrdemServicoId, h.DataAlteracao });
    }
}

public class FotoOrdemServicoConfiguration : IEntityTypeConfiguration<FotoOrdemServico>
{
    public void Configure(EntityTypeBuilder<FotoOrdemServico> builder)
    {
        builder.ToTable("FotosOrdemServico");
        builder.Property(f => f.CaminhoArquivo).IsRequired().HasMaxLength(300);
        builder.Property(f => f.Descricao).HasMaxLength(300);
        builder.Property(f => f.UsuarioId).HasMaxLength(450);
    }
}

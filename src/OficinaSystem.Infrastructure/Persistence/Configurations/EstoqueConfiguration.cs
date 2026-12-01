using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Infrastructure.Persistence.Configurations;

public class PecaConfiguration : IEntityTypeConfiguration<Peca>
{
    public void Configure(EntityTypeBuilder<Peca> builder)
    {
        // HasTrigger avisa o EF Core que a tabela tem trigger (desliga o OUTPUT no INSERT/UPDATE,
        // que o SQL Server não permite junto com triggers)
        builder.ToTable("Pecas", t => t.HasTrigger("trg_Pecas_ImpedeEstoqueNegativo"));

        builder.Property(p => p.Codigo).IsRequired().HasMaxLength(30);
        builder.Property(p => p.Descricao).IsRequired().HasMaxLength(150);
        builder.Property(p => p.PrecoCusto).HasPrecision(18, 2);
        builder.Property(p => p.MargemLucro).HasPrecision(7, 2).HasDefaultValue(30m).HasSentinel(30m);
        builder.Property(p => p.Ativo).HasDefaultValue(true).HasSentinel(true);

        builder.HasIndex(p => p.Codigo).IsUnique();
    }
}

public class MovimentacaoEstoqueConfiguration : IEntityTypeConfiguration<MovimentacaoEstoque>
{
    public void Configure(EntityTypeBuilder<MovimentacaoEstoque> builder)
    {
        builder.ToTable("MovimentacoesEstoque", t => t.HasTrigger("trg_MovimentacoesEstoque_Imutavel"));

        builder.Property(m => m.CustoUnitario).HasPrecision(18, 2);
        builder.Property(m => m.Observacao).HasMaxLength(300);
        builder.Property(m => m.UsuarioId).HasMaxLength(450);
        builder.Property(m => m.Data).HasDefaultValueSql("GETDATE()");

        builder.HasOne(m => m.Peca)
            .WithMany()
            .HasForeignKey(m => m.PecaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.OrdemServico)
            .WithMany()
            .HasForeignKey(m => m.OrdemServicoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => new { m.PecaId, m.Data });
    }
}

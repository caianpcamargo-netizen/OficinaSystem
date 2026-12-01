using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OficinaSystem.Domain.Entities;

namespace OficinaSystem.Infrastructure.Persistence.Configurations;

public class ProprietarioConfiguration : IEntityTypeConfiguration<Proprietario>
{
    public void Configure(EntityTypeBuilder<Proprietario> builder)
    {
        builder.ToTable("Proprietarios");
        builder.Property(p => p.Nome).IsRequired().HasMaxLength(150);
        builder.Property(p => p.NomeSocial).HasMaxLength(150);
        builder.Property(p => p.CPF).IsRequired().HasMaxLength(11);
        builder.Property(p => p.Contato).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Ativo).HasDefaultValue(true).HasSentinel(true);
        builder.Property(p => p.UserId).HasMaxLength(450);

        builder.HasIndex(p => p.CPF).IsUnique();
        builder.HasIndex(p => p.UserId);
    }
}

public class VeiculoConfiguration : IEntityTypeConfiguration<Veiculo>
{
    public void Configure(EntityTypeBuilder<Veiculo> builder)
    {
        builder.ToTable("Veiculos");
        builder.Property(v => v.Placa).IsRequired().HasMaxLength(7);
        builder.Property(v => v.Marca).IsRequired().HasMaxLength(60);
        builder.Property(v => v.Modelo).IsRequired().HasMaxLength(60);
        builder.Property(v => v.Ativo).HasDefaultValue(true).HasSentinel(true);

        builder.HasIndex(v => v.Placa).IsUnique();
    }
}

public class VeiculoProprietarioConfiguration : IEntityTypeConfiguration<VeiculoProprietario>
{
    public void Configure(EntityTypeBuilder<VeiculoProprietario> builder)
    {
        builder.ToTable("VeiculoProprietarios");
        builder.HasKey(vp => new { vp.VeiculoId, vp.ProprietarioId });

        builder.HasOne(vp => vp.Veiculo)
            .WithMany(v => v.ProprietariosVinculados)
            .HasForeignKey(vp => vp.VeiculoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(vp => vp.Proprietario)
            .WithMany(p => p.VeiculosVinculados)
            .HasForeignKey(vp => vp.ProprietarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class MecanicoConfiguration : IEntityTypeConfiguration<Mecanico>
{
    public void Configure(EntityTypeBuilder<Mecanico> builder)
    {
        builder.ToTable("Mecanicos");
        builder.Property(m => m.Nome).IsRequired().HasMaxLength(150);
        builder.Property(m => m.Especialidade).HasMaxLength(60);
        builder.Property(m => m.ValorHora).HasPrecision(18, 2);
        builder.Property(m => m.Ativo).HasDefaultValue(true).HasSentinel(true);
        builder.Property(m => m.UserId).HasMaxLength(450);

        builder.HasIndex(m => m.UserId);
    }
}

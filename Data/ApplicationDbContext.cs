using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Models;

namespace OficinaSystem.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // Tabelas de negócio
    public DbSet<Proprietario> Proprietarios { get; set; }
    public DbSet<Veiculo> Veiculos { get; set; }
    public DbSet<VeiculoProprietario> VeiculoProprietarios { get; set; }
    public DbSet<OrdemServico> OrdensServicos { get; set; }
    public DbSet<Mecanico> Mecanicos { get; set; }
    public DbSet<Peca> Pecas { get; set; }
    public DbSet<OrdemServicoPeca> OrdemServicoPecas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Chave composta da tabela de ligação Veículo-Proprietário
        modelBuilder.Entity<VeiculoProprietario>()
            .HasKey(vp => new { vp.VeiculoId, vp.ProprietarioId });

        // CPF único
        modelBuilder.Entity<Proprietario>()
            .HasIndex(p => p.CPF)
            .IsUnique();

        // Placa única
        modelBuilder.Entity<Veiculo>()
            .HasIndex(v => v.Placa)
            .IsUnique();

        // Relacionamento O.S. -> Peças usadas (com delete em cascata)
        modelBuilder.Entity<OrdemServicoPeca>()
            .HasOne(osp => osp.OrdemServico)
            .WithMany(os => os.PecasUsadas)
            .HasForeignKey(osp => osp.OrdemServicoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relacionamento Peça -> usos em O.S. (sem delete em cascata - não deixa apagar peça em uso)
        modelBuilder.Entity<OrdemServicoPeca>()
            .HasOne(osp => osp.Peca)
            .WithMany()
            .HasForeignKey(osp => osp.PecaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
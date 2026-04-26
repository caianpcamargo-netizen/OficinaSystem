using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // // Importa as tabelas de segurança do Identity
using Microsoft.EntityFrameworkCore;
using OficinaSystem.Models;

namespace OficinaSystem.Data;

// // Mudamos de 'DbContext' para 'IdentityDbContext' para que o banco aceite tabelas de login
public class ApplicationDbContext : IdentityDbContext
{
    // // Construtor padrão que passa as configurações de conexão para o motor do Identity
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // // Suas tabelas de negócio (O que já tínhamos feito)
    public DbSet<Proprietario> Proprietarios { get; set; }
    public DbSet<Veiculo> Veiculos { get; set; }
    public DbSet<VeiculoProprietario> VeiculoProprietarios { get; set; }
    public DbSet<OrdemServico> OrdensServicos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // // IMPORTANTE: Chama as configurações base do Identity primeiro
        base.OnModelCreating(modelBuilder);

        // // Configura a chave composta da tabela de ligação
        modelBuilder.Entity<VeiculoProprietario>()
            .HasKey(vp => new { vp.VeiculoId, vp.ProprietarioId });

        // // Garante que não existam CPFs repetidos
        modelBuilder.Entity<Proprietario>()
            .HasIndex(p => p.CPF)
            .IsUnique();

        // // Garante que não existam Placas repetidas
        modelBuilder.Entity<Veiculo>()
            .HasIndex(v => v.Placa)
            .IsUnique();
    }
}
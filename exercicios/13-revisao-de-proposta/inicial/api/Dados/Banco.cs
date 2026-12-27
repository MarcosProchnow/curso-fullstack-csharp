using Microsoft.EntityFrameworkCore;
using Oficina.Dominio;

namespace Oficina.Dados;

public class Banco(DbContextOptions<Banco> opcoes) : DbContext(opcoes)
{
    /// <summary>Compara sem diferenciar maiúsculas nem acentos: "jose" encontra "José".</summary>
    const string SemAcento = "Latin1_General_100_CI_AI";

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<Servico> Servicos => Set<Servico>();
    public DbSet<Peca> Pecas => Set<Peca>();
    public DbSet<Ordem> Ordens => Set<Ordem>();

    protected override void ConfigureConventions(ModelConfigurationBuilder c)
    {
        c.Properties<decimal>().HavePrecision(10, 2);
        c.Properties<EstadoOrdem>().HaveConversion<string>().HaveMaxLength(12);
    }

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<Cliente>(e =>
        {
            e.Property(c => c.Nome).HasMaxLength(100).UseCollation(SemAcento);
            e.Property(c => c.Telefone).HasMaxLength(11);
            e.Property(c => c.Email).HasMaxLength(150);
            e.HasIndex(c => c.Nome);
        });

        m.Entity<Veiculo>(e =>
        {
            e.Property(v => v.Placa).HasMaxLength(7);
            e.Property(v => v.Marca).HasMaxLength(50);
            e.Property(v => v.Modelo).HasMaxLength(50).UseCollation(SemAcento);
            e.HasIndex(v => v.Placa).IsUnique();
            e.HasOne(v => v.Cliente).WithMany(c => c.Veiculos).HasForeignKey(v => v.ClienteId).OnDelete(DeleteBehavior.Restrict);
        });

        m.Entity<Servico>(e =>
        {
            e.Property(s => s.Nome).HasMaxLength(100).UseCollation(SemAcento);
            e.ToTable(t => t.HasCheckConstraint("CK_Servicos_Preco", "[Preco] > 0"));
        });

        m.Entity<Peca>(e =>
        {
            e.Property(p => p.Codigo).HasMaxLength(20);
            e.Property(p => p.Nome).HasMaxLength(100).UseCollation(SemAcento);
            e.HasIndex(p => p.Codigo).IsUnique();
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Pecas_Preco", "[Preco] > 0");
                t.HasCheckConstraint("CK_Pecas_Estoque", "[Estoque] >= 0 AND [EstoqueMinimo] >= 0");
            });
        });

        m.Entity<Ordem>(e =>
        {
            e.Property(o => o.Problema).HasMaxLength(500);
            e.Property(o => o.MotivoCancelamento).HasMaxLength(200);
            e.HasOne(o => o.Veiculo).WithMany().HasForeignKey(o => o.VeiculoId).OnDelete(DeleteBehavior.Restrict);
        });

    }
}

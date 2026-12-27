using Microsoft.EntityFrameworkCore;
using Oficina.Dominio;

namespace Oficina.Dados;

public class Banco(DbContextOptions<Banco> opcoes) : DbContext(opcoes)
{
    /// <summary>Compara sem diferenciar maiúsculas nem acentos: "jose" encontra "José".</summary>
    const string SemAcento = "Latin1_General_100_CI_AI";

    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<Cliente>(e =>
        {
            e.Property(c => c.Nome).HasMaxLength(100).UseCollation(SemAcento);
            e.Property(c => c.Telefone).HasMaxLength(11);
            e.Property(c => c.Email).HasMaxLength(150);
            e.HasIndex(c => c.Nome);
        });

    }
}

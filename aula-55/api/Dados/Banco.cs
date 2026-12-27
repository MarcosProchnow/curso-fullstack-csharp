using Microsoft.EntityFrameworkCore;
using Oficina.Dominio;

namespace Oficina.Dados;

public class Banco(DbContextOptions<Banco> opcoes) : DbContext(opcoes)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<Cliente>(e =>
        {
            e.Property(c => c.Nome).HasMaxLength(100);
            e.Property(c => c.Telefone).HasMaxLength(11);
            e.Property(c => c.Email).HasMaxLength(150);
        });
    }
}

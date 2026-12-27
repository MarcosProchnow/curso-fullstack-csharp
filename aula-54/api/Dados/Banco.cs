using Microsoft.EntityFrameworkCore;
using Oficina.Dominio;

namespace Oficina.Dados;

public class Banco(DbContextOptions<Banco> opcoes) : DbContext(opcoes)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
}

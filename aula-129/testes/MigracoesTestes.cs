using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Testes;

/// <summary>Um banco que já tem dados recebe as mudanças novas. É o caso de quem já usa o sistema.</summary>
public class MigracoesTestes
{
    [Fact, Trait("Regra", "R13.4"), Trait("Regra", "R14.5")]
    public async Task Quem_ja_usava_o_sistema_continua_com_acesso_e_com_os_dados()
    {
        var conexao = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("OFICINA_TESTES_SQL")) { InitialCatalog = $"OficinaTestes_{Guid.NewGuid():N}" };
        await using var banco = new Banco(new DbContextOptionsBuilder<Banco>().UseSqlServer(conexao.ConnectionString).Options);
        try
        {
            await banco.GetService<IMigrator>().MigrateAsync("IndiceDoFaturamento");   // o sistema da aula 123
            await banco.Database.ExecuteSqlRawAsync("""
                INSERT INTO Usuarios (Nome, Login, SenhaHash, Perfil, Tentativas) VALUES ('Gerente', 'gerente', 'resumo', 'Gerente', 0);
                INSERT INTO Pecas (Codigo, Nome, Preco, Estoque, EstoqueMinimo) VALUES ('A', 'Com estoque', 1, 7, 0), ('B', 'Sem estoque', 1, 0, 0);
                """);

            await banco.Database.MigrateAsync();

            Assert.True((await banco.Usuarios.SingleAsync()).Ativo);
            var saldo = await banco.Movimentos.Include(m => m.Peca).SingleAsync();   // só a peça com estoque
            Assert.Equal(("A", TipoMovimento.SaldoInicial, 7, 7, null), (saldo.Peca!.Codigo, saldo.Tipo, saldo.Quantidade, saldo.SaldoDepois, saldo.UsuarioId));
        }
        finally
        {
            await banco.Database.EnsureDeletedAsync();
        }
    }
}

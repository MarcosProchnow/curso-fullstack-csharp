using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Testes;

public class AcessoTestes(ApiDeTeste api) : TesteDaApi(api)
{
    [Fact, Trait("Regra", "R9.1"), Trait("Regra", "R9.6")]
    public async Task Senha_curta_e_recusada_e_a_gravada_nao_aparece()
    {
        await Api.NoBancoAsync(async (banco, servicos) =>
        {
            var acesso = servicos.GetRequiredService<Acesso>();
            await Assert.ThrowsAsync<InvalidOperationException>(() => acesso.CriarSeFaltarAsync("novo", "Novo", "12345678901", Perfil.Atendente));
            await Assert.ThrowsAsync<InvalidOperationException>(() => acesso.CriarSeFaltarAsync("novo", "Novo", null, Perfil.Atendente));
            Assert.False(await acesso.CriarSeFaltarAsync("gerente", "Outro", "outra-senha-longa", Perfil.Gerente));
            var usuarios = await banco.Usuarios.AsNoTracking().ToListAsync();
            Assert.All(usuarios, u => Assert.DoesNotContain(ApiDeTeste.Senha, u.SenhaHash));
            Assert.Equal(2, usuarios.Select(u => u.SenhaHash).Distinct().Count());   // mesma senha, resumos diferentes
            return 0;
        });
    }

}

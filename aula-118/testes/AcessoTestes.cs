using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Testes;

public class AcessoTestes(ApiDeTeste api) : TesteDaApi(api)
{
    Task<HttpResponseMessage> Tentar(string login, string senha) =>
        Api.CreateClient().PostAsJsonAsync("/api/sessao", new { login, senha });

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

    [Fact, Trait("Regra", "R9.2")]
    public async Task Login_errado_nao_diz_se_o_usuario_existe()
    {
        var existe = await EsperarAsync(401, Tentar("gerente", "errada"));
        var naoExiste = await EsperarAsync(401, Tentar("ninguem", "errada"));
        Assert.Equal((string?)existe!["title"], (string?)naoExiste!["title"]);
    }

    [Fact, Trait("Regra", "R9.3")]
    public async Task Cinco_erros_bloqueiam_por_15_minutos()
    {
        for (var i = 0; i < 4; i++) await EsperarAsync(401, Tentar("atendente", "errada"));
        await EsperarAsync(200, Tentar("atendente", ApiDeTeste.Senha));   // acertar zera a conta
        for (var i = 0; i < 5; i++) await EsperarAsync(401, Tentar("atendente", "errada"));
        await EsperarAsync(401, Tentar("atendente", ApiDeTeste.Senha));
        await EsperarAsync(200, Tentar("gerente", ApiDeTeste.Senha));     // os outros continuam entrando
        Horario("2027-03-10T09:14:59-03:00");
        await EsperarAsync(401, Tentar("atendente", ApiDeTeste.Senha));
        Horario("2027-03-10T09:15:00-03:00");
        await EsperarAsync(200, Tentar("atendente", ApiDeTeste.Senha));
    }

    [Fact, Trait("Regra", "R9.3")]
    public async Task Tentativas_ao_mesmo_tempo_nao_passam_do_limite()
    {
        await Task.WhenAll(Enumerable.Range(0, 12).Select(_ => Tentar("atendente", "errada")));
        await EsperarAsync(401, Tentar("atendente", ApiDeTeste.Senha));
    }

    [Fact, Trait("Regra", "R9.4")]
    public async Task Sessao_fica_em_cookie_protegido_e_dura_8_horas()
    {
        var resposta = await Tentar("atendente", ApiDeTeste.Senha);
        var cookie = Assert.Single(resposta.Headers.GetValues("Set-Cookie")).ToLowerInvariant();
        Assert.Contains("httponly", cookie);
        Assert.Contains("samesite=strict", cookie);

        Horario("2027-03-10T16:59:00-03:00");
        await EsperarAsync(200, Atendente.GetAsync("/api/sessao"));
        Horario("2027-03-10T17:01:00-03:00");
        await EsperarAsync(401, Atendente.GetAsync("/api/sessao"));
    }

    [Fact, Trait("Regra", "R9.4")]
    public async Task Sair_encerra_a_sessao()
    {
        await EsperarAsync(204, Atendente.DeleteAsync("/api/sessao"));
        await EsperarAsync(401, Atendente.GetAsync("/api/clientes"));
    }

    [Theory, Trait("Regra", "R9.5")]
    [InlineData("GET", "clientes")]
    [InlineData("GET", "veiculos")]
    [InlineData("GET", "servicos")]
    [InlineData("GET", "pecas")]
    [InlineData("GET", "ordens")]
    [InlineData("GET", "painel")]
    [InlineData("GET", "sessao")]
    [InlineData("POST", "ordens/1/conclusao")]
    [InlineData("DELETE", "clientes/1")]
    public async Task Sem_login_a_api_responde_401(string metodo, string caminho) =>
        await EsperarAsync(401, Api.CreateClient().SendAsync(new HttpRequestMessage(new(metodo), $"/api/{caminho}")));

    [Fact, Trait("Regra", "R9.5")]
    public async Task Atendente_nao_faz_o_que_e_do_gerente()
    {
        var (servico, peca) = (await CriarServicoAsync(), await CriarPecaAsync());
        var s = new { nome = "Revisão", preco = 1m };
        var p = new { codigo = "X", nome = "Filtro", preco = 1m, estoque = 1, estoqueMinimo = 0 };
        await EsperarAsync(403, Atendente.PostAsJsonAsync("/api/servicos", s));
        await EsperarAsync(403, Atendente.PutAsJsonAsync($"/api/servicos/{servico}", s));
        await EsperarAsync(403, Atendente.DeleteAsync($"/api/servicos/{servico}"));
        await EsperarAsync(403, Atendente.PostAsJsonAsync("/api/pecas", p));
        await EsperarAsync(403, Atendente.PutAsJsonAsync($"/api/pecas/{peca}", p));
        await EsperarAsync(403, Atendente.DeleteAsync($"/api/pecas/{peca}"));
        await EsperarAsync(403, Atendente.PostAsJsonAsync($"/api/pecas/{peca}/entradas", new { quantidade = 1 }));
        await EsperarAsync(403, Atendente.GetAsync("/api/painel"));
        await EsperarAsync(200, Atendente.GetAsync("/api/pecas"));
        await EsperarAsync(200, Atendente.GetAsync("/api/servicos"));
    }

    [Fact, Trait("Regra", "R11.1")]
    public async Task Pedido_malformado_e_endereco_errado_tem_resposta_clara()
    {
        await EsperarAsync(400, Atendente.PostAsync("/api/clientes", new StringContent("{nome", null, "application/json")));
        await EsperarAsync(400, Atendente.GetAsync("/api/clientes?pagina=abc"));
        await EsperarAsync(404, Atendente.GetAsync("/api/clientes/999999"));
        Assert.Equal("Endereço não encontrado.", (string?)(await EsperarAsync(404, Atendente.GetAsync("/api/nada")))!["title"]);
    }

    [Fact, Trait("Regra", "R11.2")]
    public async Task Erro_inesperado_nao_expoe_detalhes()
    {
        await Api.NoBancoAsync((b, _) => b.Database.ExecuteSqlRawAsync("EXEC sp_rename 'Servicos', 'ServicosFora'"));
        try
        {
            var corpo = await EsperarAsync(500, Atendente.GetAsync("/api/servicos"));
            Assert.Equal("Algo deu errado. Tente de novo em instantes.", (string?)corpo!["title"]);
            Assert.DoesNotContain("Servicos", corpo.ToJsonString());
            Assert.DoesNotContain("xception", corpo.ToJsonString());
        }
        finally
        {
            await Api.NoBancoAsync((b, _) => b.Database.ExecuteSqlRawAsync("EXEC sp_rename 'ServicosFora', 'Servicos'"));
        }
    }
}

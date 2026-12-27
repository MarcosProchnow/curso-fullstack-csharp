using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Testes;

public class UsuariosTestes(ApiDeTeste api) : TesteDaApi(api)
{
    Task<HttpResponseMessage> Criar(string login, string senha = ApiDeTeste.Senha, string perfil = "Atendente") =>
        Gerente.PostAsJsonAsync("/api/usuarios", new { nome = "Maria Teste", login, senha, perfil });

    async Task<int> CriarUsuarioAsync(string login = "maria", string perfil = "Atendente") =>
        (int)(await EsperarAsync(201, Criar(login, perfil: perfil)))!["id"]!;

    Task<HttpResponseMessage> Mudar(int id, string acao, object? corpo = null) =>
        Gerente.PostAsJsonAsync($"/api/usuarios/{id}/{acao}", corpo ?? new { });

    Task<HttpResponseMessage> Tentar(string login, string senha = ApiDeTeste.Senha) =>
        Api.CreateClient().PostAsJsonAsync("/api/sessao", new { login, senha });

    Task<int> IdDoGerenteAsync() => Api.NoBancoAsync((b, _) => b.Usuarios.Where(u => u.Login == "gerente").Select(u => u.Id).SingleAsync());

    [Fact, Trait("Regra", "R13.1")]
    public async Task So_o_gerente_cuida_dos_usuarios()
    {
        var id = await CriarUsuarioAsync();
        var dados = new { nome = "Outro Nome", login = "outro", senha = ApiDeTeste.Senha, perfil = "Gerente" };
        foreach (var (http, codigo) in new[] { (Atendente, 403), (Api.CreateClient(), 401) })
        {
            await EsperarAsync(codigo, http.GetAsync("/api/usuarios"));
            await EsperarAsync(codigo, http.PostAsJsonAsync("/api/usuarios", dados));
            await EsperarAsync(codigo, http.PutAsJsonAsync($"/api/usuarios/{id}", dados));
            foreach (var acao in new[] { "desativacao", "reativacao", "senha" })
                await EsperarAsync(codigo, http.PostAsJsonAsync($"/api/usuarios/{id}/{acao}", dados));
        }
        Assert.Equal("Maria Teste", (string?)(await BuscarAsync("usuarios?busca=maria"))["itens"]![0]!["nome"]);
    }

    [Theory, Trait("Regra", "R13.2"), Trait("Regra", "R13.3")]
    [InlineData("ab", "123456789012", "login")]
    [InlineData("maria silva", "123456789012", "login")]
    [InlineData(" maria", "123456789012", "login")]
    [InlineData("maria", "12345678901", "senha")]
    [InlineData("maria", "            ", "senha")]
    public async Task Usuario_invalido_aponta_o_campo(string login, string senha, string campo)
    {
        var corpo = await EsperarAsync(400, Criar(login, senha));
        Assert.NotNull(Erro(corpo, campo));
        Assert.Single(corpo!["errors"]!.AsObject());
    }

    [Fact, Trait("Regra", "R13.2")]
    public async Task Login_repetido_e_recusado()
    {
        await EsperarAsync(201, Criar("ana", "123456789012"));
        await EsperarAsync(409, Criar("ANA"));
        var respostas = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => Criar("jose")));
        Assert.Equal([201, 409, 409, 409, 409, 409], respostas.Select(r => (int)r.StatusCode).Order());
    }

    [Fact, Trait("Regra", "R13.3")]
    public async Task A_senha_nunca_volta_na_resposta()
    {
        var criado = await EsperarAsync(201, Criar("maria"));
        var id = (int)criado!["id"]!;
        JsonNode?[] respostas = [criado, await BuscarAsync("usuarios"), await EsperarAsync(200, Mudar(id, "senha", new { senha = "Outra-senha-12" }))];
        Assert.All(respostas, r => Assert.DoesNotContain("senha", r!.ToJsonString(), StringComparison.OrdinalIgnoreCase));
        await EsperarAsync(401, Tentar("maria"));
        await EsperarAsync(200, Tentar("maria", "Outra-senha-12"));
    }

    [Fact, Trait("Regra", "R13.4")]
    public async Task Usuario_e_desativado_e_reativado_mas_nao_excluido()
    {
        var id = await CriarUsuarioAsync();
        await EsperarAsync(405, Gerente.DeleteAsync($"/api/usuarios/{id}"));
        await EsperarAsync(200, Mudar(id, "desativacao"));
        var recusa = await EsperarAsync(401, Tentar("maria"));
        Assert.Equal((string?)(await EsperarAsync(401, Tentar("ninguem")))!["title"], (string?)recusa!["title"]);   // R9.2 continua valendo
        Assert.False((bool)(await BuscarAsync("usuarios?busca=maria"))["itens"]![0]!["ativo"]!);
        await EsperarAsync(200, Mudar(id, "reativacao"));
        await EsperarAsync(200, Tentar("maria"));
        await EsperarAsync(404, Mudar(999_999, "desativacao"));
    }

    [Theory, Trait("Regra", "R13.5")]
    [InlineData("desativacao")]
    [InlineData("senha")]
    [InlineData("perfil")]
    public async Task Mudar_o_acesso_encerra_a_sessao_no_pedido_seguinte(string mudanca)
    {
        var id = await CriarUsuarioAsync();
        using var maria = await EntrarAsync("maria");
        await EsperarAsync(200, Gerente.PutAsJsonAsync($"/api/usuarios/{id}", new { nome = "Maria de Tal", perfil = "Atendente" }));
        await EsperarAsync(200, maria.GetAsync("/api/clientes"));   // só o nome mudou: continua

        await EsperarAsync(200, mudanca == "perfil"
            ? Gerente.PutAsJsonAsync($"/api/usuarios/{id}", new { nome = "Maria de Tal", perfil = "Gerente" })
            : Mudar(id, mudanca, new { senha = "Outra-senha-12" }));
        await EsperarAsync(401, maria.GetAsync("/api/clientes"));
        await EsperarAsync(200, Atendente.GetAsync("/api/clientes"));   // os outros continuam
    }

    [Fact, Trait("Regra", "R13.5")]
    public async Task Reativar_nao_devolve_a_sessao_antiga()
    {
        var id = await CriarUsuarioAsync();
        using var maria = await EntrarAsync("maria");
        await EsperarAsync(200, Mudar(id, "desativacao"));
        await EsperarAsync(200, Mudar(id, "reativacao"));
        await EsperarAsync(401, maria.GetAsync("/api/clientes"));
        // o mesmo navegador consegue entrar de novo
        await EsperarAsync(200, maria.PostAsJsonAsync("/api/sessao", new { login = "maria", senha = ApiDeTeste.Senha }));
        await EsperarAsync(200, maria.GetAsync("/api/clientes"));
    }

    [Fact, Trait("Regra", "R13.6")]
    public async Task O_ultimo_gerente_nao_sai()
    {
        var gerente = await IdDoGerenteAsync();
        await EsperarAsync(409, Mudar(gerente, "desativacao"));
        await EsperarAsync(409, Gerente.PutAsJsonAsync($"/api/usuarios/{gerente}", new { nome = "Gerente Teste", perfil = "Atendente" }));
        await EsperarAsync(200, Gerente.GetAsync("/api/usuarios"));   // nada mudou, nem a sessão

        var outra = await CriarUsuarioAsync("maria", "Gerente");
        await EsperarAsync(200, Mudar(outra, "desativacao"));
        await EsperarAsync(409, Mudar(gerente, "desativacao"));   // gerente desativada não conta
    }

    [Fact, Trait("Regra", "R13.6")]
    public async Task Dois_gerentes_saindo_ao_mesmo_tempo_sobra_um()
    {
        int[] gerentes = [await IdDoGerenteAsync(), await CriarUsuarioAsync("maria", "Gerente")];
        for (var rodada = 0; rodada < 10; rodada++)
        {
            var saiu = await Task.WhenAll(gerentes.Select(id => Api.NoBancoAsync(async (_, servicos) =>
            {
                try { await servicos.GetRequiredService<Equipe>().DesativarAsync(id); return true; }
                catch (RegraVioladaException) { return false; }
            })));
            Assert.Equal(1, saiu.Count(s => s));
            Assert.Equal(1, await Api.NoBancoAsync((b, _) => b.Usuarios.CountAsync(u => u.Ativo && u.Perfil == Perfil.Gerente)));
            foreach (var id in gerentes)
                await Api.NoBancoAsync((_, servicos) => servicos.GetRequiredService<Equipe>().ReativarAsync(id));
        }
    }

    [Fact, Trait("Regra", "R9.3")]
    public async Task Senha_nova_desfaz_o_bloqueio()
    {
        var id = await CriarUsuarioAsync();
        for (var i = 0; i < 5; i++) await EsperarAsync(401, Tentar("maria", "errada"));
        await EsperarAsync(401, Tentar("maria"));
        await EsperarAsync(200, Mudar(id, "senha", new { senha = "Outra-senha-12" }));
        await EsperarAsync(200, Tentar("maria", "Outra-senha-12"));
    }
}

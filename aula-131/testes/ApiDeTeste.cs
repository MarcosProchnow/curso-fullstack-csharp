using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Oficina.Dados;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Testes;

/// <summary>Relógio que o teste controla.</summary>
public class TempoDeTeste : TimeProvider
{
    public DateTimeOffset Agora { get; set; }
    public override DateTimeOffset GetUtcNow() => Agora;
}

/// <summary>Sobe a API na memória, com um banco novo no SQL Server. O banco é apagado no fim.</summary>
public class ApiDeTeste : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string Senha = "Senha-de-teste-1";
    public TempoDeTeste Tempo { get; } = new();

    static readonly string Servidor = Environment.GetEnvironmentVariable("OFICINA_TESTES_SQL")
        ?? throw new InvalidOperationException("Defina OFICINA_TESTES_SQL. O jeito mais fácil é usar ./testar.sh.");

    readonly string _conexao = new SqlConnectionStringBuilder(Servidor) { InitialCatalog = $"OficinaTestes_{Guid.NewGuid():N}" }.ConnectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureLogging(l => l.ClearProviders());
        builder.UseSetting("ConnectionStrings:Oficina", _conexao);
        builder.ConfigureTestServices(s => s.AddSingleton<TimeProvider>(Tempo));
    }

    public async ValueTask InitializeAsync() => await NoBancoAsync(async (banco, servicos) =>
    {
        await banco.Database.MigrateAsync();
        var acesso = servicos.GetRequiredService<Acesso>();
        await acesso.CriarSeFaltarAsync("gerente", "Gerente Teste", Senha, Perfil.Gerente);
        await acesso.CriarSeFaltarAsync("atendente", "Atendente Teste", Senha, Perfil.Atendente);
        return 0;
    });

    public override async ValueTask DisposeAsync()
    {
        await NoBancoAsync(async (banco, _) => await banco.Database.EnsureDeletedAsync());
        await base.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    public async Task<T> NoBancoAsync<T>(Func<Banco, IServiceProvider, Task<T>> acao)
    {
        using var escopo = Services.CreateScope();
        return await acao(escopo.ServiceProvider.GetRequiredService<Banco>(), escopo.ServiceProvider);
    }
}

[CollectionDefinition("api")]
public class ColecaoDaApi : ICollectionFixture<ApiDeTeste>;

/// <summary>Cada teste começa com o banco vazio, em 10/03/2027, às 9h de Brasília.</summary>
[Collection("api")]
public abstract class TesteDaApi(ApiDeTeste api) : IAsyncLifetime
{
    static int _sequencia;
    protected ApiDeTeste Api { get; } = api;
    protected HttpClient Atendente { get; private set; } = null!;
    protected HttpClient Gerente { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        Horario("2027-03-10T09:00:00-03:00");
        await Api.NoBancoAsync((b, _) => b.Database.ExecuteSqlRawAsync("""
            DELETE FROM Agendamentos; DELETE FROM MovimentosDeEstoque; DELETE FROM Ordens; DELETE FROM Veiculos; DELETE FROM Clientes; DELETE FROM Servicos; DELETE FROM Pecas;
            DELETE FROM Usuarios WHERE Login NOT IN ('gerente', 'atendente');
            UPDATE Usuarios SET Tentativas = 0, BloqueadoAte = NULL, Ativo = 1, Perfil = IIF(Login = 'gerente', 'Gerente', 'Atendente');
            """));
        await InicializarSessoesAsync();
    }

    /// <summary>A sessão vale 8 horas. Depois de mudar o horário, é preciso entrar de novo.</summary>
    protected async Task InicializarSessoesAsync()
    {
        Atendente = await EntrarAsync("atendente");
        Gerente = await EntrarAsync("gerente");
    }

    public ValueTask DisposeAsync() { GC.SuppressFinalize(this); return ValueTask.CompletedTask; }

    protected void Horario(string brasilia) => Api.Tempo.Agora = DateTimeOffset.Parse(brasilia).ToUniversalTime();

    protected async Task<HttpClient> EntrarAsync(string login, string senha = ApiDeTeste.Senha)
    {
        var cliente = Api.CreateClient();
        (await cliente.PostAsJsonAsync("/api/sessao", new { login, senha })).EnsureSuccessStatusCode();
        return cliente;
    }

    protected static async Task<JsonNode> LerAsync(HttpResponseMessage resposta) =>
        JsonNode.Parse(await resposta.Content.ReadAsStringAsync())!;

    /// <summary>Confere o código HTTP e devolve o corpo.</summary>
    protected static async Task<JsonNode?> EsperarAsync(int codigo, Task<HttpResponseMessage> pedido)
    {
        var resposta = await pedido;
        var texto = await resposta.Content.ReadAsStringAsync();
        Assert.True(codigo == (int)resposta.StatusCode, $"esperado {codigo}, veio {(int)resposta.StatusCode}: {texto}");
        return texto.Length == 0 ? null : JsonNode.Parse(texto);
    }

    protected async Task<int> CriarAsync(string caminho, object dados) =>
        (int)(await EsperarAsync(201, Gerente.PostAsJsonAsync($"/api/{caminho}", dados)))!["id"]!;

    protected Task<int> CriarClienteAsync(string nome = "Ana Exemplo") => CriarAsync("clientes", new { nome, telefone = "11900000001" });

    protected async Task<int> CriarVeiculoAsync(int? clienteId = null, string? placa = null) => await CriarAsync("veiculos", new
    {
        clienteId = clienteId ?? await CriarClienteAsync(), placa = placa ?? NovaPlaca(), marca = "Fiat", modelo = "Uno", ano = 2014
    });

    protected static string NovaPlaca() => $"TST{Interlocked.Increment(ref _sequencia) % 10000:0000}";

    protected Task<int> CriarServicoAsync(decimal preco = 100m, string nome = "Troca de óleo") => CriarAsync("servicos", new { nome, preco });

    protected Task<int> CriarPecaAsync(int estoque = 10, decimal preco = 50m, string? codigo = null, int estoqueMinimo = 0, string nome = "Filtro") =>
        CriarAsync("pecas", new { codigo = codigo ?? $"P{Interlocked.Increment(ref _sequencia)}", nome, preco, estoque, estoqueMinimo });

    protected async Task<int> AbrirOrdemAsync(int? veiculoId = null, string previsao = "2027-03-12") =>
        await CriarAsync("ordens", new { veiculoId = veiculoId ?? await CriarVeiculoAsync(), problema = "Barulho no motor", previsaoEntrega = previsao });

    protected static Task<HttpResponseMessage> IncluirAsync(HttpClient http, int ordem, int? servicoId = null, int? pecaId = null, int quantidade = 1) =>
        http.PostAsJsonAsync($"/api/ordens/{ordem}/itens", new { servicoId, pecaId, quantidade });

    protected static Task<HttpResponseMessage> AprovarAsync(HttpClient http, int ordem) =>
        http.PostAsJsonAsync($"/api/ordens/{ordem}/aprovacao", new { autorizadaPor = "Ana Exemplo", meio = "Telefone" });

    protected static Task<HttpResponseMessage> ConcluirAsync(HttpClient http, int ordem) =>
        http.PostAsync($"/api/ordens/{ordem}/conclusao", null);

    protected static Task<HttpResponseMessage> CancelarAsync(HttpClient http, int ordem) =>
        http.PostAsJsonAsync($"/api/ordens/{ordem}/cancelamento", new { motivo = "Orçamento recusado" });

    protected async Task<JsonNode> BuscarAsync(string caminho) => (await EsperarAsync(200, Gerente.GetAsync($"/api/{caminho}")))!;

    protected async Task<int> EstoqueAsync(int pecaId) => (int)(await BuscarAsync($"pecas/{pecaId}"))["estoque"]!;

    /// <summary>Abre, inclui um serviço com o preço pedido, aprova e conclui.</summary>
    protected async Task<int> OrdemConcluidaAsync(decimal preco)
    {
        var ordem = await AbrirOrdemAsync(previsao: "2027-12-31");
        await EsperarAsync(200, IncluirAsync(Atendente, ordem, servicoId: await CriarServicoAsync(preco)));
        await EsperarAsync(200, AprovarAsync(Atendente, ordem));
        await EsperarAsync(200, ConcluirAsync(Atendente, ordem));
        return ordem;
    }

    protected static string? Erro(JsonNode? corpo, string campo) => (string?)corpo!["errors"]?[campo]?[0];
}

using System.Net.Http.Json;

namespace Oficina.Testes;

/// <summary>A conferência do exercício 09. Copie para a pasta testes só depois que os seus testes passarem.</summary>
public class ConferirOrdens(ApiDeTeste api) : TesteDaApi(api)
{
    async Task<string?> EstadoAsync(int ordem) => (string?)(await BuscarAsync($"ordens/{ordem}"))["estado"];

    async Task<int[]> ListarAsync(string filtro) =>
        [.. (await BuscarAsync($"ordens?{filtro}"))["itens"]!.AsArray().Select(o => (int)o!["id"]!)];

    [Fact]
    public async Task Caminho_certo_aprova_e_conclui()
    {
        var ordem = await AbrirOrdemAsync();
        Assert.Equal("Aprovada", (string?)(await EsperarAsync(200, AprovarAsync(Http, ordem)))!["estado"]);
        var pronta = (await EsperarAsync(200, ConcluirAsync(Http, ordem)))!;
        Assert.Equal("Concluida", (string?)pronta["estado"]);
        Assert.NotNull(pronta["concluidaEm"]);
    }

    [Fact]
    public async Task Recusa_nao_muda_a_ordem()
    {
        var ordem = await AbrirOrdemAsync();
        await EsperarAsync(409, ConcluirAsync(Http, ordem));
        Assert.Equal("Aberta", await EstadoAsync(ordem));

        await EsperarAsync(200, AprovarAsync(Http, ordem));
        await EsperarAsync(409, AprovarAsync(Http, ordem));
        Assert.Equal("Aprovada", await EstadoAsync(ordem));

        await EsperarAsync(200, ConcluirAsync(Http, ordem));
        await EsperarAsync(409, CancelarAsync(Http, ordem));
        Assert.Equal("Concluida", await EstadoAsync(ordem));
    }

    [Fact]
    public async Task Cancelamento_exige_motivo()
    {
        var ordem = await AbrirOrdemAsync();
        var recusa = await EsperarAsync(400, Http.PostAsJsonAsync($"/api/ordens/{ordem}/cancelamento", new { motivo = " " }));
        Assert.NotNull(Erro(recusa, "motivo"));
        Assert.Equal("Aberta", await EstadoAsync(ordem));

        var cancelada = (await EsperarAsync(200, CancelarAsync(Http, ordem)))!;
        Assert.Equal("Cancelada", (string?)cancelada["estado"]);
        Assert.Equal("Orçamento recusado", (string?)cancelada["motivoCancelamento"]);
    }

    [Fact]
    public async Task Ordem_que_nao_existe_responde_404()
    {
        await EsperarAsync(404, AprovarAsync(Http, 999_999));
        await EsperarAsync(404, ConcluirAsync(Http, 999_999));
        await EsperarAsync(404, CancelarAsync(Http, 999_999));
    }

    [Theory]
    [InlineData("2027-03-12T23:59:00-03:00", false)]
    [InlineData("2027-03-13T00:01:00-03:00", true)]
    public async Task Atraso_segue_o_dia_de_Brasilia(string agora, bool atrasada)
    {
        var ordem = await AbrirOrdemAsync(previsao: "2027-03-12");
        Horario(agora);
        Assert.Equal(atrasada, (bool)(await BuscarAsync($"ordens/{ordem}"))["atrasada"]!);
        Assert.Equal(atrasada, (bool)(await BuscarAsync("ordens"))["itens"]![0]!["atrasada"]!);
        Assert.Equal(atrasada ? [ordem] : [], await ListarAsync("atrasadas=true"));

        await EsperarAsync(200, CancelarAsync(Http, ordem));
        Assert.Empty(await ListarAsync("atrasadas=true"));
    }

    [Fact]
    public async Task Lista_filtra_por_estado_e_mostra_a_mais_nova_primeiro()
    {
        var antiga = await AbrirOrdemAsync();
        var nova = await AbrirOrdemAsync();
        await EsperarAsync(200, AprovarAsync(Http, antiga));
        Assert.Equal([nova, antiga], await ListarAsync(""));
        Assert.Equal([antiga], await ListarAsync("estado=Aprovada"));
        Assert.Equal([nova], await ListarAsync("estado=Aberta"));

        var pagina = await BuscarAsync("ordens?tamanho=1");
        Assert.Single(pagina["itens"]!.AsArray());
        Assert.Equal(2, (int)pagina["total"]!);
    }

    [Fact]
    public async Task Busca_por_placa_cliente_e_numero()
    {
        var ordem = await AbrirOrdemAsync(await CriarVeiculoAsync(await CriarClienteAsync("José Modelo"), "QWE1R23"));
        await AbrirOrdemAsync();
        foreach (var busca in new[] { "qwe", "QWE-1R23", "jose", $"OS {ordem:000000}", $"os{ordem}", $"{ordem:000000}" })
            Assert.Equal([ordem], await ListarAsync($"busca={Uri.EscapeDataString(busca)}"));
        Assert.Empty(await ListarAsync("busca=OS%20999999"));
    }
}

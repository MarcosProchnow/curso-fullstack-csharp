using System.Net.Http.Json;

namespace Oficina.Testes;

public class OrdensTestes(ApiDeTeste api) : TesteDaApi(api)
{
    [Fact, Trait("Regra", "R4.1")]
    public async Task Ordem_nasce_aberta_e_com_previsao_possivel()
    {
        var veiculo = await CriarVeiculoAsync();
        Horario("2027-03-10T23:30:00-03:00");   // em UTC já é dia 11
        Task<HttpResponseMessage> Abrir(object dados) => Http.PostAsJsonAsync("/api/ordens", dados);

        var ordem = await EsperarAsync(201, Abrir(new { veiculoId = veiculo, problema = "Barulho", previsaoEntrega = "2027-03-10" }));
        Assert.Equal("Aberta", (string?)ordem!["estado"]);
        Assert.NotNull(Erro(await EsperarAsync(400, Abrir(new { veiculoId = veiculo, problema = "Barulho", previsaoEntrega = "2027-03-09" })), "previsaoEntrega"));
        Assert.NotNull(Erro(await EsperarAsync(400, Abrir(new { veiculoId = 999_999, problema = "Barulho", previsaoEntrega = "2027-03-10" })), "veiculoId"));
        var vazia = await EsperarAsync(400, Abrir(new { }));
        Assert.Equal(["previsaoEntrega", "problema", "veiculoId"], vazia!["errors"]!.AsObject().Select(e => e.Key).Order());
    }

    [Fact, Trait("Regra", "R4.2"), Trait("Regra", "R4.3"), Trait("Regra", "R4.4")]
    public async Task Mudanca_recusada_deixa_a_ordem_como_estava()
    {
        var ordem = await AbrirOrdemAsync();
        await EsperarAsync(409, ConcluirAsync(Http, ordem));
        Assert.Equal("Aberta", (string?)(await BuscarAsync($"ordens/{ordem}"))["estado"]);

        await EsperarAsync(200, AprovarAsync(Http, ordem));
        await EsperarAsync(409, AprovarAsync(Http, ordem));
        await EsperarAsync(200, ConcluirAsync(Http, ordem));
        await EsperarAsync(409, CancelarAsync(Http, ordem));
        Assert.Equal("Concluida", (string?)(await BuscarAsync($"ordens/{ordem}"))["estado"]);
    }

    [Fact, Trait("Regra", "R4.5")]
    public async Task Ordem_atrasa_no_dia_seguinte_a_previsao()
    {
        var ordem = await AbrirOrdemAsync(previsao: "2027-03-12");
        async Task Conferir(string quando, bool atrasada)
        {
            Horario(quando);
            var http = Http;
            Assert.Equal(atrasada, (bool)(await LerAsync(await http.GetAsync($"/api/ordens/{ordem}")))["atrasada"]!);
            Assert.Equal(atrasada ? 1 : 0, (int)(await LerAsync(await http.GetAsync("/api/ordens?atrasadas=true")))["total"]!);
            var naLista = (await LerAsync(await http.GetAsync("/api/ordens")))["itens"]!.AsArray().Single(o => (int)o!["id"]! == ordem);
            Assert.Equal(atrasada, (bool)naLista!["atrasada"]!);
        }
        await Conferir("2027-03-12T23:59:00-03:00", false);
        await Conferir("2027-03-13T00:01:00-03:00", true);
        await EsperarAsync(200, CancelarAsync(Http, ordem));
        await Conferir("2027-03-14T09:00:00-03:00", false);   // cancelada não atrasa
    }

    [Fact, Trait("Regra", "R1.2"), Trait("Regra", "R1.3")]
    public async Task Busca_de_ordem_por_numero_placa_ou_cliente()
    {
        var ordem = await AbrirOrdemAsync();
        await AbrirOrdemAsync();
        var veiculo = (await BuscarAsync($"ordens/{ordem}"))["veiculo"]!;
        async Task<int[]> Achar(string busca) => [.. (await BuscarAsync($"ordens?busca={Uri.EscapeDataString(busca)}"))["itens"]!.AsArray().Select(o => (int)o!["id"]!)];

        Assert.Equal([ordem], await Achar($"OS {ordem:000000}"));   // como aparece na tela
        Assert.Equal([ordem], await Achar($"os{ordem}"));
        Assert.Equal([ordem], await Achar($"{ordem:000000}"));
        Assert.Contains(ordem, await Achar($"{ordem}"));
        Assert.Equal([ordem], await Achar((string)veiculo["placa"]!));
        Assert.Contains(ordem, await Achar(((string)veiculo["placa"]!)[..3].ToLowerInvariant()));
        Assert.Contains(ordem, await Achar((string)veiculo["cliente"]!));
        Assert.Empty(await Achar("OS 999999"));
    }

    [Fact, Trait("Regra", "R6.4")]
    public async Task Orcamento_recusado_vira_ordem_cancelada_com_motivo()
    {
        var ordem = await AbrirOrdemAsync();
        Assert.NotNull(Erro(await EsperarAsync(400, Http.PostAsJsonAsync($"/api/ordens/{ordem}/cancelamento", new { motivo = " " })), "motivo"));
        var o = (await EsperarAsync(200, CancelarAsync(Http, ordem)))!;
        Assert.Equal(("Cancelada", "Orçamento recusado"), ((string)o["estado"]!, (string)o["motivoCancelamento"]!));
    }

}

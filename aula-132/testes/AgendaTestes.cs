using System.Net.Http.Json;

namespace Oficina.Testes;

/// <summary>Os testes começam em 10/03/2027, uma quarta-feira, às 9h.</summary>
public class AgendaTestes(ApiDeTeste api) : TesteDaApi(api)
{
    Task<HttpResponseMessage> Marcar(int? veiculoId, string? dia = "2027-03-11", object? hora = null, string motivo = "Revisão dos freios") =>
        Atendente.PostAsJsonAsync("/api/agenda", new { veiculoId, dia, hora = hora ?? 9, motivo });

    async Task<int> MarcarAsync(int? veiculoId = null, int hora = 9) =>
        (int)(await EsperarAsync(201, Marcar(veiculoId ?? await CriarVeiculoAsync(), hora: hora)))!["id"]!;

    Task<HttpResponseMessage> Cancelar(int id, string motivo = "O cliente desistiu") =>
        Atendente.PostAsJsonAsync($"/api/agenda/{id}/cancelamento", new { motivo });

    Task<HttpResponseMessage> Chegar(int id, string? previsaoEntrega = "2027-03-12") =>
        Atendente.PostAsJsonAsync($"/api/agenda/{id}/chegada", new { previsaoEntrega });

    async Task<(int Livres, int Marcados)> HorarioAsync(string dia, int hora)
    {
        var h = (await BuscarAsync($"agenda?dia={dia}"))["horarios"]!.AsArray().Single(h => (int)h!["hora"]! == hora)!;
        return ((int)h["livres"]!, h["agendamentos"]!.AsArray().Count);
    }

    [Fact, Trait("Regra", "R15.1"), Trait("Regra", "R15.2")]
    public async Task Agendamento_invalido_aponta_o_campo()
    {
        var veiculo = await CriarVeiculoAsync();
        async Task Conferir(string campo, Task<HttpResponseMessage> pedido) => Assert.NotNull(Erro(await EsperarAsync(400, pedido), campo));
        await Conferir("veiculoId", Marcar(null));
        await Conferir("veiculoId", Marcar(999_999));
        await Conferir("dia", Marcar(veiculo, dia: null));
        await Conferir("motivo", Marcar(veiculo, motivo: "  "));
        await Conferir("hora", Marcar(veiculo, hora: 7));
        await Conferir("hora", Marcar(veiculo, hora: 17));
        await Conferir("dia", Marcar(veiculo, dia: "2027-03-13"));   // sábado
        await Conferir("dia", Marcar(veiculo, dia: "2027-03-14"));   // domingo
        await EsperarAsync(400, Marcar(veiculo, hora: 9.5));
        await EsperarAsync(201, Marcar(veiculo, hora: 8));
        await EsperarAsync(201, Marcar(veiculo, hora: 16));
        await EsperarAsync(201, Marcar(veiculo, dia: "2027-03-15"));   // segunda
    }

    [Fact, Trait("Regra", "R15.2")]
    public async Task O_dia_mostra_os_horarios_e_quem_vem()
    {
        await MarcarAsync(await CriarVeiculoAsync(placa: "ABC1D23"));
        var dia = await BuscarAsync("agenda?dia=2027-03-11");
        Assert.Equal(Enumerable.Range(8, 9), dia["horarios"]!.AsArray().Select(h => (int)h!["hora"]!));
        var marcado = Assert.Single(dia["horarios"]![1]!["agendamentos"]!.AsArray())!;
        Assert.Equal(("ABC1D23", "Uno", "Ana Exemplo", "Revisão dos freios"),
            ((string)marcado["placa"]!, (string)marcado["modelo"]!, (string)marcado["cliente"]!, (string)marcado["motivo"]!));
        Assert.Empty((await BuscarAsync("agenda?dia=2027-03-13"))["horarios"]!.AsArray());   // sábado
        Assert.Equal("2027-03-10", (string?)(await BuscarAsync("agenda"))["dia"]);           // sem dia, é hoje
    }

    [Fact, Trait("Regra", "R15.3")]
    public async Task Horario_que_ja_passou_e_recusado_no_relogio_de_Brasilia()
    {
        var veiculo = await CriarVeiculoAsync();
        Horario("2027-03-10T14:30:00-03:00");   // em UTC já são 17h30
        await InicializarSessoesAsync();
        Assert.NotNull(Erro(await EsperarAsync(400, Marcar(veiculo, "2027-03-10", 14)), "hora"));
        Assert.NotNull(Erro(await EsperarAsync(400, Marcar(veiculo, "2027-03-09", 16)), "hora"));
        Assert.Equal((0, 0), await HorarioAsync("2027-03-10", 14));
        Assert.Equal((2, 0), await HorarioAsync("2027-03-10", 15));
        await EsperarAsync(201, Marcar(veiculo, "2027-03-10", 15));
    }

    [Fact, Trait("Regra", "R15.4")]
    public async Task Pedidos_ao_mesmo_tempo_nao_passam_de_duas_vagas()
    {
        var veiculo = await CriarVeiculoAsync();
        var respostas = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => Marcar(veiculo)));
        Assert.Equal([201, 201, 409, 409, 409, 409], respostas.Select(r => (int)r.StatusCode).Order());
        Assert.Equal((0, 2), await HorarioAsync("2027-03-11", 9));
        await EsperarAsync(201, Marcar(veiculo, hora: 10));   // o horário seguinte continua livre
    }

    [Fact, Trait("Regra", "R15.5")]
    public async Task A_chegada_abre_a_ordem_com_o_veiculo_e_o_motivo()
    {
        var veiculo = await CriarVeiculoAsync();
        var id = await MarcarAsync(veiculo);
        foreach (var previsao in new[] { null, "2027-03-09" })
            Assert.NotNull(Erro(await EsperarAsync(400, Chegar(id, previsao)), "previsaoEntrega"));
        Assert.Equal(0, (int)(await BuscarAsync("ordens"))["total"]!);   // recusada, não abre ordem

        var atendido = (await EsperarAsync(200, Chegar(id)))!;
        Assert.Equal("Atendido", (string?)atendido["estado"]);
        var ordem = await BuscarAsync($"ordens/{(int)atendido["ordemId"]!}");
        Assert.Equal((veiculo, "Revisão dos freios", "2027-03-12", "Aberta"),
            ((int)ordem["veiculo"]!["id"]!, (string)ordem["problema"]!, (string)ordem["previsaoEntrega"]!, (string)ordem["estado"]!));

        await EsperarAsync(409, Chegar(id));
        await EsperarAsync(409, Cancelar(id));
        await EsperarAsync(404, Chegar(999_999));
        Assert.Equal((1, 1), await HorarioAsync("2027-03-11", 9));   // o atendido continua ocupando a vaga
    }

    [Fact, Trait("Regra", "R15.5")]
    public async Task Duas_chegadas_ao_mesmo_tempo_abrem_uma_ordem_so()
    {
        for (var rodada = 1; rodada <= 5; rodada++)
        {
            var id = await MarcarAsync(hora: 8 + rodada);
            var respostas = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => Chegar(id)));
            Assert.Equal([200, 409, 409, 409, 409], respostas.Select(r => (int)r.StatusCode).Order());
            Assert.Equal(rodada, (int)(await BuscarAsync("ordens"))["total"]!);
        }
    }

    [Fact, Trait("Regra", "R15.6")]
    public async Task Cancelar_pede_motivo_e_devolve_a_vaga()
    {
        var (primeiro, _) = (await MarcarAsync(), await MarcarAsync());
        await EsperarAsync(409, Marcar(await CriarVeiculoAsync()));
        Assert.NotNull(Erro(await EsperarAsync(400, Cancelar(primeiro, " ")), "motivo"));
        await EsperarAsync(200, Cancelar(primeiro));
        Assert.Equal((1, 1), await HorarioAsync("2027-03-11", 9));
        await MarcarAsync();
        await EsperarAsync(409, Cancelar(primeiro));   // já foi cancelado
        await EsperarAsync(404, Cancelar(999_999));
    }

    [Fact, Trait("Regra", "R2.5")]
    public async Task Veiculo_com_agendamento_nao_e_excluido()
    {
        var veiculo = await CriarVeiculoAsync();
        var id = await MarcarAsync(veiculo);
        await EsperarAsync(409, Atendente.DeleteAsync($"/api/veiculos/{veiculo}"));
        await EsperarAsync(200, Cancelar(id));
        await EsperarAsync(409, Atendente.DeleteAsync($"/api/veiculos/{veiculo}"));   // o cancelado também é histórico
        await EsperarAsync(401, Api.CreateClient().GetAsync("/api/agenda"));
    }
}

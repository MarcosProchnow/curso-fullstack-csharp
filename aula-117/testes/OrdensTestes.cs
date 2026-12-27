using System.Net.Http.Json;

namespace Oficina.Testes;

public class OrdensTestes(ApiDeTeste api) : TesteDaApi(api)
{
    [Fact, Trait("Regra", "R4.1")]
    public async Task Ordem_nasce_aberta_e_com_previsao_possivel()
    {
        var veiculo = await CriarVeiculoAsync();
        Horario("2027-03-10T23:30:00-03:00");   // em UTC já é dia 11
        await InicializarSessoesAsync();
        Task<HttpResponseMessage> Abrir(object dados) => Atendente.PostAsJsonAsync("/api/ordens", dados);

        var ordem = await EsperarAsync(201, Abrir(new { veiculoId = veiculo, problema = "Barulho", previsaoEntrega = "2027-03-10" }));
        Assert.Equal("Aberta", (string?)ordem!["estado"]);
        Assert.Equal(0m, (decimal)ordem["total"]!);
        Assert.NotNull(Erro(await EsperarAsync(400, Abrir(new { veiculoId = veiculo, problema = "Barulho", previsaoEntrega = "2027-03-09" })), "previsaoEntrega"));
        Assert.NotNull(Erro(await EsperarAsync(400, Abrir(new { veiculoId = 999_999, problema = "Barulho", previsaoEntrega = "2027-03-10" })), "veiculoId"));
        var vazia = await EsperarAsync(400, Abrir(new { }));
        Assert.Equal(["previsaoEntrega", "problema", "veiculoId"], vazia!["errors"]!.AsObject().Select(e => e.Key).Order());
    }

    [Fact, Trait("Regra", "R4.2"), Trait("Regra", "R4.3"), Trait("Regra", "R4.4")]
    public async Task Mudanca_recusada_deixa_a_ordem_como_estava()
    {
        var ordem = await AbrirOrdemAsync();
        await EsperarAsync(409, AprovarAsync(Atendente, ordem));   // sem itens
        await EsperarAsync(409, ConcluirAsync(Atendente, ordem));
        Assert.Equal("Aberta", (string?)(await BuscarAsync($"ordens/{ordem}"))["estado"]);

        await EsperarAsync(200, IncluirAsync(Atendente, ordem, servicoId: await CriarServicoAsync()));
        await EsperarAsync(200, AprovarAsync(Atendente, ordem));
        await EsperarAsync(409, AprovarAsync(Atendente, ordem));
        await EsperarAsync(200, ConcluirAsync(Atendente, ordem));
        await EsperarAsync(409, CancelarAsync(Gerente, ordem));
        Assert.Equal("Concluida", (string?)(await BuscarAsync($"ordens/{ordem}"))["estado"]);
    }

    [Fact, Trait("Regra", "R4.5")]
    public async Task Ordem_atrasa_no_dia_seguinte_a_previsao()
    {
        var ordem = await AbrirOrdemAsync(previsao: "2027-03-12");
        async Task Conferir(string quando, bool atrasada)
        {
            Horario(quando);
            using var http = await EntrarAsync("atendente");
            Assert.Equal(atrasada, (bool)(await LerAsync(await http.GetAsync($"/api/ordens/{ordem}")))["atrasada"]!);
            Assert.Equal(atrasada ? 1 : 0, (int)(await LerAsync(await http.GetAsync("/api/ordens?atrasadas=true")))["total"]!);
            var naLista = (await LerAsync(await http.GetAsync("/api/ordens")))["itens"]!.AsArray().Single(o => (int)o!["id"]! == ordem);
            Assert.Equal(atrasada, (bool)naLista!["atrasada"]!);
        }
        await Conferir("2027-03-12T23:59:00-03:00", false);
        await Conferir("2027-03-13T00:01:00-03:00", true);
        using var atendente = await EntrarAsync("atendente");
        await EsperarAsync(200, CancelarAsync(atendente, ordem));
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

    [Fact, Trait("Regra", "R5.1"), Trait("Regra", "R5.5"), Trait("Regra", "R5.6")]
    public async Task Orcamento_e_calculado_no_servidor()
    {
        var ordem = await AbrirOrdemAsync();
        await IncluirAsync(Atendente, ordem, servicoId: await CriarServicoAsync(120m));
        await IncluirAsync(Atendente, ordem, pecaId: await CriarPecaAsync(preco: 45.90m), quantidade: 4);
        var pequena = await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: await CriarPecaAsync(preco: 38.50m)));
        Assert.Equal((342.10m, 0m, 342.10m), Valores(pequena!));

        var grande = await EsperarAsync(200, IncluirAsync(Atendente, ordem, servicoId: await CriarServicoAsync(158m)));
        Assert.Equal((500.10m, 25.01m, 475.09m), Valores(grande!));
        Assert.Equal((500.10m, 25.01m, 475.09m), Valores(await BuscarAsync($"ordens/{ordem}")));

        var ultimo = (int)grande!["itens"]![3]!["id"]!;
        Assert.Equal((342.10m, 0m, 342.10m), Valores((await EsperarAsync(200, Atendente.DeleteAsync($"/api/ordens/{ordem}/itens/{ultimo}")))!));
        await EsperarAsync(404, Atendente.DeleteAsync($"/api/ordens/{ordem}/itens/{ultimo}"));
    }

    static (decimal, decimal, decimal) Valores(System.Text.Json.Nodes.JsonNode o) =>
        ((decimal)o["subtotal"]!, (decimal)o["desconto"]!, (decimal)o["total"]!);

    [Fact, Trait("Regra", "R5.2"), Trait("Regra", "R5.3")]
    public async Task Quantidade_vai_de_1_a_999_e_o_mesmo_item_soma()
    {
        var (ordem, peca) = (await AbrirOrdemAsync(), await CriarPecaAsync());
        foreach (var invalida in new[] { 0, -1, 1000 })
            Assert.NotNull(Erro(await EsperarAsync(400, IncluirAsync(Atendente, ordem, pecaId: peca, quantidade: invalida)), "quantidade"));
        await EsperarAsync(400, Atendente.PostAsJsonAsync($"/api/ordens/{ordem}/itens", new { pecaId = peca, quantidade = 1.5 }));

        await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: peca, quantidade: 2));
        var somada = await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: peca, quantidade: 3));
        var item = Assert.Single(somada!["itens"]!.AsArray())!;
        Assert.Equal(5, (int)item["quantidade"]!);
        await EsperarAsync(400, IncluirAsync(Atendente, ordem, pecaId: peca, quantidade: 995));   // 5 + 995 = 1000
        var alterada = await EsperarAsync(200, Atendente.PutAsJsonAsync($"/api/ordens/{ordem}/itens/{(int)item["id"]!}", new { quantidade = 999 }));
        Assert.Equal(999, (int)alterada!["itens"]![0]!["quantidade"]!);
    }

    [Fact, Trait("Regra", "R5.2")]
    public async Task Item_precisa_ser_um_servico_ou_uma_peca()
    {
        var (ordem, servico, peca) = (await AbrirOrdemAsync(), await CriarServicoAsync(), await CriarPecaAsync());
        await EsperarAsync(400, IncluirAsync(Atendente, ordem));
        await EsperarAsync(400, IncluirAsync(Atendente, ordem, servico, peca));
        Assert.NotNull(Erro(await EsperarAsync(400, IncluirAsync(Atendente, ordem, pecaId: 999_999)), "pecaId"));
    }

    [Fact, Trait("Regra", "R3.3"), Trait("Regra", "R5.4")]
    public async Task Preco_novo_nao_muda_o_que_ja_esta_na_ordem()
    {
        var (ordem, servico) = (await AbrirOrdemAsync(), await CriarServicoAsync(100m, "Revisão"));
        await EsperarAsync(200, IncluirAsync(Atendente, ordem, servicoId: servico));
        await EsperarAsync(200, Gerente.PutAsJsonAsync($"/api/servicos/{servico}", new { nome = "Revisão completa", preco = 300m }));
        var item = (await BuscarAsync($"ordens/{ordem}"))["itens"]![0]!;
        Assert.Equal((100m, "Revisão"), ((decimal)item["precoUnitario"]!, (string)item["descricao"]!));
    }

    [Fact, Trait("Regra", "R6.1"), Trait("Regra", "R6.2")]
    public async Task Aprovacao_registra_quem_como_quando_e_quem_lancou()
    {
        var ordem = await AbrirOrdemAsync();
        await EsperarAsync(200, IncluirAsync(Atendente, ordem, servicoId: await CriarServicoAsync()));
        Assert.NotNull(Erro(await EsperarAsync(400, Atendente.PostAsJsonAsync($"/api/ordens/{ordem}/aprovacao", new { meio = "Telefone" })), "autorizadaPor"));
        await EsperarAsync(400, Atendente.PostAsJsonAsync($"/api/ordens/{ordem}/aprovacao", new { autorizadaPor = "Ana", meio = "Pombo" }));
        var o = (await EsperarAsync(200, AprovarAsync(Atendente, ordem)))!;
        Assert.Equal(("Aprovada", "Ana Exemplo", "Telefone", "Atendente Teste"),
            ((string)o["estado"]!, (string)o["autorizadaPor"]!, (string)o["meioAprovacao"]!, (string)o["aprovadaPorUsuario"]!));
        Assert.Equal(Api.Tempo.Agora, (DateTimeOffset)o["aprovadaEm"]!);
    }

    [Fact, Trait("Regra", "R6.3")]
    public async Task Duas_aprovacoes_ao_mesmo_tempo_valem_uma_so()
    {
        for (var rodada = 0; rodada < 5; rodada++)
        {
            var (ordem, peca) = (await AbrirOrdemAsync(), await CriarPecaAsync(estoque: 10));
            await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: peca, quantidade: 2));
            var respostas = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => AprovarAsync(Atendente, ordem)));
            Assert.Equal(1, respostas.Count(r => (int)r.StatusCode == 200));
            Assert.Equal(5, respostas.Count(r => (int)r.StatusCode == 409));
            Assert.Equal(8, await EstoqueAsync(peca));   // baixou uma vez só
        }
    }

    [Fact, Trait("Regra", "R6.4")]
    public async Task Orcamento_recusado_vira_ordem_cancelada_com_motivo()
    {
        var ordem = await AbrirOrdemAsync();
        Assert.NotNull(Erro(await EsperarAsync(400, Atendente.PostAsJsonAsync($"/api/ordens/{ordem}/cancelamento", new { motivo = " " })), "motivo"));
        var o = (await EsperarAsync(200, CancelarAsync(Atendente, ordem)))!;
        Assert.Equal(("Cancelada", "Orçamento recusado"), ((string)o["estado"]!, (string)o["motivoCancelamento"]!));
    }

    [Fact, Trait("Regra", "R7.1"), Trait("Regra", "R7.2"), Trait("Regra", "R7.4")]
    public async Task Se_faltar_uma_peca_nenhuma_e_baixada()
    {
        var (ordem, sobra, falta) = (await AbrirOrdemAsync(), await CriarPecaAsync(estoque: 10), await CriarPecaAsync(estoque: 1, nome: "Pastilha"));
        await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: sobra, quantidade: 4));
        var antes = await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: falta, quantidade: 2));
        Assert.Equal([false, true], antes!["itens"]!.AsArray().Select(i => (bool)i!["falta"]!));   // aviso antes de aprovar

        var recusa = await EsperarAsync(409, AprovarAsync(Atendente, ordem));
        var f = Assert.Single(recusa!["faltas"]!.AsArray())!;
        Assert.Equal((falta, "Pastilha", 2, 1), ((int)f["pecaId"]!, (string)f["nome"]!, (int)f["pedido"]!, (int)f["disponivel"]!));
        Assert.Equal((10, 1), (await EstoqueAsync(sobra), await EstoqueAsync(falta)));
        Assert.Equal("Aberta", (string?)(await BuscarAsync($"ordens/{ordem}"))["estado"]);

        await EsperarAsync(200, Gerente.PostAsJsonAsync($"/api/pecas/{falta}/entradas", new { quantidade = 1 }));
        await EsperarAsync(200, AprovarAsync(Atendente, ordem));
        Assert.Equal((6, 0), (await EstoqueAsync(sobra), await EstoqueAsync(falta)));
    }

    [Fact, Trait("Regra", "R7.3")]
    public async Task Duas_ordens_disputam_a_ultima_peca()
    {
        for (var rodada = 0; rodada < 5; rodada++)
        {
            var (a, b) = (await CriarPecaAsync(estoque: 1), await CriarPecaAsync(estoque: 1));
            var ordens = new List<int>();
            for (var i = 0; i < 4; i++)
            {
                var ordem = await AbrirOrdemAsync();
                // inclui em ordem trocada, para provocar espera cruzada se a baixa não fosse sempre na mesma ordem
                foreach (var peca in i % 2 == 0 ? new[] { a, b } : [b, a])
                    await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: peca));
                ordens.Add(ordem);
            }
            var respostas = await Task.WhenAll(ordens.Select(o => AprovarAsync(Atendente, o)));
            Assert.Equal([200, 409, 409, 409], respostas.Select(r => (int)r.StatusCode).Order());
            Assert.Equal((0, 0), (await EstoqueAsync(a), await EstoqueAsync(b)));
        }
    }

    [Fact, Trait("Regra", "R4.2"), Trait("Regra", "R7.5"), Trait("Regra", "R9.5")]
    public async Task So_o_gerente_cancela_ordem_aprovada_e_as_pecas_voltam()
    {
        var (ordem, peca) = (await AbrirOrdemAsync(), await CriarPecaAsync(estoque: 5));
        await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: peca, quantidade: 3));
        await EsperarAsync(200, AprovarAsync(Atendente, ordem));
        await EsperarAsync(403, CancelarAsync(Atendente, ordem));
        Assert.Equal(2, await EstoqueAsync(peca));
        await EsperarAsync(200, CancelarAsync(Gerente, ordem));
        Assert.Equal(5, await EstoqueAsync(peca));
        await EsperarAsync(409, CancelarAsync(Gerente, ordem));
        Assert.Equal(5, await EstoqueAsync(peca));   // não devolve duas vezes
    }

    [Fact, Trait("Regra", "R8.1"), Trait("Regra", "R8.2"), Trait("Regra", "R8.3")]
    public async Task Garantia_conta_do_dia_da_conclusao_em_Brasilia()
    {
        Horario("2027-03-10T22:30:00-03:00");   // em UTC já é dia 11
        await InicializarSessoesAsync();
        var ordem = await OrdemConcluidaAsync(100m);
        Assert.Equal("2027-06-08", (string?)(await BuscarAsync($"ordens/{ordem}"))["garantiaAte"]);
        Assert.True((bool)(await BuscarAsync($"ordens/{ordem}/garantia?retorno=2027-06-08"))["valida"]!);
        Assert.False((bool)(await BuscarAsync($"ordens/{ordem}/garantia?retorno=2027-06-09"))["valida"]!);
        Assert.NotNull(Erro(await EsperarAsync(400, Atendente.GetAsync($"/api/ordens/{ordem}/garantia?retorno=2027-03-09")), "retorno"));
        await EsperarAsync(409, Atendente.GetAsync($"/api/ordens/{await AbrirOrdemAsync()}/garantia"));
    }
}

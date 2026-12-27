namespace Oficina.Testes;

public class PainelTestes(ApiDeTeste api) : TesteDaApi(api)
{
    async Task OrdemConcluidaEm(string quando, decimal preco)
    {
        Horario(quando);
        await InicializarSessoesAsync();
        await OrdemConcluidaAsync(preco);
    }

    [Fact, Trait("Regra", "R10.1"), Trait("Regra", "R10.2"), Trait("Regra", "R10.3")]
    public async Task Faturamento_usa_o_mes_de_Brasilia()
    {
        await OrdemConcluidaEm("2027-01-31T23:00:00-03:00", 1000m);   // em UTC já é fevereiro
        await OrdemConcluidaEm("2027-02-01T00:00:00-03:00", 100m);
        await OrdemConcluidaEm("2027-02-28T23:59:59-03:00", 201m);

        var janeiro = await BuscarAsync("painel?ano=2027&mes=1");
        Assert.Equal((900m, 1), ((decimal)janeiro["faturamento"]!, (int)janeiro["concluidas"]!));
        Assert.Equal(1000m, (decimal)janeiro["servicos"]![0]!["valor"]!);   // antes do desconto

        var fevereiro = await BuscarAsync("painel?ano=2027&mes=2");
        Assert.Equal((301m, 2, 150.5m), ((decimal)fevereiro["faturamento"]!, (int)fevereiro["concluidas"]!, (decimal)fevereiro["valorMedio"]!));
        Assert.Equal(301m, fevereiro["servicos"]!.AsArray().Sum(s => (decimal)s!["valor"]!));   // sem o serviço de janeiro
    }

    [Fact, Trait("Regra", "R10.1"), Trait("Regra", "R7.6")]
    public async Task Painel_conta_abertas_atrasadas_e_pecas_a_repor()
    {
        var aberta = await AbrirOrdemAsync(previsao: "2027-03-10");
        await EsperarAsync(200, IncluirAsync(Atendente, aberta, servicoId: await CriarServicoAsync()));
        await AbrirOrdemAsync(previsao: "2027-03-20");
        await CriarPecaAsync(estoque: 2, estoqueMinimo: 2);
        await CriarPecaAsync(estoque: 3, estoqueMinimo: 2);
        Horario("2027-03-11T09:00:00-03:00");
        await InicializarSessoesAsync();
        var p = await BuscarAsync("painel");
        Assert.Equal((2, 1, 1), ((int)p["aguardandoAprovacao"]!, (int)p["atrasadas"]!, (int)p["pecasARepor"]!));
        Assert.Empty(p["servicos"]!.AsArray());   // só entra o serviço de ordem concluída
    }

    [Fact, Trait("Regra", "R10.4")]
    public async Task Mes_sem_ordem_mostra_zeros()
    {
        var p = await BuscarAsync("painel?ano=2026&mes=7");
        Assert.Equal((0m, 0, 0m), ((decimal)p["faturamento"]!, (int)p["concluidas"]!, (decimal)p["valorMedio"]!));
        Assert.Empty(p["servicos"]!.AsArray());
        await EsperarAsync(400, Gerente.GetAsync("/api/painel?ano=2026&mes=13"));
    }
}

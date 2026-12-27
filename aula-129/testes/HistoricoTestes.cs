using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;

namespace Oficina.Testes;

public class HistoricoTestes(ApiDeTeste api) : TesteDaApi(api)
{
    Task<HttpResponseMessage> DarEntrada(int peca, int quantidade) =>
        Gerente.PostAsJsonAsync($"/api/pecas/{peca}/entradas", new { quantidade });

    /// <summary>Do mais antigo para o mais novo.</summary>
    async Task<JsonNode[]> MovimentosAsync(int peca) =>
        [.. (await BuscarAsync($"pecas/{peca}/movimentos?tamanho=100"))["itens"]!.AsArray().Reverse().Select(m => m!)];

    async Task ConferirSomaAsync(int peca)
    {
        var linhas = await MovimentosAsync(peca);
        Assert.Equal(await EstoqueAsync(peca), linhas.Sum(m => (int)m["quantidade"]!));
        var saldo = 0;
        Assert.All(linhas, m => Assert.Equal(saldo += (int)m["quantidade"]!, (int)m["saldoDepois"]!));
    }

    [Fact, Trait("Regra", "R14.1"), Trait("Regra", "R14.5")]
    public async Task Cada_mudanca_do_estoque_deixa_uma_linha()
    {
        var peca = await CriarPecaAsync(estoque: 1);
        await EsperarAsync(200, DarEntrada(peca, 4));
        var ordem = await AbrirOrdemAsync();
        await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: peca, quantidade: 2));
        await EsperarAsync(200, AprovarAsync(Atendente, ordem));
        await EsperarAsync(200, CancelarAsync(Gerente, ordem));

        var linhas = await MovimentosAsync(peca);
        Assert.Equal(["SaldoInicial", "Entrada", "Aprovacao", "Cancelamento"], linhas.Select(m => (string)m["tipo"]!));
        Assert.Equal([1, 4, -2, 2], linhas.Select(m => (int)m["quantidade"]!));
        Assert.Equal([1, 5, 3, 5], linhas.Select(m => (int)m["saldoDepois"]!));
        Assert.Equal([null, null, ordem, ordem], linhas.Select(m => (int?)m["ordemId"]));
        Assert.Equal(["Gerente Teste", "Gerente Teste", "Atendente Teste", "Gerente Teste"], linhas.Select(m => (string)m["usuario"]!));
        Assert.All(linhas, m => Assert.Equal(Api.Tempo.Agora, (DateTimeOffset)m["quando"]!));
        await ConferirSomaAsync(peca);
    }

    [Fact, Trait("Regra", "R14.2")]
    public async Task Sem_a_linha_o_estoque_tambem_nao_muda()
    {
        var peca = await CriarPecaAsync(estoque: 5);
        await Api.NoBancoAsync((b, _) => b.Database.ExecuteSqlRawAsync("EXEC sp_rename 'MovimentosDeEstoque', 'MovimentosFora'"));
        try
        {
            await EsperarAsync(500, DarEntrada(peca, 3));
        }
        finally
        {
            await Api.NoBancoAsync((b, _) => b.Database.ExecuteSqlRawAsync("EXEC sp_rename 'MovimentosFora', 'MovimentosDeEstoque'"));
        }
        Assert.Equal(5, await EstoqueAsync(peca));
    }

    [Fact, Trait("Regra", "R14.2")]
    public async Task Aprovacao_recusada_nao_deixa_linha()
    {
        var (sobra, falta) = (await CriarPecaAsync(estoque: 10), await CriarPecaAsync(estoque: 1));
        var ordem = await AbrirOrdemAsync();
        await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: sobra));
        await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: falta, quantidade: 2));
        await EsperarAsync(409, AprovarAsync(Atendente, ordem));
        Assert.Single(await MovimentosAsync(sobra));   // só o saldo inicial
        Assert.Single(await MovimentosAsync(falta));
    }

    [Fact, Trait("Regra", "R14.3")]
    public async Task A_soma_bate_mesmo_com_mudancas_ao_mesmo_tempo()
    {
        var peca = await CriarPecaAsync(estoque: 20);
        var ordens = new List<int>();
        for (var i = 0; i < 6; i++)
        {
            var ordem = await AbrirOrdemAsync();
            await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: peca, quantidade: 2));
            ordens.Add(ordem);
        }
        var respostas = await Task.WhenAll(ordens.Select(o => AprovarAsync(Atendente, o)).Concat(Enumerable.Range(1, 6).Select(n => DarEntrada(peca, n))));
        Assert.All(respostas, r => Assert.Equal(200, (int)r.StatusCode));
        Assert.Equal(20 - 12 + 21, await EstoqueAsync(peca));
        await ConferirSomaAsync(peca);
    }

    [Fact, Trait("Regra", "R14.4"), Trait("Regra", "R14.7")]
    public async Task O_historico_e_so_de_leitura_e_so_do_gerente()
    {
        var peca = await CriarPecaAsync(estoque: 1);
        var caminho = $"/api/pecas/{peca}/movimentos";
        var linha = (int)(await MovimentosAsync(peca))[0]["id"]!;
        await EsperarAsync(403, Atendente.GetAsync(caminho));
        await EsperarAsync(401, Api.CreateClient().GetAsync(caminho));
        await EsperarAsync(405, Gerente.PostAsJsonAsync(caminho, new { quantidade = 1 }));
        await EsperarAsync(404, Gerente.PutAsJsonAsync($"{caminho}/{linha}", new { quantidade = 1 }));
        await EsperarAsync(404, Gerente.DeleteAsync($"{caminho}/{linha}"));
        await EsperarAsync(404, Gerente.GetAsync("/api/pecas/999999/movimentos"));
    }

    [Fact, Trait("Regra", "R14.5"), Trait("Regra", "R14.6")]
    public async Task Peca_com_historico_nao_e_excluida()
    {
        var (comEstoque, semEstoque) = (await CriarPecaAsync(estoque: 1), await CriarPecaAsync(estoque: 0));
        Assert.Empty(await MovimentosAsync(semEstoque));
        await EsperarAsync(409, Gerente.DeleteAsync($"/api/pecas/{comEstoque}"));
        await EsperarAsync(204, Gerente.DeleteAsync($"/api/pecas/{semEstoque}"));
    }
}

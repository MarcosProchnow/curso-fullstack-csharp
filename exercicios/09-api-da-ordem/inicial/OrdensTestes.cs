using System.Net.Http.Json;

namespace Oficina.Testes;

public class OrdensTestes(ApiDeTeste api) : TesteDaApi(api)
{
    [Fact]
    public async Task Ordem_nasce_aberta()
    {
        var veiculo = await CriarVeiculoAsync();
        var dados = new { veiculoId = veiculo, problema = "Barulho no motor", previsaoEntrega = "2027-03-12" };
        var ordem = await EsperarAsync(201, Http.PostAsJsonAsync("/api/ordens", dados));
        Assert.Equal("Aberta", (string?)ordem!["estado"]);
    }

    // Falta: aprovar e concluir, do começo ao fim

    // Falta: uma recusa (409) que deixa a ordem como estava, e a ordem que não existe (404)

    // Falta: o cancelamento com e sem motivo, o atraso, os filtros e a busca
}

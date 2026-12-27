using System.Net.Http.Json;

namespace Oficina.Testes;

public class CadastrosTestes(ApiDeTeste api) : TesteDaApi(api)
{
    [Theory, Trait("Regra", "R1.1"), Trait("Regra", "R11.1")]
    [InlineData(" A ", "11900000001", null, "nome")]
    [InlineData(null, "11900000001", null, "nome")]
    [InlineData("Ana", "123", null, "telefone")]
    [InlineData("Ana", "11900000001 ramal", null, "telefone")]
    [InlineData("Ana", null, null, "telefone")]
    [InlineData("Ana", "11900000001", "sem-arroba", "email")]
    public async Task Cliente_invalido_aponta_o_campo(string? nome, string? telefone, string? email, string campo)
    {
        var corpo = await EsperarAsync(400, Atendente.PostAsJsonAsync("/api/clientes", new { nome, telefone, email }));
        Assert.NotNull(Erro(corpo, campo));
        Assert.Single(corpo!["errors"]!.AsObject());
        Assert.Equal("Confira os campos.", (string?)corpo["title"]);
    }

    [Fact, Trait("Regra", "R1.1")]
    public async Task Cliente_e_gravado_alterado_e_excluido()
    {
        var criado = await Atendente.PostAsJsonAsync("/api/clientes", new { nome = "  Ana Exemplo ", telefone = "(11) 90000-0001", email = "" });
        Assert.Equal(201, (int)criado.StatusCode);
        var cliente = await LerAsync(await Atendente.GetAsync(criado.Headers.Location));
        Assert.Equal("Ana Exemplo", (string?)cliente["nome"]);
        Assert.Equal("11900000001", (string?)cliente["telefone"]);
        Assert.Null(cliente["email"]);

        await EsperarAsync(200, Atendente.PutAsJsonAsync(criado.Headers.Location, new { nome = "Ana Nova", telefone = "1130000003" }));
        Assert.Equal("Ana Nova", (string?)(await LerAsync(await Atendente.GetAsync(criado.Headers.Location)))["nome"]);

        await EsperarAsync(204, Atendente.DeleteAsync(criado.Headers.Location));
        await EsperarAsync(404, Atendente.GetAsync(criado.Headers.Location));
    }

    [Theory, Trait("Regra", "R1.2"), Trait("Regra", "R12.1")]
    [InlineData("jose", "José Modelo")]
    [InlineData("MODELO", "José Modelo")]
    [InlineData("O'Neil", "Rita O'Neil")]
    [InlineData("100%", "Loja 100% Auto")]
    [InlineData("'; DROP TABLE Clientes;--", null)]
    public async Task Busca_por_nome(string busca, string? esperado)
    {
        foreach (var nome in new[] { "José Modelo", "Rita O'Neil", "Loja 100% Auto", "Ana Exemplo" })
            await CriarClienteAsync(nome);
        var itens = (await BuscarAsync($"clientes?busca={Uri.EscapeDataString(busca)}"))["itens"]!.AsArray();
        Assert.Equal(esperado is null ? [] : [esperado], itens.Select(i => (string)i!["nome"]!));
    }

    [Fact, Trait("Regra", "R1.3")]
    public async Task Lista_vem_em_paginas()
    {
        for (var i = 1; i <= 21; i++) await CriarClienteAsync($"Cliente {i:00}");
        var primeira = await BuscarAsync("clientes");
        Assert.Equal(20, primeira["itens"]!.AsArray().Count);
        Assert.Equal(21, (int)primeira["total"]!);
        Assert.Equal("Cliente 21", (string?)Assert.Single((await BuscarAsync("clientes?pagina=2"))["itens"]!.AsArray())!["nome"]);
        await EsperarAsync(200, Atendente.GetAsync("/api/clientes?tamanho=100"));
        Assert.NotNull(Erro(await EsperarAsync(400, Atendente.GetAsync("/api/clientes?tamanho=101")), "tamanho"));
        Assert.NotNull(Erro(await EsperarAsync(400, Atendente.GetAsync("/api/clientes?pagina=0")), "pagina"));
    }

    [Fact, Trait("Regra", "R1.4")]
    public async Task Cliente_com_veiculo_nao_e_excluido()
    {
        var cliente = await CriarClienteAsync();
        await CriarVeiculoAsync(cliente);
        await EsperarAsync(409, Atendente.DeleteAsync($"/api/clientes/{cliente}"));
        await BuscarAsync($"clientes/{cliente}");
        Assert.Equal(1, (int)(await BuscarAsync("veiculos"))["total"]!);
    }

    [Fact, Trait("Regra", "R2.1"), Trait("Regra", "R2.4")]
    public async Task Veiculo_exige_cliente_que_existe_e_ano_possivel()
    {
        var cliente = await CriarClienteAsync();
        Task<HttpResponseMessage> Enviar(int? clienteId, int ano) =>
            Atendente.PostAsJsonAsync("/api/veiculos", new { clienteId, placa = NovaPlaca(), marca = "Fiat", modelo = "Uno", ano });

        Assert.NotNull(Erro(await EsperarAsync(400, Enviar(999_999, 2014)), "clienteId"));
        Assert.NotNull(Erro(await EsperarAsync(400, Enviar(null, 2014)), "clienteId"));
        Assert.NotNull(Erro(await EsperarAsync(400, Enviar(cliente, 1949)), "ano"));
        Assert.NotNull(Erro(await EsperarAsync(400, Enviar(cliente, 2029)), "ano"));
        await EsperarAsync(201, Enviar(cliente, 1950));
        await EsperarAsync(201, Enviar(cliente, 2028));
    }

    [Fact, Trait("Regra", "R2.2"), Trait("Regra", "R2.3")]
    public async Task Placa_repetida_e_recusada_mesmo_escrita_de_outro_jeito()
    {
        var cliente = await CriarClienteAsync();
        var id = await CriarVeiculoAsync(cliente, "abc-1234");
        Assert.Equal("ABC1234", (string?)(await BuscarAsync($"veiculos/{id}"))["placa"]);
        Task<HttpResponseMessage> Enviar(string placa) =>
            Atendente.PostAsJsonAsync("/api/veiculos", new { clienteId = cliente, placa, marca = "Fiat", modelo = "Uno", ano = 2014 });
        await EsperarAsync(409, Enviar("ABC 1234"));
        Assert.NotNull(Erro(await EsperarAsync(400, Enviar("1234ABC")), "placa"));
        // salvar o próprio veículo com a mesma placa continua valendo
        await EsperarAsync(200, Atendente.PutAsJsonAsync($"/api/veiculos/{id}", new { clienteId = cliente, placa = "ABC1234", marca = "Fiat", modelo = "Palio", ano = 2015 }));
    }

    [Fact, Trait("Regra", "R2.3"), Trait("Regra", "R11.1")]
    public async Task Duas_placas_iguais_ao_mesmo_tempo_gravam_uma_so()
    {
        var cliente = await CriarClienteAsync();
        var respostas = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ =>
            Atendente.PostAsJsonAsync("/api/veiculos", new { clienteId = cliente, placa = "XYZ9A99", marca = "Fiat", modelo = "Uno", ano = 2014 })));
        Assert.Equal(1, respostas.Count(r => (int)r.StatusCode == 201));
        Assert.Equal(7, respostas.Count(r => (int)r.StatusCode == 409));
    }

    [Fact, Trait("Regra", "R2.5"), Trait("Regra", "R3.4")]
    public async Task O_que_ja_foi_usado_em_ordem_nao_e_excluido()
    {
        var (veiculo, servico, peca) = (await CriarVeiculoAsync(), await CriarServicoAsync(), await CriarPecaAsync());
        var ordem = await AbrirOrdemAsync(veiculo);
        await EsperarAsync(200, IncluirAsync(Atendente, ordem, servicoId: servico));
        await EsperarAsync(200, IncluirAsync(Atendente, ordem, pecaId: peca));
        await EsperarAsync(409, Gerente.DeleteAsync($"/api/veiculos/{veiculo}"));
        await EsperarAsync(409, Gerente.DeleteAsync($"/api/servicos/{servico}"));
        await EsperarAsync(409, Gerente.DeleteAsync($"/api/pecas/{peca}"));
        await EsperarAsync(204, Gerente.DeleteAsync($"/api/servicos/{await CriarServicoAsync()}"));
        await EsperarAsync(204, Gerente.DeleteAsync($"/api/pecas/{await CriarPecaAsync(estoque: 0)}"));   // sem histórico (R14.6)
    }

    [Theory, Trait("Regra", "R3.1")]
    [InlineData("0", 400)]
    [InlineData("-1", 400)]
    [InlineData("10.999", 400)]
    [InlineData("100000", 400)]
    [InlineData("0.01", 201)]
    [InlineData("99999.99", 201)]
    public async Task Preco_tem_limite_e_duas_casas(string preco, int codigo)
    {
        var valor = decimal.Parse(preco, System.Globalization.CultureInfo.InvariantCulture);
        await EsperarAsync(codigo, Gerente.PostAsJsonAsync("/api/servicos", new { nome = "Revisão", preco = valor }));
        await EsperarAsync(codigo, Gerente.PostAsJsonAsync("/api/pecas", new { codigo = "X1", nome = "Filtro", preco = valor, estoque = 0, estoqueMinimo = 0 }));
    }

    [Fact, Trait("Regra", "R3.2")]
    public async Task Codigo_de_peca_repetido_e_recusado()
    {
        await CriarPecaAsync(codigo: "OLEO-1");
        await EsperarAsync(409, Gerente.PostAsJsonAsync("/api/pecas", new { codigo = " oleo-1 ", nome = "Outro", preco = 1m, estoque = 0, estoqueMinimo = 0 }));
    }

    [Fact, Trait("Regra", "R7.5"), Trait("Regra", "R7.6")]
    public async Task Estoque_muda_por_entrada_e_nao_pelo_cadastro()
    {
        var peca = await CriarPecaAsync(estoque: 5, codigo: "F1", estoqueMinimo: 4);
        Assert.False((bool)(await BuscarAsync($"pecas/{peca}"))["repor"]!);
        var alterada = await EsperarAsync(200, Gerente.PutAsJsonAsync($"/api/pecas/{peca}", new { codigo = "F1", nome = "Filtro", preco = 50m, estoqueMinimo = 5, estoque = 999 }));
        Assert.Equal(5, (int)alterada!["estoque"]!);
        Assert.True((bool)alterada["repor"]!);   // igual ao mínimo já conta
        var lista = await BuscarAsync("pecas?repor=true");
        Assert.Equal(1, (int)lista["total"]!);
        Assert.True((bool)lista["itens"]![0]!["repor"]!);

        var entrada = await EsperarAsync(200, Gerente.PostAsJsonAsync($"/api/pecas/{peca}/entradas", new { quantidade = 3 }));
        Assert.Equal(8, (int)entrada!["estoque"]!);
        await EsperarAsync(400, Gerente.PostAsJsonAsync($"/api/pecas/{peca}/entradas", new { quantidade = -3 }));
        await EsperarAsync(404, Gerente.PostAsJsonAsync("/api/pecas/999999/entradas", new { quantidade = 1 }));
    }
}

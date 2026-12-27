using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Rotas;

public record DadosVeiculo
{
    [Obrigatorio] public int? ClienteId { get; init; }
    [Placa] public string? Placa { get; init; }
    [Texto(2, 50)] public string? Marca { get; init; }
    [Texto(1, 50)] public string? Modelo { get; init; }
    [Obrigatorio] public int? Ano { get; init; }
}

public record VeiculoResposta(int Id, int ClienteId, string Cliente, string Placa, string Marca, string Modelo, int Ano);

public static class VeiculosRotas
{
    static readonly Expression<Func<Veiculo, VeiculoResposta>> Resposta =
        v => new VeiculoResposta(v.Id, v.ClienteId, v.Cliente!.Nome, v.Placa, v.Marca, v.Modelo, v.Ano);

    public static void MapearVeiculos(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/veiculos");

        rotas.MapGet("/", (Banco banco, string? busca, int? clienteId,
            [Inteiro(1, Paginacao.UltimaPagina)] int pagina = 1, [Inteiro(1, Paginacao.Maximo)] int tamanho = Paginacao.Padrao) =>
        {
            var consulta = banco.Veiculos.AsQueryable();
            if (clienteId is not null)
                consulta = consulta.Where(v => v.ClienteId == clienteId);
            if (!string.IsNullOrWhiteSpace(busca))
            {
                var texto = busca.Trim();
                var placa = Placa.Normalizar(texto);
                consulta = consulta.Where(v => v.Placa.Contains(placa) || v.Modelo.Contains(texto) || v.Cliente!.Nome.Contains(texto));
            }
            return consulta.OrderBy(v => v.Placa).Select(Resposta).PaginarAsync(pagina, tamanho);
        });

        rotas.MapGet("/{id:int}", BuscarRespostaAsync);

        rotas.MapPost("/", async (DadosVeiculo dados, Banco banco, Relogio relogio) =>
        {
            var veiculo = new Veiculo { Placa = "", Marca = "", Modelo = "" };
            await CopiarAsync(dados, veiculo, banco, relogio);
            banco.Veiculos.Add(veiculo);
            await banco.SaveChangesAsync();
            return Results.Created($"/api/veiculos/{veiculo.Id}", await BuscarRespostaAsync(veiculo.Id, banco));
        });

        rotas.MapPut("/{id:int}", async (int id, DadosVeiculo dados, Banco banco, Relogio relogio) =>
        {
            var veiculo = await BuscarAsync(banco, id);
            await CopiarAsync(dados, veiculo, banco, relogio);
            await banco.SaveChangesAsync();
            return await BuscarRespostaAsync(id, banco);
        });

        rotas.MapDelete("/{id:int}", async (int id, Banco banco) =>
        {
            var veiculo = await BuscarAsync(banco, id);
            if (await banco.Ordens.AnyAsync(o => o.VeiculoId == id))
                throw new RegraVioladaException("Este veículo tem ordem de serviço e não pode ser excluído.");
            if (await banco.Agendamentos.AnyAsync(a => a.VeiculoId == id))
                throw new RegraVioladaException("Este veículo tem agendamento e não pode ser excluído.");
            banco.Veiculos.Remove(veiculo);
            await banco.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    static async Task<Veiculo> BuscarAsync(Banco banco, int id) =>
        await banco.Veiculos.FindAsync(id) ?? throw new NaoEncontradoException("Veículo não encontrado.");

    static async Task<VeiculoResposta> BuscarRespostaAsync(int id, Banco banco) =>
        await banco.Veiculos.Where(v => v.Id == id).Select(Resposta).SingleOrDefaultAsync()
        ?? throw new NaoEncontradoException("Veículo não encontrado.");

    static async Task CopiarAsync(DadosVeiculo dados, Veiculo veiculo, Banco banco, Relogio relogio)
    {
        var anoMaximo = relogio.Hoje.Year + 1;
        if (dados.Ano < 1950 || dados.Ano > anoMaximo)
            throw new DadoInvalidoException("ano", $"O ano vai de 1950 a {anoMaximo}.");
        if (!await banco.Clientes.AnyAsync(c => c.Id == dados.ClienteId))
            throw new DadoInvalidoException("clienteId", "O cliente informado não existe.");
        var placa = Placa.Normalizar(dados.Placa);
        if (await banco.Veiculos.AnyAsync(v => v.Placa == placa && v.Id != veiculo.Id))
            throw new RegraVioladaException($"A placa {placa} já está cadastrada.");
        veiculo.ClienteId = dados.ClienteId!.Value;
        veiculo.Placa = placa;
        veiculo.Marca = dados.Marca!.Trim();
        veiculo.Modelo = dados.Modelo!.Trim();
        veiculo.Ano = dados.Ano!.Value;
    }
}

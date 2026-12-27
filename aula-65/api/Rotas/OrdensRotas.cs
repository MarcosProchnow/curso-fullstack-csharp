using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Rotas;

public record NovaOrdem
{
    [Obrigatorio] public int? VeiculoId { get; init; }
    [Texto(3, 500)] public string? Problema { get; init; }
    [Obrigatorio] public DateOnly? PrevisaoEntrega { get; init; }
}

public record OrdemResposta(int Id, EstadoOrdem Estado, string Problema, VeiculoResposta Veiculo,
    DateTimeOffset AbertaEm, DateOnly PrevisaoEntrega, bool Atrasada,
    DateTimeOffset? ConcluidaEm, DateTimeOffset? CanceladaEm, string? MotivoCancelamento);

public static class OrdensRotas
{
    public static void MapearOrdens(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/ordens");

        rotas.MapGet("/{id:int}", RespostaAsync);

        rotas.MapPost("/", async (NovaOrdem dados, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            var ordem = await ordens.AbrirAsync(dados.VeiculoId!.Value, dados.Problema!.Trim(), dados.PrevisaoEntrega!.Value);
            return Results.Created($"/api/ordens/{ordem.Id}", await RespostaAsync(ordem.Id, banco, relogio));
        });

    }

    static async Task<OrdemResposta> RespostaAsync(int id, Banco banco, Relogio relogio)
    {
        var o = await banco.Ordens.AsNoTracking()
            .Include(x => x.Veiculo!.Cliente)
            .SingleOrDefaultAsync(x => x.Id == id) ?? throw new NaoEncontradoException("Ordem não encontrada.");

        var v = o.Veiculo!;
        var atrasada = o.Estado is EstadoOrdem.Aberta or EstadoOrdem.Aprovada && o.PrevisaoEntrega < relogio.Hoje;
        return new OrdemResposta(o.Id, o.Estado, o.Problema,
            new VeiculoResposta(v.Id, v.ClienteId, v.Cliente!.Nome, v.Placa, v.Marca, v.Modelo, v.Ano),
            o.AbertaEm, o.PrevisaoEntrega, atrasada,
            o.ConcluidaEm,
            o.CanceladaEm, o.MotivoCancelamento);
    }
}

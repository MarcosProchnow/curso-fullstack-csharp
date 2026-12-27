using System.Globalization;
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

public record DadosCancelamento
{
    [Texto(3, 200)] public string? Motivo { get; init; }
}

public record OrdemNaLista(int Id, EstadoOrdem Estado, string Cliente, string Placa, string Modelo,
    DateTimeOffset AbertaEm, DateOnly PrevisaoEntrega, bool Atrasada);

public record OrdemResposta(int Id, EstadoOrdem Estado, string Problema, VeiculoResposta Veiculo,
    DateTimeOffset AbertaEm, DateOnly PrevisaoEntrega, bool Atrasada,
    DateTimeOffset? ConcluidaEm, DateTimeOffset? CanceladaEm, string? MotivoCancelamento);

public static class OrdensRotas
{
    public static void MapearOrdens(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/ordens");

        rotas.MapGet("/", (Banco banco, Relogio relogio, string? busca, EstadoOrdem? estado, int? veiculoId, bool atrasadas = false,
            [Inteiro(1, Paginacao.UltimaPagina)] int pagina = 1, [Inteiro(1, Paginacao.Maximo)] int tamanho = Paginacao.Padrao) =>
        {
            var hoje = relogio.Hoje;
            var consulta = banco.Ordens.AsQueryable();
            if (estado is not null)
                consulta = consulta.Where(o => o.Estado == estado);
            if (veiculoId is not null)
                consulta = consulta.Where(o => o.VeiculoId == veiculoId);
            if (atrasadas)
                consulta = consulta.Where(o => (o.Estado == EstadoOrdem.Aberta || o.Estado == EstadoOrdem.Aprovada) && o.PrevisaoEntrega < hoje);
            if (!string.IsNullOrWhiteSpace(busca))
            {
                var texto = busca.Trim();
                var comPrefixo = texto.StartsWith("OS", StringComparison.OrdinalIgnoreCase);
                var ehNumero = int.TryParse(comPrefixo ? texto[2..] : texto, NumberStyles.AllowLeadingWhite, CultureInfo.InvariantCulture, out var numero);
                var placa = Placa.Normalizar(texto);
                // "OS 000123" ou mais de 4 algarismos só pode ser o número da ordem, e a chave primária acha na hora
                consulta = ehNumero && (comPrefixo || texto.Length > 4)
                    ? consulta.Where(o => o.Id == numero)
                    : consulta.Where(o => o.Id == numero || o.Veiculo!.Placa.Contains(placa) || o.Veiculo.Cliente!.Nome.Contains(texto));
            }
            return consulta.OrderByDescending(o => o.Id)
                .Select(o => new OrdemNaLista(o.Id, o.Estado, o.Veiculo!.Cliente!.Nome, o.Veiculo.Placa, o.Veiculo.Modelo,
                    o.AbertaEm, o.PrevisaoEntrega,
                    (o.Estado == EstadoOrdem.Aberta || o.Estado == EstadoOrdem.Aprovada) && o.PrevisaoEntrega < hoje))
                .PaginarAsync(pagina, tamanho);
        });

        rotas.MapGet("/{id:int}", RespostaAsync);

        rotas.MapPost("/", async (NovaOrdem dados, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            var ordem = await ordens.AbrirAsync(dados.VeiculoId!.Value, dados.Problema!.Trim(), dados.PrevisaoEntrega!.Value);
            return Results.Created($"/api/ordens/{ordem.Id}", await RespostaAsync(ordem.Id, banco, relogio));
        });

        rotas.MapPost("/{id:int}/aprovacao", async (int id, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            await ordens.AprovarAsync(id);
            return await RespostaAsync(id, banco, relogio);
        });

        rotas.MapPost("/{id:int}/conclusao", async (int id, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            await ordens.ConcluirAsync(id);
            return await RespostaAsync(id, banco, relogio);
        });

        rotas.MapPost("/{id:int}/cancelamento", async (int id, DadosCancelamento dados, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            await ordens.CancelarAsync(id, dados.Motivo!.Trim());
            return await RespostaAsync(id, banco, relogio);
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

using System.Globalization;
using System.Security.Claims;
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

public record NovoItem
{
    public int? ServicoId { get; init; }
    public int? PecaId { get; init; }
    [Inteiro(1, Ordem.QuantidadeMaxima)] public int? Quantidade { get; init; }
}

public record NovaQuantidade
{
    [Inteiro(1, Ordem.QuantidadeMaxima)] public int? Quantidade { get; init; }
}

public record DadosAprovacao
{
    [Texto(2, 100)] public string? AutorizadaPor { get; init; }
    [Obrigatorio] public MeioAprovacao? Meio { get; init; }
}

public record DadosCancelamento
{
    [Texto(3, 200)] public string? Motivo { get; init; }
}

public record OrdemNaLista(int Id, EstadoOrdem Estado, string Cliente, string Placa, string Modelo,
    DateTimeOffset AbertaEm, DateOnly PrevisaoEntrega, bool Atrasada, decimal Total);

/// <summary>Estoque só vem preenchido em peça de ordem aberta, para a tela avisar a falta antes de aprovar.</summary>
public record ItemResposta(int Id, int? ServicoId, int? PecaId, string Descricao, int Quantidade,
    decimal PrecoUnitario, decimal Total, int? Estoque, bool Falta);

public record OrdemResposta(int Id, EstadoOrdem Estado, string Problema, VeiculoResposta Veiculo,
    DateTimeOffset AbertaEm, DateOnly PrevisaoEntrega, bool Atrasada,
    IReadOnlyList<ItemResposta> Itens, decimal Subtotal, decimal Desconto, decimal Total,
    string? AutorizadaPor, MeioAprovacao? MeioAprovacao, DateTimeOffset? AprovadaEm, string? AprovadaPorUsuario,
    DateTimeOffset? ConcluidaEm, DateOnly? GarantiaAte, DateTimeOffset? CanceladaEm, string? MotivoCancelamento);

public record GarantiaResposta(DateOnly Retorno, DateOnly ValidaAte, bool Valida);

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
                    (o.Estado == EstadoOrdem.Aberta || o.Estado == EstadoOrdem.Aprovada) && o.PrevisaoEntrega < hoje, o.Total))
                .PaginarAsync(pagina, tamanho);
        });

        rotas.MapGet("/{id:int}", RespostaAsync);

        rotas.MapPost("/", async (NovaOrdem dados, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            var ordem = await ordens.AbrirAsync(dados.VeiculoId!.Value, dados.Problema!.Trim(), dados.PrevisaoEntrega!.Value);
            return Results.Created($"/api/ordens/{ordem.Id}", await RespostaAsync(ordem.Id, banco, relogio));
        });

        rotas.MapPost("/{id:int}/itens", async (int id, NovoItem dados, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            if (dados is { ServicoId: { } servicoId, PecaId: null })
                await ordens.IncluirServicoAsync(id, servicoId, dados.Quantidade!.Value);
            else if (dados is { ServicoId: null, PecaId: { } pecaId })
                await ordens.IncluirPecaAsync(id, pecaId, dados.Quantidade!.Value);
            else
                throw new DadoInvalidoException("item", "Escolha um serviço ou uma peça.");
            return await RespostaAsync(id, banco, relogio);
        });

        rotas.MapPut("/{id:int}/itens/{itemId:int}", async (int id, int itemId, NovaQuantidade dados, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            await ordens.AlterarQuantidadeAsync(id, itemId, dados.Quantidade!.Value);
            return await RespostaAsync(id, banco, relogio);
        });

        rotas.MapDelete("/{id:int}/itens/{itemId:int}", async (int id, int itemId, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            await ordens.RemoverItemAsync(id, itemId);
            return await RespostaAsync(id, banco, relogio);
        });

        rotas.MapPost("/{id:int}/aprovacao", async (int id, DadosAprovacao dados, ClaimsPrincipal usuario, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            var usuarioId = int.Parse(usuario.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await ordens.AprovarAsync(id, dados.AutorizadaPor!.Trim(), dados.Meio!.Value, usuarioId);
            return await RespostaAsync(id, banco, relogio);
        });

        rotas.MapPost("/{id:int}/conclusao", async (int id, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            await ordens.ConcluirAsync(id);
            return await RespostaAsync(id, banco, relogio);
        });

        rotas.MapPost("/{id:int}/cancelamento", async (int id, DadosCancelamento dados, ClaimsPrincipal usuario, GerenciadorDeOrdens ordens, Banco banco, Relogio relogio) =>
        {
            await ordens.CancelarAsync(id, dados.Motivo!.Trim(), usuario.IsInRole(nameof(Perfil.Gerente)));
            return await RespostaAsync(id, banco, relogio);
        });

        rotas.MapGet("/{id:int}/garantia", async (int id, DateOnly? retorno, Banco banco, Relogio relogio) =>
        {
            var ordem = await banco.Ordens.AsNoTracking().SingleOrDefaultAsync(o => o.Id == id)
                ?? throw new NaoEncontradoException("Ordem não encontrada.");
            if (ordem.ConcluidaEm is not { } conclusao)
                throw new RegraVioladaException("A garantia começa quando a ordem é concluída.");
            var entrega = Relogio.DataEmBrasilia(conclusao);
            var dia = retorno ?? relogio.Hoje;
            return new GarantiaResposta(dia, Garantia.ValidaAte(entrega), Garantia.EstaValida(entrega, dia));
        });
    }

    static async Task<OrdemResposta> RespostaAsync(int id, Banco banco, Relogio relogio)
    {
        var o = await banco.Ordens.AsNoTracking()
            .Include(x => x.Itens).Include(x => x.AprovadaPorUsuario).Include(x => x.Veiculo!.Cliente)
            .SingleOrDefaultAsync(x => x.Id == id) ?? throw new NaoEncontradoException("Ordem não encontrada.");

        var estoque = new Dictionary<int, int>();
        if (o.Estado == EstadoOrdem.Aberta)
        {
            var pecas = o.Itens.Where(i => i.PecaId != null).Select(i => i.PecaId!.Value).ToList();
            estoque = await banco.Pecas.Where(p => pecas.Contains(p.Id)).ToDictionaryAsync(p => p.Id, p => p.Estoque);
        }
        var itens = o.Itens.OrderBy(i => i.Id).Select(i =>
        {
            int? disponivel = i.PecaId is { } p && estoque.TryGetValue(p, out var e) ? e : null;
            return new ItemResposta(i.Id, i.ServicoId, i.PecaId, i.Descricao, i.Quantidade, i.PrecoUnitario, i.Total,
                disponivel, disponivel < i.Quantidade);
        }).ToList();

        var v = o.Veiculo!;
        var atrasada = o.Estado is EstadoOrdem.Aberta or EstadoOrdem.Aprovada && o.PrevisaoEntrega < relogio.Hoje;
        return new OrdemResposta(o.Id, o.Estado, o.Problema,
            new VeiculoResposta(v.Id, v.ClienteId, v.Cliente!.Nome, v.Placa, v.Marca, v.Modelo, v.Ano),
            o.AbertaEm, o.PrevisaoEntrega, atrasada, itens, o.Subtotal, o.Desconto, o.Total,
            o.AutorizadaPor, o.MeioAprovacao, o.AprovadaEm, o.AprovadaPorUsuario?.Nome,
            o.ConcluidaEm, o.ConcluidaEm is { } c ? Garantia.ValidaAte(Relogio.DataEmBrasilia(c)) : null,
            o.CanceladaEm, o.MotivoCancelamento);
    }
}

using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Rotas;

/// <summary>Sem o estoque: ele só muda por entrada, aprovação ou cancelamento.</summary>
public record DadosPeca
{
    [Texto(1, 20)] public string? Codigo { get; init; }
    [Texto(2, 100)] public string? Nome { get; init; }
    [Preco] public decimal? Preco { get; init; }
    [Inteiro(0, 99_999)] public int? EstoqueMinimo { get; init; }
}

public record NovaPeca : DadosPeca
{
    [Inteiro(0, 99_999)] public int? Estoque { get; init; }
}

public record EntradaDePeca
{
    [Inteiro(1, 99_999)] public int? Quantidade { get; init; }
}

public record PecaResposta(int Id, string Codigo, string Nome, decimal Preco, int Estoque, int EstoqueMinimo, bool Repor);

public record MovimentoResposta(int Id, TipoMovimento Tipo, int Quantidade, int SaldoDepois, int? OrdemId, string? Usuario, DateTimeOffset Quando);

public static class PecasRotas
{
    public static void MapearPecas(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/pecas");

        rotas.MapGet("/", (Banco banco, string? busca, bool repor = false,
            [Inteiro(1, Paginacao.UltimaPagina)] int pagina = 1, [Inteiro(1, Paginacao.Maximo)] int tamanho = Paginacao.Padrao) =>
        {
            var consulta = banco.Pecas.AsQueryable();
            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(p => p.Nome.Contains(busca.Trim()) || p.Codigo.Contains(busca.Trim()));
            if (repor)
                consulta = consulta.Where(p => p.Estoque <= p.EstoqueMinimo);
            return consulta.OrderBy(p => p.Nome).ThenBy(p => p.Id)
                .Select(p => new PecaResposta(p.Id, p.Codigo, p.Nome, p.Preco, p.Estoque, p.EstoqueMinimo, p.Estoque <= p.EstoqueMinimo))
                .PaginarAsync(pagina, tamanho);
        });

        rotas.MapGet("/{id:int}", async (int id, Banco banco) => Resposta(await BuscarAsync(banco, id)));

        rotas.MapPost("/", async (NovaPeca dados, ClaimsPrincipal usuario, ControleDeEstoque estoque, Banco banco) =>
        {
            var peca = new Peca { Codigo = "", Nome = "", Estoque = dados.Estoque!.Value };
            await CopiarAsync(dados, peca, banco);
            banco.Pecas.Add(peca);
            estoque.RegistrarSaldoInicial(peca, usuario.Id());
            await banco.SaveChangesAsync();
            return Results.Created($"/api/pecas/{peca.Id}", Resposta(peca));
        }).RequireAuthorization(Politicas.Gerente);

        rotas.MapPut("/{id:int}", async (int id, DadosPeca dados, Banco banco) =>
        {
            var peca = await BuscarAsync(banco, id);
            await CopiarAsync(dados, peca, banco);
            await banco.SaveChangesAsync();
            return Resposta(peca);
        }).RequireAuthorization(Politicas.Gerente);

        rotas.MapDelete("/{id:int}", async (int id, Banco banco) =>
        {
            var peca = await BuscarAsync(banco, id);
            if (await banco.ItensOrdem.AnyAsync(i => i.PecaId == id))
                throw new RegraVioladaException("Esta peça já foi usada em uma ordem e não pode ser excluída.");
            if (await banco.Movimentos.AnyAsync(m => m.PecaId == id))
                throw new RegraVioladaException("Esta peça tem histórico de estoque e não pode ser excluída.");
            banco.Pecas.Remove(peca);
            await banco.SaveChangesAsync();
            return Results.NoContent();
        }).RequireAuthorization(Politicas.Gerente);

        rotas.MapPost("/{id:int}/entradas", async (int id, EntradaDePeca dados, ClaimsPrincipal usuario, ControleDeEstoque estoque, Banco banco) =>
        {
            await estoque.DarEntradaAsync(id, dados.Quantidade!.Value, usuario.Id());
            return Resposta(await BuscarAsync(banco, id));
        }).RequireAuthorization(Politicas.Gerente);

        rotas.MapGet("/{id:int}/movimentos", async (int id, Banco banco,
            [Inteiro(1, Paginacao.UltimaPagina)] int pagina = 1, [Inteiro(1, Paginacao.Maximo)] int tamanho = Paginacao.Padrao) =>
        {
            await BuscarAsync(banco, id);
            return await banco.Movimentos.Where(m => m.PecaId == id).OrderByDescending(m => m.Id)
                .Select(m => new MovimentoResposta(m.Id, m.Tipo, m.Quantidade, m.SaldoDepois, m.OrdemId, m.Usuario!.Nome, m.Quando))
                .PaginarAsync(pagina, tamanho);
        }).RequireAuthorization(Politicas.Gerente);
    }

    static async Task<Peca> BuscarAsync(Banco banco, int id) =>
        await banco.Pecas.FindAsync(id) ?? throw new NaoEncontradoException("Peça não encontrada.");

    static async Task CopiarAsync(DadosPeca dados, Peca peca, Banco banco)
    {
        var codigo = dados.Codigo!.Trim().ToUpperInvariant();
        if (await banco.Pecas.AnyAsync(p => p.Codigo == codigo && p.Id != peca.Id))
            throw new RegraVioladaException($"O código {codigo} já está cadastrado.");
        peca.Codigo = codigo;
        peca.Nome = dados.Nome!.Trim();
        peca.Preco = dados.Preco!.Value;
        peca.EstoqueMinimo = dados.EstoqueMinimo!.Value;
    }

    static PecaResposta Resposta(Peca p) =>
        new(p.Id, p.Codigo, p.Nome, p.Preco, p.Estoque, p.EstoqueMinimo, p.Estoque <= p.EstoqueMinimo);
}

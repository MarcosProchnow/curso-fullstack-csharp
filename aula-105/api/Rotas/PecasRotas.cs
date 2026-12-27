using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Rotas;

public record DadosPeca
{
    [Texto(1, 20)] public string? Codigo { get; init; }
    [Texto(2, 100)] public string? Nome { get; init; }
    [Preco] public decimal? Preco { get; init; }
    [Inteiro(0, 99_999)] public int? Estoque { get; init; }
    [Inteiro(0, 99_999)] public int? EstoqueMinimo { get; init; }
}

public record PecaResposta(int Id, string Codigo, string Nome, decimal Preco, int Estoque, int EstoqueMinimo);

public static class PecasRotas
{
    public static void MapearPecas(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/pecas");

        rotas.MapGet("/", (Banco banco, string? busca,
            [Inteiro(1, Paginacao.UltimaPagina)] int pagina = 1, [Inteiro(1, Paginacao.Maximo)] int tamanho = Paginacao.Padrao) =>
        {
            var consulta = banco.Pecas.AsQueryable();
            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(p => p.Nome.Contains(busca.Trim()) || p.Codigo.Contains(busca.Trim()));
            return consulta.OrderBy(p => p.Nome).ThenBy(p => p.Id)
                .Select(p => new PecaResposta(p.Id, p.Codigo, p.Nome, p.Preco, p.Estoque, p.EstoqueMinimo))
                .PaginarAsync(pagina, tamanho);
        });

        rotas.MapGet("/{id:int}", async (int id, Banco banco) => Resposta(await BuscarAsync(banco, id)));

        rotas.MapPost("/", async (DadosPeca dados, Banco banco) =>
        {
            var peca = new Peca { Codigo = "", Nome = "" };
            await CopiarAsync(dados, peca, banco);
            banco.Pecas.Add(peca);
            await banco.SaveChangesAsync();
            return Results.Created($"/api/pecas/{peca.Id}", Resposta(peca));
        });

        rotas.MapPut("/{id:int}", async (int id, DadosPeca dados, Banco banco) =>
        {
            var peca = await BuscarAsync(banco, id);
            await CopiarAsync(dados, peca, banco);
            await banco.SaveChangesAsync();
            return Resposta(peca);
        });

        rotas.MapDelete("/{id:int}", async (int id, Banco banco) =>
        {
            var peca = await BuscarAsync(banco, id);
            if (await banco.ItensOrdem.AnyAsync(i => i.PecaId == id))
                throw new RegraVioladaException("Esta peça já foi usada em uma ordem e não pode ser excluída.");
            banco.Pecas.Remove(peca);
            await banco.SaveChangesAsync();
            return Results.NoContent();
        });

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
        peca.Estoque = dados.Estoque!.Value;
        peca.EstoqueMinimo = dados.EstoqueMinimo!.Value;
    }

    static PecaResposta Resposta(Peca p) =>
        new(p.Id, p.Codigo, p.Nome, p.Preco, p.Estoque, p.EstoqueMinimo);
}

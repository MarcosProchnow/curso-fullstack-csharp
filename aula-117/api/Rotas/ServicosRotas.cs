using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Rotas;

public record DadosServico
{
    [Texto(2, 100)] public string? Nome { get; init; }
    [Preco] public decimal? Preco { get; init; }
}

public static class ServicosRotas
{
    public static void MapearServicos(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/servicos");

        rotas.MapGet("/", (Banco banco, string? busca,
            [Inteiro(1, Paginacao.UltimaPagina)] int pagina = 1, [Inteiro(1, Paginacao.Maximo)] int tamanho = Paginacao.Padrao) =>
        {
            var consulta = banco.Servicos.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(s => s.Nome.Contains(busca.Trim()));
            return consulta.OrderBy(s => s.Nome).ThenBy(s => s.Id).PaginarAsync(pagina, tamanho);
        });

        rotas.MapGet("/{id:int}", (int id, Banco banco) => BuscarAsync(banco, id));

        rotas.MapPost("/", async (DadosServico dados, Banco banco) =>
        {
            var servico = new Servico { Nome = dados.Nome!.Trim(), Preco = dados.Preco!.Value };
            banco.Servicos.Add(servico);
            await banco.SaveChangesAsync();
            return Results.Created($"/api/servicos/{servico.Id}", servico);
        }).RequireAuthorization(Politicas.Gerente);

        rotas.MapPut("/{id:int}", async (int id, DadosServico dados, Banco banco) =>
        {
            var servico = await BuscarAsync(banco, id);
            servico.Nome = dados.Nome!.Trim();
            servico.Preco = dados.Preco!.Value;
            await banco.SaveChangesAsync();
            return servico;
        }).RequireAuthorization(Politicas.Gerente);

        rotas.MapDelete("/{id:int}", async (int id, Banco banco) =>
        {
            var servico = await BuscarAsync(banco, id);
            if (await banco.ItensOrdem.AnyAsync(i => i.ServicoId == id))
                throw new RegraVioladaException("Este serviço já foi usado em uma ordem e não pode ser excluído.");
            banco.Servicos.Remove(servico);
            await banco.SaveChangesAsync();
            return Results.NoContent();
        }).RequireAuthorization(Politicas.Gerente);
    }

    static async Task<Servico> BuscarAsync(Banco banco, int id) =>
        await banco.Servicos.FindAsync(id) ?? throw new NaoEncontradoException("Serviço não encontrado.");
}

using Microsoft.EntityFrameworkCore;

namespace Oficina.Rotas;

public record Pagina<T>(IReadOnlyList<T> Itens, int Total, int Numero, int Tamanho);

public static class Paginacao
{
    public const int Padrao = 20, Maximo = 100, UltimaPagina = 1_000_000;

    public static async Task<Pagina<T>> PaginarAsync<T>(this IQueryable<T> consulta, int pagina, int tamanho) =>
        new(await consulta.Skip((pagina - 1) * tamanho).Take(tamanho).ToListAsync(), await consulta.CountAsync(), pagina, tamanho);
}

using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Rotas;

public static class ClientesRotas
{
    public static void MapearClientes(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/clientes");

        rotas.MapGet("/", (Banco banco, string? busca, int pagina = 1, int tamanho = Paginacao.Padrao) =>
        {
            var consulta = banco.Clientes.AsQueryable();
            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(c => c.Nome.Contains(busca.Trim()));
            return consulta.OrderBy(c => c.Nome).ThenBy(c => c.Id)
                .PaginarAsync(Math.Clamp(pagina, 1, Paginacao.UltimaPagina), Math.Clamp(tamanho, 1, Paginacao.Maximo));
        });

        rotas.MapGet("/{id:int}", async (int id, Banco banco) =>
            await banco.Clientes.FindAsync(id) is { } cliente ? Results.Ok(cliente) : Results.NotFound());

        rotas.MapPost("/", async (Cliente cliente, Banco banco) =>
        {
            banco.Clientes.Add(cliente);
            await banco.SaveChangesAsync();
            return Results.Created($"/api/clientes/{cliente.Id}", cliente);
        });

        rotas.MapPut("/{id:int}", async (int id, Cliente dados, Banco banco) =>
        {
            if (await banco.Clientes.FindAsync(id) is not { } cliente) return Results.NotFound();
            cliente.Nome = dados.Nome;
            cliente.Telefone = dados.Telefone;
            cliente.Email = dados.Email;
            await banco.SaveChangesAsync();
            return Results.Ok(cliente);
        });

        rotas.MapDelete("/{id:int}", async (int id, Banco banco) =>
        {
            if (await banco.Clientes.FindAsync(id) is not { } cliente) return Results.NotFound();
            banco.Clientes.Remove(cliente);
            await banco.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}

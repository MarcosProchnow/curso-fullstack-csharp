using Microsoft.EntityFrameworkCore;
using Oficina.Dados;

namespace Oficina.Rotas;

public static class ClientesRotas
{
    public static void MapearClientes(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/clientes");

        rotas.MapGet("/", (Banco banco) => banco.Clientes.OrderBy(c => c.Nome).ToListAsync());

        rotas.MapGet("/{id:int}", async (int id, Banco banco) =>
            await banco.Clientes.FindAsync(id) is { } cliente ? Results.Ok(cliente) : Results.NotFound());
    }
}

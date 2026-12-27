using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Rotas;

public record DadosCliente
{
    [Texto(2, 100)] public string? Nome { get; init; }
    [Telefone] public string? Telefone { get; init; }
    [EmailOpcional] public string? Email { get; init; }
}

public record ClienteResposta(int Id, string Nome, string Telefone, string? Email);

public static class ClientesRotas
{
    public static void MapearClientes(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/clientes");

        rotas.MapGet("/", (Banco banco, string? busca,
            [Inteiro(1, Paginacao.UltimaPagina)] int pagina = 1, [Inteiro(1, Paginacao.Maximo)] int tamanho = Paginacao.Padrao) =>
        {
            var consulta = banco.Clientes.AsQueryable();
            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(c => c.Nome.Contains(busca.Trim()));
            return consulta.OrderBy(c => c.Nome).ThenBy(c => c.Id)
                .Select(c => new ClienteResposta(c.Id, c.Nome, c.Telefone, c.Email))
                .PaginarAsync(pagina, tamanho);
        });

        rotas.MapGet("/{id:int}", async (int id, Banco banco) => Resposta(await BuscarAsync(banco, id)));

        rotas.MapPost("/", async (DadosCliente dados, Banco banco) =>
        {
            var cliente = new Cliente { Nome = "", Telefone = "" };
            Copiar(dados, cliente);
            banco.Clientes.Add(cliente);
            await banco.SaveChangesAsync();
            return Results.Created($"/api/clientes/{cliente.Id}", Resposta(cliente));
        });

        rotas.MapPut("/{id:int}", async (int id, DadosCliente dados, Banco banco) =>
        {
            var cliente = await BuscarAsync(banco, id);
            Copiar(dados, cliente);
            await banco.SaveChangesAsync();
            return Resposta(cliente);
        });

        rotas.MapDelete("/{id:int}", async (int id, Banco banco) =>
        {
            var cliente = await BuscarAsync(banco, id);
            if (await banco.Veiculos.AnyAsync(v => v.ClienteId == id))
                throw new RegraVioladaException("Este cliente tem veículo cadastrado e não pode ser excluído.");
            banco.Clientes.Remove(cliente);
            await banco.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    static async Task<Cliente> BuscarAsync(Banco banco, int id) =>
        await banco.Clientes.FindAsync(id) ?? throw new NaoEncontradoException("Cliente não encontrado.");

    static void Copiar(DadosCliente dados, Cliente cliente)
    {
        cliente.Nome = dados.Nome!.Trim();
        cliente.Telefone = TelefoneAttribute.SoNumeros(dados.Telefone!);
        cliente.Email = string.IsNullOrWhiteSpace(dados.Email) ? null : dados.Email.Trim();
    }

    static ClienteResposta Resposta(Cliente c) => new(c.Id, c.Nome, c.Telefone, c.Email);
}

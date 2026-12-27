using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Rotas;

/// <summary>Sem a imagem. A tela busca cada uma pelo endereço dela.</summary>
public record FotoResposta(int Id, DateTimeOffset EnviadaEm, string EnviadaPor);

public static class FotosRotas
{
    public static void MapearFotos(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/ordens/{id:int}/fotos");

        rotas.MapGet("/", async (int id, Banco banco) =>
        {
            if (!await banco.Ordens.AnyAsync(o => o.Id == id))
                throw new NaoEncontradoException("Ordem não encontrada.");
            return await ListarAsync(id, banco);
        });

        rotas.MapGet("/{fotoId:int}", async (int id, int fotoId, Banco banco, HttpResponse resposta) =>
        {
            var foto = await banco.Fotos.AsNoTracking().SingleOrDefaultAsync(f => f.Id == fotoId && f.OrdemId == id)
                ?? throw new NaoEncontradoException("Foto não encontrada nesta ordem.");
            resposta.Headers.XContentTypeOptions = "nosniff";   // o navegador usa o tipo que nós conferimos
            resposta.Headers.CacheControl = "no-store";         // nada fica guardado depois de sair do sistema
            return Results.File(foto.Conteudo, foto.Tipo);
        });

        // o corpo do pedido é a própria imagem: uma foto por pedido, sem formulário
        rotas.MapPost("/", async (int id, HttpRequest pedido, ClaimsPrincipal usuario, Fotos fotos, Banco banco) =>
        {
            var fotoId = await fotos.IncluirAsync(id, await LerAsync(pedido.Body), usuario.Id());
            return Results.Created($"/api/ordens/{id}/fotos/{fotoId}", await ListarAsync(id, banco));
        });

        rotas.MapDelete("/{fotoId:int}", async (int id, int fotoId, Fotos fotos, Banco banco) =>
        {
            await fotos.ExcluirAsync(id, fotoId);
            return await ListarAsync(id, banco);
        }).RequireAuthorization(Politicas.Gerente);
    }

    static Task<List<FotoResposta>> ListarAsync(int ordemId, Banco banco) =>
        banco.Fotos.Where(f => f.OrdemId == ordemId).OrderBy(f => f.Id)
            .Select(f => new FotoResposta(f.Id, f.EnviadaEm, f.Usuario!.Nome)).ToListAsync();

    /// <summary>Para de ler quando passa do limite, sem guardar o resto na memória.</summary>
    static async Task<byte[]> LerAsync(Stream corpo)
    {
        using var memoria = new MemoryStream();
        var bloco = new byte[81_920];
        int lidos;
        while ((lidos = await corpo.ReadAsync(bloco)) > 0)
        {
            if (memoria.Length + lidos > FotoDaOrdem.TamanhoMaximo)
                throw new DadoInvalidoException("foto", "A foto pode ter até 2 MB.");
            memoria.Write(bloco, 0, lidos);
        }
        return memoria.ToArray();
    }
}

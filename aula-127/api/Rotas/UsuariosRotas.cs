using Oficina.Dados;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Rotas;

public record DadosUsuario
{
    [Texto(2, 100)] public string? Nome { get; init; }
    [Obrigatorio] public Perfil? Perfil { get; init; }
}

public record NovoUsuario : DadosUsuario
{
    [Login] public string? Login { get; init; }
    [Senha] public string? Senha { get; init; }
}

public record NovaSenha
{
    [Senha] public string? Senha { get; init; }
}

/// <summary>Sem a senha e sem o resumo dela.</summary>
public record UsuarioResposta(int Id, string Nome, string Login, Perfil Perfil, bool Ativo);

public static class UsuariosRotas
{
    public static void MapearUsuarios(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/usuarios").RequireAuthorization(Politicas.Gerente);

        rotas.MapGet("/", (Banco banco, string? busca,
            [Inteiro(1, Paginacao.UltimaPagina)] int pagina = 1, [Inteiro(1, Paginacao.Maximo)] int tamanho = Paginacao.Padrao) =>
        {
            var consulta = banco.Usuarios.AsQueryable();
            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(u => u.Nome.Contains(busca.Trim()) || u.Login.Contains(busca.Trim()));
            return consulta.OrderByDescending(u => u.Ativo).ThenBy(u => u.Nome).ThenBy(u => u.Id)
                .Select(u => new UsuarioResposta(u.Id, u.Nome, u.Login, u.Perfil, u.Ativo))
                .PaginarAsync(pagina, tamanho);
        });

        rotas.MapPost("/", async (NovoUsuario dados, Equipe equipe) =>
        {
            var usuario = await equipe.CriarAsync(dados.Nome!.Trim(), dados.Login!, dados.Senha!, dados.Perfil!.Value);
            return Results.Created($"/api/usuarios/{usuario.Id}", Resposta(usuario));
        });

        rotas.MapPut("/{id:int}", async (int id, DadosUsuario dados, Equipe equipe) =>
            Resposta(await equipe.AlterarAsync(id, dados.Nome!.Trim(), dados.Perfil!.Value)));

        rotas.MapPost("/{id:int}/desativacao", async (int id, Equipe equipe) => Resposta(await equipe.DesativarAsync(id)));

        rotas.MapPost("/{id:int}/reativacao", async (int id, Equipe equipe) => Resposta(await equipe.ReativarAsync(id)));

        rotas.MapPost("/{id:int}/senha", async (int id, NovaSenha dados, Equipe equipe) =>
            Resposta(await equipe.TrocarSenhaAsync(id, dados.Senha!)));
    }

    static UsuarioResposta Resposta(Usuario u) => new(u.Id, u.Nome, u.Login, u.Perfil, u.Ativo);
}

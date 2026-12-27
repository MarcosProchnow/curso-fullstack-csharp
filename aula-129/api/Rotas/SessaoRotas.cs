using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Rotas;

public static class Politicas
{
    public const string Gerente = "Gerente";
}

public record DadosLogin
{
    [Texto(1, 50)] public string? Login { get; init; }
    [Texto(1, 200)] public string? Senha { get; init; }
}

public record SessaoResposta(string Nome, string Perfil);

public static class SessaoRotas
{
    const string Versao = "versao";

    public static void MapearSessao(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/sessao");

        rotas.MapPost("/", async (DadosLogin dados, Acesso acesso, HttpContext http) =>
        {
            var usuario = await acesso.EntrarAsync(dados.Login!.Trim(), dados.Senha!);
            if (usuario is null)
                return Results.Problem(statusCode: 401,
                    title: "Usuário ou senha inválidos. Depois de cinco erros, o acesso fica bloqueado por 15 minutos.");
            var identidade = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Role, usuario.Perfil.ToString()),
                new Claim(Versao, usuario.VersaoDaSessao.ToString())
            ], CookieAuthenticationDefaults.AuthenticationScheme);
            await http.SignInAsync(new ClaimsPrincipal(identidade));
            return Results.Ok(new SessaoResposta(usuario.Nome, usuario.Perfil.ToString()));
        }).AllowAnonymous();

        rotas.MapGet("/", (ClaimsPrincipal usuario) =>
            new SessaoResposta(usuario.FindFirstValue(ClaimTypes.Name)!, usuario.FindFirstValue(ClaimTypes.Role)!));

        rotas.MapDelete("/", async (HttpContext http) =>
        {
            await http.SignOutAsync();
            return Results.NoContent();
        }).AllowAnonymous();
    }

    /// <summary>O usuário que fez o pedido.</summary>
    public static int Id(this ClaimsPrincipal usuario) => int.Parse(usuario.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Encerra a sessão de quem foi desativado, mudou de perfil ou teve a senha trocada.</summary>
    public static async Task ConferirAsync(CookieValidatePrincipalContext sessao)
    {
        var acesso = sessao.HttpContext.RequestServices.GetRequiredService<Acesso>();
        if (int.TryParse(sessao.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            && int.TryParse(sessao.Principal?.FindFirstValue(Versao), out var versao)
            && await acesso.SessaoValeAsync(id, versao)) return;
        sessao.RejectPrincipal();
        await sessao.HttpContext.SignOutAsync();
    }
}

using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;
using Oficina.Regras;
using Oficina.Rotas;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddDbContext<Banco>(o => o.UseSqlServer(config.GetConnectionString("Oficina")));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<Relogio>();
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<ControleDeEstoque>();
builder.Services.AddScoped<GerenciadorDeOrdens>();
builder.Services.AddScoped<Acesso>();
builder.Services.AddScoped<Equipe>();
builder.Services.AddScoped<Agenda>();
builder.Services.AddScoped<Fotos>();
builder.Services.AddScoped<Painel>();

builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddValidation();
builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = c =>
{
    // o nome do campo sai como no JSON que a tela enviou: "nome", e não "Nome"
    if (c.ProblemDetails is HttpValidationProblemDetails validacao)
        validacao.Errors = validacao.Errors.ToDictionary(e => JsonNamingPolicy.CamelCase.ConvertName(e.Key), e => e.Value);
    c.ProblemDetails.Title = c.ProblemDetails switch
    {
        HttpValidationProblemDetails => "Confira os campos.",
        { Status: 401, Title: "Unauthorized" or null } => "Entre no sistema para continuar.",
        { Status: 403, Title: "Forbidden" or null } => "Seu perfil não tem permissão para isso.",
        { Status: 404, Title: "Not Found" or null } => "Endereço não encontrado.",
        _ => c.ProblemDetails.Title
    };
});
builder.Services.AddExceptionHandler<TratadorDeErros>();
builder.Services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.Cookie.Name = "oficina";
    o.Cookie.HttpOnly = true;                    // o JavaScript da página não lê
    o.Cookie.SameSite = SameSiteMode.Strict;     // outro site não consegue usar a sessão
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = false;
    o.Events.OnValidatePrincipal = SessaoRotas.ConferirAsync;
    o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = c => { c.Response.StatusCode = 403; return Task.CompletedTask; };
});
// toda rota exige login, menos as marcadas com AllowAnonymous
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(Politicas.Gerente, p => p.RequireRole(nameof(Perfil.Gerente)));

// sem as chaves guardadas, reiniciar a API derruba todas as sessões
if (config["PastaDasChaves"] is { Length: > 0 } pasta)
    builder.Services.AddDataProtection().SetApplicationName("Oficina").PersistKeysToFileSystem(new DirectoryInfo(pasta));

if (config["OrigemDaTela"] is { Length: > 0 } origem)
    builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origem).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();

if (args.Contains("instalar"))
{
    await Instalacao.ExecutarAsync(app.Services, config, comExemplos: args.Contains("--exemplos"));
    return;
}

app.UseExceptionHandler();
app.UseStatusCodePages();
if (config["OrigemDaTela"] is { Length: > 0 }) app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

var api = app.MapGroup("/api");
api.MapGet("/saude", () => new { situacao = "ok" }).AllowAnonymous();
api.MapearSessao();
api.MapearClientes();
api.MapearVeiculos();
api.MapearServicos();
api.MapearPecas();
api.MapearOrdens();
api.MapearFotos();
api.MapearAgenda();
api.MapearPainel();
api.MapearUsuarios();

app.Run();

public partial class Program;

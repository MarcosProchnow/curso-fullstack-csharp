using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Rotas;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddDbContext<Banco>(o => o.UseSqlServer(config.GetConnectionString("Oficina")));

builder.Services.AddValidation();
builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = c =>
{
    // o nome do campo sai como no JSON que a tela enviou: "nome", e não "Nome"
    if (c.ProblemDetails is HttpValidationProblemDetails validacao)
        validacao.Errors = validacao.Errors.ToDictionary(e => JsonNamingPolicy.CamelCase.ConvertName(e.Key), e => e.Value);
    c.ProblemDetails.Title = c.ProblemDetails switch
    {
        HttpValidationProblemDetails => "Confira os campos.",
        { Status: 404, Title: "Not Found" or null } => "Endereço não encontrado.",
        _ => c.ProblemDetails.Title
    };
});

var app = builder.Build();

app.UseStatusCodePages();

var api = app.MapGroup("/api");
api.MapGet("/saude", () => new { situacao = "ok" });
api.MapearClientes();
api.MapearPecas();

app.Run();

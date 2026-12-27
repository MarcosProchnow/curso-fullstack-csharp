using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Rotas;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddDbContext<Banco>(o => o.UseSqlServer(config.GetConnectionString("Oficina")));

var app = builder.Build();

var api = app.MapGroup("/api");
api.MapGet("/saude", () => new { situacao = "ok" });
api.MapearClientes();

app.Run();

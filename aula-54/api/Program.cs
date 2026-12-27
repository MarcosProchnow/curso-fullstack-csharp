using Microsoft.EntityFrameworkCore;
using Oficina.Dados;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddDbContext<Banco>(o => o.UseSqlServer(config.GetConnectionString("Oficina")));

var app = builder.Build();

app.MapGet("/api/saude", () => new { situacao = "ok" });
app.MapGet("/api/clientes", (Banco banco) => banco.Clientes.OrderBy(c => c.Nome).ToListAsync());

app.Run();

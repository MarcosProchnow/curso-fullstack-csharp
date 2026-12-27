var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/saude", () => new { situacao = "ok" });

app.Run();

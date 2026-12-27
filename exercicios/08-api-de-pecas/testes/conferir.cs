#:property PublishAot=false
// Confere a API de peças. Ligue a API e execute, na pasta oficina: dotnet run 08-api-de-pecas/testes/conferir.cs
using System.Net.Http.Json;
using System.Text.Json.Nodes;

using var http = new HttpClient { BaseAddress = new Uri("http://localhost:5080") };
var marca = "T8-" + DateTime.Now.ToString("HHmmss");   // para não esbarrar nas suas peças
int certos = 0, caso = 0;

try { await http.GetAsync("/api/saude"); }
catch (HttpRequestException)
{
    Console.WriteLine("A API não respondeu em http://localhost:5080. Ela está ligada?");
    return 1;
}

var lista = await Pedir("GET", "/api/pecas");
Conferir("lista com itens e total", lista.Codigo == 200 && lista.Corpo?["itens"] is JsonArray && lista.Corpo["total"] is not null);
Conferir("peça que não existe: 404", (await Pedir("GET", "/api/pecas/999999")).Codigo == 404);

var a = await Pedir("POST", "/api/pecas", Ficha($" {marca.ToLower()}-a ", $"Óleo {marca}", 39.90m, 6, 4));
Conferir("cadastrar: 201", a.Codigo == 201);
var lida = a.Endereco is null ? a with { Codigo = 0, Corpo = null } : await Pedir("GET", a.Endereco);
Conferir("o endereço da resposta leva à peça", lida.Codigo == 200 && Texto(lida, "nome") == $"Óleo {marca}");
Conferir("código em maiúsculas e sem espaços", Texto(lida, "codigo") == $"{marca}-A");
Conferir("preço com centavos", Numero(lida, "preco") == 39.90m);
Conferir("estoque e estoque mínimo", Numero(lida, "estoque") == 6 && Numero(lida, "estoqueMinimo") == 4);

var b = await Pedir("POST", "/api/pecas", Ficha($"{marca}-B", $"Filtro {marca}", 25m, 1, 0));
Conferir("busca por nome, sem acento", Total(await Pedir("GET", $"/api/pecas?busca=oleo%20{marca}")) == 1);
Conferir("busca por parte do código", Total(await Pedir("GET", $"/api/pecas?busca={marca}-B")) == 1);
Conferir("busca que não acha nada", Total(await Pedir("GET", $"/api/pecas?busca={marca}-nada")) == 0);
var pagina = await Pedir("GET", $"/api/pecas?busca={marca}&tamanho=1");
Conferir("página com 1 item e o total de todos", pagina.Corpo?["itens"] is JsonArray { Count: 1 } && Total(pagina) == 2);

Conferir("código repetido no cadastro: 409", (await Pedir("POST", "/api/pecas", Ficha($"{marca.ToLower()}-a", "Outra peça", 1m, 0, 0))).Codigo == 409);
var enderecoA = a.Endereco ?? "/api/pecas/999999";
var enderecoB = b.Endereco ?? "/api/pecas/999999";
Conferir("alterar com o próprio código: 200", (await Pedir("PUT", enderecoA, Ficha($"{marca}-A", $"Óleo {marca}", 42.50m, 5, 4))).Codigo == 200);
Conferir("a alteração foi gravada", Numero(await Pedir("GET", enderecoA), "preco") == 42.50m);
Conferir("alterar com o código de outra: 409", (await Pedir("PUT", enderecoB, Ficha($"{marca}-A", $"Filtro {marca}", 25m, 1, 0))).Codigo == 409);
Conferir("alterar peça que não existe: 404", a.Codigo == 201 && (await Pedir("PUT", "/api/pecas/999999", Ficha($"{marca}-X", "Nenhuma", 1m, 0, 0))).Codigo == 404);
Conferir("excluir: 204", (await Pedir("DELETE", enderecoB)).Codigo == 204);
Conferir("excluída não aparece mais: 404", b.Codigo == 201 && (await Pedir("GET", enderecoB)).Codigo == 404);
Conferir("excluir de novo: 404", b.Codigo == 201 && (await Pedir("DELETE", enderecoB)).Codigo == 404);

var soUma = true;
for (var rodada = 0; rodada < 10; rodada++)   // sem o índice único, uma rodada só pode dar certo por sorte
{
    var iguais = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Pedir("POST", "/api/pecas", Ficha($"{marca}-C{rodada}", $"Vela {marca}", 10m, 0, 0))));
    soUma &= iguais.Count(r => r.Codigo == 201) == 1;
}
Conferir("8 cadastros iguais ao mesmo tempo: só 1 entra", soUma);

// limpa o que o teste criou
var sobras = (await Pedir("GET", $"/api/pecas?busca={marca}&tamanho=100")).Corpo?["itens"] as JsonArray ?? [];
foreach (var peca in sobras) await Pedir("DELETE", $"/api/pecas/{peca!["id"]}");

Console.WriteLine();
Console.WriteLine($"{certos} de {caso} casos certos.");
return certos == caso ? 0 : 1;

void Conferir(string nome, bool certo)
{
    caso++;
    if (certo) certos++;
    Console.WriteLine($"{(certo ? "ok   " : "FALTA")} {caso,2}. {nome}");
}

async Task<Resposta> Pedir(string verbo, string endereco, object? dados = null)
{
    using var pedido = new HttpRequestMessage(new HttpMethod(verbo), endereco);
    if (dados is not null) pedido.Content = JsonContent.Create(dados);
    using var resposta = await http.SendAsync(pedido);
    JsonNode? corpo = null;
    try { corpo = JsonNode.Parse(await resposta.Content.ReadAsStringAsync()); }
    catch (System.Text.Json.JsonException) { }   // resposta sem JSON
    return new((int)resposta.StatusCode, resposta.Headers.Location?.ToString(), corpo);
}

static object Ficha(string codigo, string nome, decimal preco, int estoque, int estoqueMinimo) => new { codigo, nome, preco, estoque, estoqueMinimo };
static string? Texto(Resposta r, string campo) => (string?)(r.Corpo as JsonObject)?[campo];
static decimal? Numero(Resposta r, string campo) => (decimal?)(r.Corpo as JsonObject)?[campo];
static int Total(Resposta r) => (int?)(r.Corpo as JsonObject)?["total"] ?? -1;

record Resposta(int Codigo, string? Endereco, JsonNode? Corpo);

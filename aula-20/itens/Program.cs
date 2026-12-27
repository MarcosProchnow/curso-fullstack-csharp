using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

List<string> servicos = new List<string>();
servicos.Add("Troca de óleo");
servicos.Add("Revisão dos freios");
servicos.Add("Alinhamento");
Console.WriteLine($"Itens: {servicos.Count}");

foreach (string servico in servicos)
{
    Console.WriteLine($"- {servico}");
}

Console.WriteLine($"Primeiro: {servicos[0]}");
Console.WriteLine($"Último: {servicos[servicos.Count - 1]}");

bool removeu = servicos.Remove("Revisão dos freios");
Console.WriteLine($"Removeu os freios? {removeu}");
removeu = servicos.Remove("Lavagem");
Console.WriteLine($"Removeu a lavagem? {removeu}");
Console.WriteLine($"Itens: {servicos.Count}");

List<decimal> precos = [120.00m, 150.00m, 38.50m];
decimal total = 0;
foreach (decimal preco in precos)
{
    total += preco;
}
Console.WriteLine($"Total: {total:C}");

if (servicos.Contains("Troca de óleo"))
{
    Console.WriteLine("Lembrar de trocar o filtro também.");
}

servicos.Add("Balanceamento");
servicos.Sort();
foreach (string servico in servicos)
{
    Console.WriteLine($"- {servico}");
}

List<string> pecas = [];
if (pecas.Count == 0)
{
    Console.WriteLine("Nenhuma peça na lista.");
}
else
{
    Console.WriteLine($"Última peça: {pecas[pecas.Count - 1]}");
}

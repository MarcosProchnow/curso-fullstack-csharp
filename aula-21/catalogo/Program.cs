using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Dictionary<string, decimal> precos = new Dictionary<string, decimal>();
precos["OLEO-5W30"] = 45.90m;
precos["FILTRO-01"] = 38.50m;
precos["PAST-D01"] = 165.00m;

Console.Write("Código da peça: ");
string codigo = (Console.ReadLine() ?? "").Trim().ToUpper();
if (precos.TryGetValue(codigo, out decimal preco))
{
    Console.WriteLine($"Preço: {preco:C}");
}
else
{
    Console.WriteLine($"O código '{codigo}' não está no catálogo.");
}

precos["FILTRO-01"] = 42.00m;
Console.WriteLine($"Peças no catálogo: {precos.Count}");
Console.WriteLine($"Filtro: {precos["FILTRO-01"]:C}");

string novo = "PAST-T01";
if (precos.ContainsKey(novo))
{
    Console.WriteLine($"O código {novo} já existe.");
}
else
{
    precos.Add(novo, 98.00m);
}

foreach (string chave in precos.Keys)
{
    Console.WriteLine($"{chave,-12}{precos[chave],12:C}");
}

List<string> saidas = ["FILTRO-01", "OLEO-5W30", "FILTRO-01"];
Dictionary<string, int> vendas = new Dictionary<string, int>();
foreach (string peca in saidas)
{
    if (vendas.ContainsKey(peca))
    {
        vendas[peca] += 1;
    }
    else
    {
        vendas[peca] = 1;
    }
}
Console.WriteLine($"Filtros vendidos: {vendas["FILTRO-01"]}");

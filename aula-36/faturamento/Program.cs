using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

List<Ordem> ordens =
[
    new Ordem(1, "Ana Exemplo", new DateOnly(2026, 3, 10), 342.10m),
    new Ordem(2, "José Modelo", new DateOnly(2027, 1, 12), 610.00m),
    new Ordem(3, "Clara Teste", new DateOnly(2027, 1, 31), 150.00m),
    new Ordem(4, "José Modelo", new DateOnly(2027, 3, 4), 165.90m),
    new Ordem(5, "Ana Exemplo", new DateOnly(2027, 3, 10), 280.00m)
];

Console.WriteLine($"Total: {ordens.Sum(o => o.Total):C}");
Console.WriteLine($"Média: {ordens.Average(o => o.Total):C}");
Console.WriteLine($"Maior: {ordens.Max(o => o.Total):C}");

List<Ordem> fevereiro = ordens.Where(o => o.ConcluidaEm.Month == 2).ToList();
Console.WriteLine($"Fevereiro: {fevereiro.Sum(o => o.Total):C}");
Console.WriteLine(fevereiro.Count == 0 ? "Fevereiro sem ordens." : $"Média de fevereiro: {fevereiro.Average(o => o.Total):C}");

var meses = ordens
    .GroupBy(o => new DateOnly(o.ConcluidaEm.Year, o.ConcluidaEm.Month, 1))
    .OrderByDescending(g => g.Key);
foreach (var grupo in meses)
{
    Console.WriteLine($"{grupo.Key:MM/yyyy}  ordens: {grupo.Count()}  {grupo.Sum(o => o.Total):C}");
}

var clientes = ordens
    .GroupBy(o => o.Cliente)
    .OrderByDescending(g => g.Count())
    .ThenBy(g => g.Key);
foreach (var grupo in clientes)
{
    Console.WriteLine($"{grupo.Key,-16}visitas: {grupo.Count()}, a última em {grupo.Max(o => o.ConcluidaEm):dd/MM/yyyy}");
}

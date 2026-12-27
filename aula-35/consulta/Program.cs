using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

List<Ordem> ordens =
[
    new Ordem(1, "Ana Exemplo", new DateOnly(2027, 3, 8), EstadoOrdem.Concluida, 280.00m),
    new Ordem(2, "José Modelo", new DateOnly(2027, 3, 12), EstadoOrdem.Aberta, 655.90m),
    new Ordem(3, "Clara Teste", new DateOnly(2027, 3, 11), EstadoOrdem.Aprovada, 158.50m),
    new Ordem(4, "Bruno Fictício", new DateOnly(2027, 3, 9), EstadoOrdem.Aberta, 150.00m),
    new Ordem(5, "Carla Amostra", new DateOnly(2027, 3, 9), EstadoOrdem.Aberta, 342.10m)
];

List<Ordem> abertas = ordens
    .Where(o => o.Estado == EstadoOrdem.Aberta)
    .OrderBy(o => o.Abertura)
    .ThenByDescending(o => o.Total)
    .ToList();
Mostrar(abertas);

List<string> nomes = abertas.Select(o => o.Cliente).ToList();
Console.WriteLine($"Ligar para: {string.Join(", ", nomes)}");
Console.WriteLine($"Canceladas: {ordens.Count(o => o.Estado == EstadoOrdem.Cancelada)}");
Console.WriteLine($"Alguma acima de mil? {ordens.Any(o => o.Total > 1000)}");
Ordem? mil = ordens.FirstOrDefault(o => o.Total > 1000);
Console.WriteLine(mil?.Cliente ?? "Nenhuma ordem acima de mil.");
IEnumerable<Ordem> consulta = ordens.Where(o => o.Estado == EstadoOrdem.Aberta);
ordens.Add(new Ordem(6, "Ana Exemplo", new DateOnly(2027, 3, 15), EstadoOrdem.Aberta, 120.00m));
Console.WriteLine($"Na consulta: {consulta.Count()}. Na lista: {abertas.Count}.");
void Mostrar(List<Ordem> lista)
{
    foreach (Ordem ordem in lista)
    {
        Console.WriteLine($"{ordem.Numero}  {ordem.Abertura:dd/MM}  {ordem.Cliente,-16}{ordem.Total,12:C}");
    }
}

using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Ordem ordem = new Ordem();
ordem.Incluir(120.00m);
ordem.Incluir(222.10m);
ordem.Concluir();
try
{
    ordem.Incluir(50.00m);
}
catch (InvalidOperationException erro)
{
    Console.WriteLine($"Recusado: {erro.Message}");
}
Console.WriteLine($"Total: {ordem.Total:C}, concluída: {ordem.Concluida}");

Console.WriteLine($"Itens: {ordem.Quantidade}, total: {ordem.Total:C}");

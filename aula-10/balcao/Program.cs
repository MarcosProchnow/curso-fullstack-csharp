using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Console.Write("Nome do cliente: ");
string cliente = Console.ReadLine() ?? "";
Console.Write("Litros de óleo: ");
decimal litros = decimal.Parse(Console.ReadLine() ?? "");
Console.Write("Preço do litro (ex.: 45,90): ");
decimal preco = decimal.Parse(Console.ReadLine() ?? "");

decimal total = litros * preco;
Console.WriteLine($"{cliente}, o total é {total:C}.");

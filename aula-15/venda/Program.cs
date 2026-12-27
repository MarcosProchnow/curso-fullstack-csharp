using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Console.Write("Litros de óleo: ");
string texto = Console.ReadLine() ?? "";
int litros;

while (!int.TryParse(texto, out litros) || litros <= 0)
{
    Console.WriteLine("Digite um número inteiro, maior que zero.");
    Console.Write("Litros de óleo: ");
    texto = Console.ReadLine() ?? "";
}

Console.WriteLine($"Litros: {litros}");

Console.Write("Preço do litro (ex.: 45,90): ");
texto = Console.ReadLine() ?? "";
decimal preco;

while (!decimal.TryParse(texto, out preco)
    || texto.Contains('.')
    || preco <= 0)
{
    Console.WriteLine("Digite o valor com vírgula, sem ponto.");
    Console.Write("Preço do litro (ex.: 45,90): ");
    texto = Console.ReadLine() ?? "";
}

Console.WriteLine($"Total: {litros * preco:C}");

string resposta = "";
while (resposta != "s" && resposta != "n")
{
    Console.Write("Mostrar o recibo (s/n)? ");
    resposta = (Console.ReadLine() ?? "").Trim().ToLower();
}

if (resposta == "s")
{
    Console.WriteLine($"Recibo: {litros} L de óleo, {litros * preco:C}");
}

using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Console.Write("Soma dos itens (ex.: 499,99): ");
decimal soma = decimal.Parse(Console.ReadLine() ?? "");

decimal percentual = 0;
if (soma >= 1000)
{
    percentual = 0.10m;
}
else if (soma >= 500)
{
    percentual = 0.05m;
}

decimal desconto = Math.Round(
    soma * percentual, 2, MidpointRounding.AwayFromZero);
Console.WriteLine($"Desconto: {desconto:C}");
Console.WriteLine($"Total: {soma - desconto:C}");

Console.Write("Já é cliente (s/n)? ");
string resposta = Console.ReadLine() ?? "";
if (resposta == "s")
{
    Console.WriteLine("Que bom ter você de volta!");
}

bool jaCliente = resposta == "s" || resposta == "S";

if (jaCliente && soma >= 1000)
{
    Console.WriteLine("Ganhou uma lavagem de cortesia.");
}
else
{
    Console.WriteLine("Sem cortesia desta vez.");
}

using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Console.WriteLine("Óleo 5W30");
for (int litros = 1; litros <= 5; litros++)
{
    Console.WriteLine($"{litros} L {litros * 45.90m,12:C}");
}

Console.WriteLine();
decimal maior = 0;
int melhorDia = 0;
decimal total = 0;
for (int dia = 1; dia <= 5; dia++)
{
    Console.Write($"Faturamento do dia {dia}: ");
    decimal valor;
    while (!decimal.TryParse(Console.ReadLine() ?? "", out valor)
        || valor < 0)
    {
        Console.Write($"Valor inválido. Dia {dia}: ");
    }
    total += valor;
    if (valor > maior)
    {
        maior = valor;
        melhorDia = dia;
    }
}
Console.WriteLine($"Total da semana: {total:C}");
Console.WriteLine($"Média por dia: {total / 5:C}");
Console.WriteLine($"Melhor dia: {melhorDia}, com {maior:C}");

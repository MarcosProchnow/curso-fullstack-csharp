// Exercício 02: Tabela de parcelas
using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Console.Write("Total da compra (ex.: 342,10): ");
string texto = Console.ReadLine() ?? "";
decimal total;
while (!decimal.TryParse(texto, out total)
    || texto.Contains('.')
    || total < 10)
{
    Console.WriteLine("Digite o valor com vírgula, sem ponto. O mínimo é R$ 10,00.");
    Console.Write("Total da compra (ex.: 342,10): ");
    texto = Console.ReadLine() ?? "";
}
Console.WriteLine($"Total da compra: {total:C}");

// 1. Leia o número de parcelas, de 1 a 12. Repita até a resposta servir.

// 2. Leia a data da primeira parcela. Repita até a data existir.

// 3. Calcule o valor das parcelas iguais, arredondado para duas casas.

// 4. Mostre o número, a data e o valor de cada parcela.
//    A última recebe o que falta para completar o total.

// 5. Mostre a soma das parcelas, acumulada a cada volta.

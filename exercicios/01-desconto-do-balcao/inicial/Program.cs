// Exercício 01: Desconto do balcão
using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Console.Write("Valor das peças (ex.: 222,10): ");
decimal pecas = decimal.Parse(Console.ReadLine() ?? "");
Console.Write("Valor da mão de obra (ex.: 120,00): ");
decimal maoDeObra = decimal.Parse(Console.ReadLine() ?? "");

// 1. Mostre o menu de pagamento (1 - Pix, 2 - Cartão, 3 - Dinheiro) e leia a opção.

decimal soma = pecas + maoDeObra;
Console.WriteLine();
Console.WriteLine($"Soma: {soma:C}");

// 2. Descubra o percentual de desconto pela faixa da soma.

// 3. Calcule o desconto, arredonde e mostre o desconto e o total.

// 4. Mostre a forma de pagamento, ou avise que a opção não existe.

// 5. Mostre quanto falta para a próxima faixa, se houver uma.

using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

List<Ordem> ordens = Dados.Carregar();
Console.WriteLine($"Ordens carregadas: {ordens.Count}");

// 1. Separe as ordens concluídas em uma lista e mostre a quantidade: são 5.

// 2. Mostre janeiro, fevereiro e março de 2027, com a quantidade e o faturamento de cada mês.

// 3. Mostre quem mais gastou no período. Faça um método, porque você vai usar de novo.

// 4. Pergunte o mês, de 1 a 12, e mostre a quantidade, o faturamento, a média e quem mais gastou.

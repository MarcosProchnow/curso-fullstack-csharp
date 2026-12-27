using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Item a = new Item("Óleo 5W30", 4, 45.90m);
Item b = new Item("Óleo 5W30", 4, 45.90m);
Console.WriteLine($"São iguais? {a == b}");
Console.WriteLine(a);

Item promocao = a with { Preco = 39.90m };
Console.WriteLine(a);
Console.WriteLine(promocao);

Console.WriteLine($"Total do óleo: {a.Total:C}");

List<Item> itens = [a, new Item("Filtro de óleo", 1, 38.50m)];
Item procurado = new Item("Filtro de óleo", 1, 38.50m);
Console.WriteLine($"Já está na lista? {itens.Contains(procurado)}");

Item estranho = new Item("", -3, 0);
Console.WriteLine(estranho);

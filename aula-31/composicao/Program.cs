using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Veiculo uno = new Veiculo("ABC1D23", "Uno", "Ana Exemplo");
Item filtro = new Item("Filtro de óleo", 1, 38.50m);

Ordem ordem = new Ordem(uno);
ordem.Incluir(new Item("Troca de óleo", 1, 120.00m));
ordem.Incluir(new Item("Óleo 5W30", 4, 45.90m));
ordem.Incluir(filtro);
Console.WriteLine($"{ordem.Veiculo.Modelo} de {ordem.Veiculo.Dono}: {ordem.Subtotal:C}");

bool removeu = ordem.Remover(filtro);
Console.WriteLine($"Removeu? {removeu}. Subtotal: {ordem.Subtotal:C}");

ordem.Incluir(filtro);
ordem.Incluir(new Item("Revisão dos freios", 1, 280.00m));
foreach (Item item in ordem.Itens)
{
    Console.WriteLine($"{item.Quantidade} x {item.Descricao,-20}{item.Total,12:C}");
}
Console.WriteLine($"Desconto: {ordem.Desconto:C}");
Console.WriteLine($"Total: {ordem.Total:C}");

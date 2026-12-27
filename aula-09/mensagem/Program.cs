using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

string cliente = "Ana Exemplo";
decimal total = 342.10m;

Console.WriteLine($"Olá, {cliente}! Total: {total:C}");

string placa = "abc1d23";
placa = placa.Trim().ToUpper();
Console.WriteLine($"Veículo: {placa}");

int quilometragem = 84500;
Console.WriteLine($"Km: {quilometragem:N0}, próxima troca: {quilometragem + 10000:N0}");

Console.WriteLine("Enviar \"carro pronto\"\npara o cliente.");

string servico = "Troca de óleo";
string oleo = "Óleo 5W30, 4 litros";
string filtro = "Filtro de óleo";

Console.WriteLine();
Console.WriteLine($"{servico,-22}{120.00m,12:C}");
Console.WriteLine($"{oleo,-22}{183.60m,12:C}");
Console.WriteLine($"{filtro,-22}{38.50m,12:C}");
Console.WriteLine($"{"Total",-22}{total,12:C}");

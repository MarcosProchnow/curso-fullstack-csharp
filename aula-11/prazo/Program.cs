using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Console.Write("Data de entrada (ex.: 10/03/2027): ");
DateOnly entrada = DateOnly.Parse(Console.ReadLine() ?? "");
DateOnly entrega = entrada.AddDays(5);
Console.WriteLine($"Entrega: {entrega:dddd, dd/MM/yyyy}");

DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
int dias = entrega.DayNumber - hoje.DayNumber;
Console.WriteLine($"Hoje é {hoje:dd/MM/yyyy}. Dias até a entrega: {dias}");

DateOnly garantia = entrega.AddDays(90);
DateOnly tresMeses = entrega.AddMonths(3);
Console.WriteLine($"90 dias: {garantia:dd/MM/yyyy}");
Console.WriteLine($"3 meses: {tresMeses:dd/MM/yyyy}");

Console.WriteLine($"Vale até {garantia:MMMM} de {garantia.Year}.");

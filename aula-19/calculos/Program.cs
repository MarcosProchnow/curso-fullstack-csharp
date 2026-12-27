using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

MostrarLinha("Troca de óleo", 120.00m);
MostrarLinha("Revisão dos freios", 280.00m);

decimal soma = 500.10m;
decimal desconto = CalcularDesconto(soma);
MostrarLinha("Desconto", desconto);
MostrarLinha("Total", soma - desconto);

Console.WriteLine();
MostrarLinha("Desconto de 499,99", CalcularDesconto(499.99m));
MostrarLinha("Desconto de 500,00", CalcularDesconto(500.00m));
MostrarLinha("Desconto de 999,99", CalcularDesconto(999.99m));
MostrarLinha("Desconto de 1.000,00", CalcularDesconto(1000.00m));

if (TemDesconto(342.10m))
{
    Console.WriteLine("Já tem desconto.");
}
else
{
    Console.WriteLine("Ainda sem desconto.");
}

void MostrarLinha(string nome, decimal valor)
{
    Console.WriteLine($"{nome,-24}{valor,12:C}");
}

decimal CalcularDesconto(decimal valor)
{
    if (valor >= 1000)
    {
        return Arredondar(valor * 0.10m);
    }
    if (valor >= 500)
    {
        return Arredondar(valor * 0.05m);
    }
    return 0;
}

decimal Arredondar(decimal valor)
{
    return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}

bool TemDesconto(decimal valor)
{
    return CalcularDesconto(valor) > 0;
}

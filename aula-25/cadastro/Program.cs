Veiculo uno = new Veiculo("ABC1D23", "Uno", 2014);
Console.WriteLine($"{uno.Modelo} {uno.Ano}, placa {uno.Placa}");

Console.Write("Placa do Gol: ");
string placa = Console.ReadLine() ?? "";
try
{
    Veiculo gol = new Veiculo(placa, "Gol", 2010);
    Console.WriteLine($"{gol.Modelo} cadastrado, placa {gol.Placa}");
}
catch (ArgumentException erro)
{
    Console.WriteLine($"Não cadastrei. {erro.Message}");
}

uno.Placa = "";
Console.WriteLine($"Uno, placa '{uno.Placa}'");

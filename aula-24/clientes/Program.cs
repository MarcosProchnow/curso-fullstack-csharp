Cliente ana = new Cliente();
ana.Nome = "Ana Exemplo";
ana.Telefone = "11900000001";
Console.WriteLine($"{ana.Nome}: {ana.Telefone}");

Cliente jose = new Cliente();
jose.Nome = "José Modelo";
jose.Telefone = "11900000002";
Console.WriteLine($"{jose.Nome}: {jose.Telefone}");

Cliente contato = new Cliente();
contato.Nome = ana.Nome;
contato.Telefone = "1130000009";
Console.WriteLine($"Telefone da Ana: {ana.Telefone}");

Veiculo uno = new Veiculo();
uno.Placa = "ABC1D23";
uno.Modelo = "Uno";
uno.Ano = 2014;
uno.Dono = ana;
Console.WriteLine(uno.Descrever());

ana.Telefone = "11911112222";
Console.WriteLine($"Avisar o dono: {uno.Dono.Telefone}");

Veiculo gol = new Veiculo();
gol.Placa = "DEF4567";
gol.Modelo = "Gol";
gol.Ano = 2010;
gol.Dono = jose;

List<Veiculo> patio = [uno, gol];
foreach (Veiculo veiculo in patio)
{
    Console.WriteLine(veiculo.Descrever());
}

Console.WriteLine(uno);

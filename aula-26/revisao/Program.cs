Veiculo uno = new Veiculo("ABC1D23", "prata");
uno.Cor = "azul";
uno.Quilometragem = 84500;
uno.Quilometragem = 85120;
Console.WriteLine($"Placa '{uno.Placa}', cor {uno.Cor}, {uno.Quilometragem} km");

Console.WriteLine($"Próxima revisão: {uno.ProximaRevisao} km");

uno.RegistrarVisita(91300);
Console.WriteLine($"Visitas: {uno.Visitas}, {uno.Quilometragem} km");

// Ficha de entrada do veículo
string cliente = "Ana Exemplo";
string placa = "ABC1D23";
int ano = 2014;
int quilometragem = 84500;
double litros = 3.5;
bool naGarantia = true;

Console.Write("Cliente: ");
Console.WriteLine(cliente);
Console.Write("Placa: ");
Console.WriteLine(placa);
Console.Write("Ano: ");
Console.WriteLine(ano);
Console.Write("Quilometragem: ");
Console.WriteLine(quilometragem);
Console.Write("Litros de óleo: ");
Console.WriteLine(litros);
Console.Write("Na garantia: ");
Console.WriteLine(naGarantia);

// o carro voltou depois de uma viagem
quilometragem = 85000;
Console.Write("Nova quilometragem: ");
Console.WriteLine(quilometragem);

int proximaTroca = quilometragem + 10000;
Console.Write("Próxima troca de óleo: ");
Console.WriteLine(proximaTroca);

string telefone = "11900000001";
Console.WriteLine(telefone);

var cor = "prata";
Console.Write("Cor: ");
Console.WriteLine(cor);

int quilometros = 500;
double combustivel = 40;
double media = quilometros / combustivel;
Console.Write("Quilômetros por litro: ");
Console.WriteLine(media);

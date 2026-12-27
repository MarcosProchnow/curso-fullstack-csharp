using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Console.WriteLine("1 - Troca de óleo");
Console.WriteLine("2 - Revisão dos freios");
Console.WriteLine("3 - Alinhamento e balanceamento");
Console.WriteLine("0 - Sair");
Console.Write("Opção: ");
string opcao = (Console.ReadLine() ?? "").Trim().ToLower();

string servico = "";
decimal preco = 0;

switch (opcao)
{
    case "1":
        servico = "Troca de óleo";
        preco = 120.00m;
        break;
    case "2":
        servico = "Revisão dos freios";
        preco = 280.00m;
        break;
    case "3":
        servico = "Alinhamento e balanceamento";
        preco = 150.00m;
        break;
    case "0":
    case "sair":
        Console.WriteLine("Até logo!");
        break;
    default:
        Console.WriteLine($"A opção '{opcao}' não existe.");
        break;
}

string prazo = opcao switch
{
    "1" => "1 hora",
    "2" => "1 dia",
    "3" => "2 horas",
    _ => "a combinar"
};

if (servico != "")
{
    Console.WriteLine($"{servico}: {preco:C}, prazo: {prazo}");
}

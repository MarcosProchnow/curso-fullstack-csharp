string opcao = "";
while (opcao != "0")
{
    MostrarMenu();
    opcao = (Console.ReadLine() ?? "").Trim();

    switch (opcao)
    {
        case "1":
            MostrarServicos();
            EsperarEnter();
            break;
        case "2":
            MostrarHorario();
            EsperarEnter();
            break;
        case "0":
            Console.WriteLine("Até logo!");
            break;
        default:
            Console.WriteLine($"A opção '{opcao}' não existe.");
            break;
    }
}

void MostrarCabecalho()
{
    Console.WriteLine("==========================");
    Console.WriteLine("  Oficina Modelo e Filhos");
    Console.WriteLine("==========================");
}

void MostrarMenu()
{
    MostrarCabecalho();
    Console.WriteLine("1 - Serviços");
    Console.WriteLine("2 - Horário");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");
}

void MostrarServicos()
{
    Console.WriteLine("Troca de óleo: R$ 120,00");
    Console.WriteLine("Revisão dos freios: R$ 280,00");
}

void MostrarHorario()
{
    Console.WriteLine("Segunda a sexta, 8h às 18h");
}

void EsperarEnter()
{
    Console.Write("Aperte Enter para voltar ao menu.");
    Console.ReadLine();
}

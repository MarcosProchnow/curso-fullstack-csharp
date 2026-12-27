// Exercício 03: Orçamento no terminal
using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

// o catálogo: a mesma chave liga o nome e o preço
Dictionary<string, string> nomes = new Dictionary<string, string>();
Dictionary<string, decimal> precos = new Dictionary<string, decimal>();
nomes["SRV-OLEO"] = "Troca de óleo";
precos["SRV-OLEO"] = 120.00m;
nomes["SRV-FREIO"] = "Revisão dos freios";
precos["SRV-FREIO"] = 280.00m;
nomes["SRV-ALINHA"] = "Alinhamento e balanceamento";
precos["SRV-ALINHA"] = 150.00m;
nomes["OLEO-5W30"] = "Óleo 5W30, 1 litro";
precos["OLEO-5W30"] = 45.90m;
nomes["FILTRO-01"] = "Filtro de óleo";
precos["FILTRO-01"] = 38.50m;
nomes["PAST-D01"] = "Pastilha de freio dianteira";
precos["PAST-D01"] = 165.00m;

// o orçamento: código e quantidade
Dictionary<string, int> orcamento = new Dictionary<string, int>();

string opcao = "";
while (opcao != "0")
{
    MostrarMenu();
    opcao = (Console.ReadLine() ?? "").Trim();

    switch (opcao)
    {
        case "1":
            AdicionarItem();
            break;
        case "2":
            RemoverItem();
            break;
        case "3":
            MostrarOrcamento();
            break;
        case "0":
            Console.WriteLine("Até logo!");
            break;
        default:
            Console.WriteLine($"A opção '{opcao}' não existe.");
            break;
    }
}

void MostrarMenu()
{
    Console.WriteLine();
    Console.WriteLine("1 - Adicionar item");
    Console.WriteLine("2 - Remover item");
    Console.WriteLine("3 - Mostrar orçamento");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");
}

// Os métodos abaixo enxergam nomes, precos e orcamento,
// porque eles foram criados no programa principal.

void AdicionarItem()
{
    // 1. Leia o código, aceitando minúsculas.
    // 2. Se ele não estiver no catálogo, avise e termine o método.
    // 3. Leia a quantidade, de 1 a 99. Repita até a resposta servir.
    // 4. Se o item já estiver no orçamento, some. Senão, inclua.
    Console.WriteLine("Falta fazer: adicionar item.");
}

void RemoverItem()
{
    // 5. Leia o código e remova. Se ele não estiver no orçamento, avise.
    Console.WriteLine("Falta fazer: remover item.");
}

void MostrarOrcamento()
{
    // 6. Se estiver vazio, avise. Senão, mostre cada item com
    //    nome, quantidade e valor (quantidade vezes preço).
    // 7. Mostre o subtotal, o desconto e o total.
    Console.WriteLine("Falta fazer: mostrar o orçamento.");
}

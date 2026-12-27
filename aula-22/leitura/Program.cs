using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

string arquivo = "precos.txt";
decimal total = 0;
try
{
    foreach (string linha in File.ReadAllLines(arquivo))
    {
        decimal valor = decimal.Parse(linha);
        if (valor < 0)
        {
            throw new FormatException($"'{linha}' é negativo.");
        }
        total += valor;
    }
    Console.WriteLine($"Total: {total:C}");
}
catch (FileNotFoundException)
{
    Console.WriteLine($"Não encontrei o arquivo {arquivo}.");
    Console.WriteLine("Confira o nome e a pasta.");
}
catch (FormatException erro)
{
    Console.WriteLine($"O arquivo {arquivo} tem um valor inválido.");
    Console.WriteLine($"Detalhe: {erro.Message}");
}

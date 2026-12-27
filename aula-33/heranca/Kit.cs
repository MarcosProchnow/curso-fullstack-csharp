public class Kit
{
    List<Produto> partes;
    public string Nome { get; }

    public Kit(string nome, List<Produto> produtos)
    {
        Nome = nome;
        partes = new List<Produto>(produtos);
    }

    public decimal Preco()
    {
        decimal soma = 0;
        foreach (Produto parte in partes)
        {
            soma += parte.Preco;
        }
        return soma;
    }
}

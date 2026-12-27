public class Produto
{
    public string Descricao { get; }
    public decimal Preco { get; }

    public Produto(string descricao, decimal preco)
    {
        Descricao = descricao;
        Preco = preco;
    }

    public virtual string Detalhar()
    {
        return $"{Descricao}: {Preco:C}";
    }
}

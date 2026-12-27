public class Servico : Produto
{
    public int Minutos { get; }

    public Servico(string descricao, int minutos, decimal preco) : base(descricao, preco)
    {
        Minutos = minutos;
    }

    public override string Detalhar()
    {
        return $"{Descricao} ({Minutos} min): {Preco:C}";
    }
}

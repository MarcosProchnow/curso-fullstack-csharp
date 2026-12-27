public class Peca : Produto
{
    public string Codigo { get; }

    public Peca(string codigo, string descricao, decimal preco) : base(descricao, preco)
    {
        Codigo = codigo;
    }

    public override string Detalhar()
    {
        return $"[{Codigo}] {Descricao}: {Preco:C}";
    }
}

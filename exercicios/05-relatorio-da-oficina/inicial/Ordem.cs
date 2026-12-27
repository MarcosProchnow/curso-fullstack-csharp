public enum EstadoOrdem
{
    Aberta,
    Aprovada,
    Concluida,
    Cancelada
}

public record Item(string Descricao, int Quantidade, decimal Preco)
{
    public decimal Total => Quantidade * Preco;
}

public record Ordem(int Numero, string Cliente, EstadoOrdem Estado, DateOnly AbertaEm, DateOnly? ConcluidaEm, List<Item> Itens)
{
    public decimal Total => Itens.Sum(i => i.Total);
}

public record Item(string Descricao, int Quantidade, decimal Preco)
{
    public decimal Total => Quantidade * Preco;
}

public record Veiculo(string Placa, string Modelo, string Dono);

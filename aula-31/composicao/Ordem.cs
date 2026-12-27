public class Ordem
{
    List<Item> itens = [];
    public IReadOnlyList<Item> Itens => itens;
    public Veiculo Veiculo { get; }
    public decimal Subtotal => SomarItens();
    public decimal Desconto => CalcularDesconto(Subtotal);
    public decimal Total => Subtotal - Desconto;

    public Ordem(Veiculo veiculo)
    {
        Veiculo = veiculo;
    }

    public void Incluir(Item item)
    {
        if (item.Quantidade < 1)
        {
            throw new ArgumentException("A quantidade precisa ser 1 ou mais.");
        }
        itens.Add(item);
    }

    decimal SomarItens()
    {
        decimal soma = 0;
        foreach (Item item in itens)
        {
            soma += item.Total;
        }
        return soma;
    }

    decimal CalcularDesconto(decimal valor)
    {
        decimal percentual = 0;
        if (valor >= 1000)
        {
            percentual = 0.10m;
        }
        else if (valor >= 500)
        {
            percentual = 0.05m;
        }
        return Math.Round(valor * percentual, 2, MidpointRounding.AwayFromZero);
    }

    public bool Remover(Item item)
    {
        return itens.Remove(item);
    }
}

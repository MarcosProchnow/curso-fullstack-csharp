public class Ordem
{
    public decimal Total { get; private set; }
    public bool Concluida { get; private set; }
    List<decimal> valores = [];
    public int Quantidade => valores.Count;

    public void Incluir(decimal valor)
    {
        ExigirAberta();
        if (valor <= 0)
        {
            throw new ArgumentException("O valor precisa ser maior que zero.");
        }
        Total += valor;
        valores.Add(valor);
    }

    public void Concluir()
    {
        ExigirAberta();
        if (Total == 0)
        {
            throw new InvalidOperationException("Inclua um valor antes de concluir.");
        }
        Concluida = true;
    }

    void ExigirAberta()
    {
        if (Concluida)
        {
            throw new InvalidOperationException("A ordem já foi concluída e não muda mais.");
        }
    }
}

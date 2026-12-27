public class Ordem
{
    List<Item> itens = [];
    public EstadoOrdem Estado { get; private set; }
    public string? MotivoCancelamento { get; private set; }
    public IReadOnlyList<Item> Itens => itens;

    // só com a ordem aberta
    public void Incluir(Item item)
    {
        itens.Add(item);
    }

    // só a partir de aberta, e com pelo menos um item
    public void Aprovar()
    {
        Estado = EstadoOrdem.Aprovada;
    }

    // só a partir de aprovada
    public void Concluir()
    {
        Estado = EstadoOrdem.Concluida;
    }

    // a partir de aberta ou de aprovada, e com um motivo escrito
    public void Cancelar(string motivo)
    {
        MotivoCancelamento = motivo;
        Estado = EstadoOrdem.Cancelada;
    }
}

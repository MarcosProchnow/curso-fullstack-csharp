public class Ordem
{
    public EstadoOrdem Estado { get; private set; }

    public void Aprovar()
    {
        Exigir(EstadoOrdem.Aberta);
        Estado = EstadoOrdem.Aprovada;
    }

    public void Concluir()
    {
        Exigir(EstadoOrdem.Aprovada);
        Estado = EstadoOrdem.Concluida;
    }

    void Exigir(EstadoOrdem esperado)
    {
        if (Estado != esperado)
        {
            throw new InvalidOperationException($"A ordem está {Estado}. Para isto, ela precisa estar {esperado}.");
        }
    }
}

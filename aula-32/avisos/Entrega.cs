public class Entrega
{
    IAviso canal;

    public Entrega(IAviso aviso)
    {
        canal = aviso;
    }

    public void Avisar(string cliente, string telefone)
    {
        canal.Enviar(telefone, $"Olá, {cliente}. O seu veículo está pronto.");
    }
}

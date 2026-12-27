public class AvisoDeTeste : IAviso
{
    public List<string> Enviados { get; } = [];

    public void Enviar(string telefone, string mensagem)
    {
        Enviados.Add(mensagem);
    }
}

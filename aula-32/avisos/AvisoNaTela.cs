public class AvisoNaTela : IAviso
{
    public void Enviar(string telefone, string mensagem)
    {
        Console.WriteLine($"[tela] {telefone}: {mensagem}");
    }
}

public class AvisoEmArquivo : IAviso
{
    public void Enviar(string telefone, string mensagem)
    {
        File.AppendAllText("avisos.txt", $"{telefone}: {mensagem}\n");
    }
}

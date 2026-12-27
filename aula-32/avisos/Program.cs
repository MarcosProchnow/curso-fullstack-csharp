Entrega entrega = new Entrega(new AvisoEmArquivo());
entrega.Avisar("Ana Exemplo", "11900000001");

AvisoDeTeste teste = new AvisoDeTeste();
Entrega ensaio = new Entrega(teste);
ensaio.Avisar("José Modelo", "11900000002");
Console.WriteLine($"Avisos: {teste.Enviados.Count}");
Console.WriteLine($"Cita o cliente? {teste.Enviados[0].Contains("José Modelo")}");

List<IAviso> canais = [new AvisoNaTela(), new AvisoEmArquivo(), teste];
foreach (IAviso canal in canais)
{
    canal.Enviar("11900000005", "A oficina fecha às 18h.");
}
Console.WriteLine($"Avisos de teste: {teste.Enviados.Count}");

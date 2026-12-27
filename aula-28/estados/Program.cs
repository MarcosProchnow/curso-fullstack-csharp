Ordem ordem = new Ordem();
Console.WriteLine(ordem.Estado);
ordem.Aprovar();
Console.WriteLine(ordem.Estado);
ordem.Concluir();
Console.WriteLine(ordem.Estado);

Console.WriteLine($"Estado: {Nome(ordem.Estado)}");

Console.WriteLine($"Existe o 9? {Enum.IsDefined((EstadoOrdem)9)}");
string Nome(EstadoOrdem estado)
{
    switch (estado)
    {
        case EstadoOrdem.Aberta:
            return "aberta";
        case EstadoOrdem.Aprovada:
            return "aprovada";
        case EstadoOrdem.Concluida:
            return "concluída";
        case EstadoOrdem.Cancelada:
            return "cancelada";
        default:
            throw new ArgumentException($"Estado desconhecido: {estado}");
    }
}

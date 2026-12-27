public enum EstadoOrdem
{
    Aberta,
    Aprovada,
    Concluida,
    Cancelada
}

public record Ordem(int Numero, string Cliente, DateOnly Abertura, EstadoOrdem Estado, decimal Total);

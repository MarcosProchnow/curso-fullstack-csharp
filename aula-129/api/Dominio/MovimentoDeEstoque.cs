namespace Oficina.Dominio;

public enum TipoMovimento { SaldoInicial, Entrada, Aprovacao, Cancelamento }

/// <summary>Uma linha do histórico. É criada junto com a mudança do estoque e nunca é alterada.</summary>
public class MovimentoDeEstoque
{
    public int Id { get; private set; }
    public int PecaId { get; init; }
    public Peca? Peca { get; init; }
    public TipoMovimento Tipo { get; init; }
    /// <summary>Positiva quando a peça entra, negativa quando sai.</summary>
    public int Quantidade { get; init; }
    public int SaldoDepois { get; init; }
    public int? OrdemId { get; init; }
    /// <summary>Vazio só no saldo das peças que já existiam antes do histórico.</summary>
    public int? UsuarioId { get; init; }
    public Usuario? Usuario { get; private set; }
    public DateTimeOffset Quando { get; init; }
}

namespace Oficina.Dominio;

/// <summary>Tabela à parte: a ordem e a lista de ordens nunca carregam as imagens.</summary>
public class FotoDaOrdem
{
    public const int TamanhoMaximo = 2 * 1024 * 1024, MaximoPorOrdem = 8;

    static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF];
    static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    public int Id { get; private set; }
    public int OrdemId { get; init; }
    public required string Tipo { get; init; }
    public required byte[] Conteudo { get; init; }
    public int UsuarioId { get; init; }
    public Usuario? Usuario { get; private set; }
    public DateTimeOffset EnviadaEm { get; init; }

    /// <summary>Olha os primeiros bytes. O nome e o tipo informados por quem envia não provam nada.</summary>
    public static string? TipoDe(ReadOnlySpan<byte> conteudo) =>
        conteudo.StartsWith(Jpeg) ? "image/jpeg" : conteudo.StartsWith(Png) ? "image/png" : null;
}

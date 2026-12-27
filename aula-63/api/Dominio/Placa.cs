using System.Text.RegularExpressions;

namespace Oficina.Dominio;

/// <summary>Aceita ABC1234 e ABC1D23, com ou sem hífen, e guarda sempre do mesmo jeito.</summary>
public static partial class Placa
{
    [GeneratedRegex("^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$")]
    private static partial Regex Formato();

    public static string Normalizar(string? texto) =>
        (texto ?? "").Replace("-", "").Replace(" ", "").ToUpperInvariant();

    public static bool EhValida(string? texto) => Formato().IsMatch(Normalizar(texto));
}

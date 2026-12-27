using System.ComponentModel.DataAnnotations;

namespace Oficina.Rotas;

/// <summary>Texto obrigatório. Espaços no começo e no fim não contam.</summary>
public class TextoAttribute(int minimo, int maximo) : ValidationAttribute($"Use de {minimo} a {maximo} caracteres.")
{
    public override bool IsValid(object? valor) =>
        valor is string texto && texto.Trim().Length >= minimo && texto.Trim().Length <= maximo;
}

public class TelefoneAttribute() : ValidationAttribute("Informe o telefone com DDD: 10 ou 11 números.")
{
    public override bool IsValid(object? valor) =>
        valor is string texto && SoNumeros(texto).Length is 10 or 11 && texto.All(c => char.IsAsciiDigit(c) || " ()-+".Contains(c));

    public static string SoNumeros(string texto) => new(texto.Where(char.IsAsciiDigit).ToArray());
}

public class EmailOpcionalAttribute() : ValidationAttribute("Informe um e-mail válido ou deixe em branco.")
{
    static readonly EmailAddressAttribute Email = new();

    public override bool IsValid(object? valor) =>
        string.IsNullOrWhiteSpace(valor as string) || (valor is string texto && texto.Trim().Length <= 150 && Email.IsValid(texto.Trim()));
}

public class PrecoAttribute() : ValidationAttribute("Informe um preço de 0,01 a 99.999,99, com até duas casas decimais.")
{
    public override bool IsValid(object? valor) =>
        valor is decimal preco && preco is > 0 and <= 99_999.99m && decimal.Round(preco, 2) == preco;
}

public class InteiroAttribute(int minimo, int maximo) : ValidationAttribute($"Informe um número inteiro de {minimo} a {maximo}.")
{
    public override bool IsValid(object? valor) => valor is int numero && numero >= minimo && numero <= maximo;
}

namespace Oficina.Dominio;

public static class Desconto
{
    public static decimal Calcular(decimal subtotal)
    {
        var percentual = subtotal switch
        {
            < 500m => 0m,
            < 1000m => 0.05m,
            _ => 0.10m
        };
        // meio centavo sobe: 25,005 vira 25,01
        return Math.Round(subtotal * percentual, 2, MidpointRounding.AwayFromZero);
    }
}

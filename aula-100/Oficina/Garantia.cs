namespace Oficina;

public static class Garantia
{
    // Regra: 90 dias a partir da entrega. O último dia ainda vale.
    public static bool EstaValida(DateTime entrega, DateTime retorno)
    {
        var dias = (retorno.Date - entrega.Date).Days;
        return dias <= 90;
    }
}

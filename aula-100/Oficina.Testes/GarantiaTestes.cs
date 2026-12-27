namespace Oficina.Testes;

public class GarantiaTestes
{
    static readonly DateTime Entrega = new(2027, 3, 10, 9, 0, 0);

    [Fact]
    public void Aceita_retorno_com_30_dias() =>
        Assert.True(Garantia.EstaValida(Entrega, Entrega.AddDays(30)));

    [Fact]
    public void Recusa_retorno_com_120_dias() =>
        Assert.False(Garantia.EstaValida(Entrega, Entrega.AddDays(120)));

    [Fact]
    public void Aceita_retorno_no_ultimo_dia() =>
        Assert.True(Garantia.EstaValida(Entrega, new DateTime(2027, 6, 8, 9, 0, 0)));

    [Fact]
    public void Aceita_o_ultimo_dia_ate_o_fim_da_tarde() =>
        Assert.True(Garantia.EstaValida(Entrega, new DateTime(2027, 6, 8, 17, 0, 0)));

    [Fact]
    public void Recusa_o_dia_seguinte_mesmo_cedo() =>
        Assert.False(Garantia.EstaValida(Entrega, new DateTime(2027, 6, 9, 8, 0, 0)));
}

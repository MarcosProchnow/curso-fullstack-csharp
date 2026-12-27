using Oficina.Dominio;

namespace Oficina.Testes;

/// <summary>Regras puras: rodam sem API e sem banco.</summary>
public class RegrasTestes
{
    static readonly DateTimeOffset Agora = DateTimeOffset.Parse("2027-03-10T09:00:00-03:00");

    [Theory, Trait("Regra", "R2.2")]
    [InlineData("abc-1234", true, "ABC1234")]
    [InlineData("ABC1D23", true, "ABC1D23")]
    [InlineData("abc 1d23", true, "ABC1D23")]
    [InlineData("ABCD123", false, "ABCD123")]
    [InlineData("ABC123", false, "ABC123")]
    [InlineData("", false, "")]
    public void Placa_confere_o_formato(string texto, bool valida, string normalizada)
    {
        Assert.Equal(valida, Placa.EhValida(texto));
        Assert.Equal(normalizada, Placa.Normalizar(texto));
    }

    static Ordem Em(EstadoOrdem estado)
    {
        var ordem = Ordem.Abrir(1, "Barulho", new DateOnly(2027, 3, 12), Agora);
        if (estado == EstadoOrdem.Cancelada) { ordem.Cancelar("Desistiu", Agora); return ordem; }
        if (estado == EstadoOrdem.Aberta) return ordem;
        ordem.Aprovar();
        if (estado == EstadoOrdem.Concluida) ordem.Concluir(Agora);
        return ordem;
    }

    [Theory, Trait("Regra", "R4.2"), Trait("Regra", "R4.3"), Trait("Regra", "R4.4")]
    [InlineData(EstadoOrdem.Aberta, "aprovar", true)]
    [InlineData(EstadoOrdem.Aberta, "concluir", false)]
    [InlineData(EstadoOrdem.Aberta, "cancelar", true)]
    [InlineData(EstadoOrdem.Aprovada, "aprovar", false)]
    [InlineData(EstadoOrdem.Aprovada, "concluir", true)]
    [InlineData(EstadoOrdem.Aprovada, "cancelar", true)]
    [InlineData(EstadoOrdem.Concluida, "aprovar", false)]
    [InlineData(EstadoOrdem.Concluida, "concluir", false)]
    [InlineData(EstadoOrdem.Concluida, "cancelar", false)]
    [InlineData(EstadoOrdem.Cancelada, "aprovar", false)]
    [InlineData(EstadoOrdem.Cancelada, "concluir", false)]
    [InlineData(EstadoOrdem.Cancelada, "cancelar", false)]
    public void Ordem_so_aceita_as_mudancas_da_tabela(EstadoOrdem de, string acao, bool aceita)
    {
        var ordem = Em(de);
        void Mudar()
        {
            if (acao == "aprovar") ordem.Aprovar();
            else if (acao == "concluir") ordem.Concluir(Agora);
            else ordem.Cancelar("Motivo", Agora);
        }
        if (aceita) { Mudar(); Assert.NotEqual(de, ordem.Estado); }
        else { Assert.Throws<RegraVioladaException>(Mudar); Assert.Equal(de, ordem.Estado); }
    }

}

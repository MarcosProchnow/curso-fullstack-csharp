using Oficina.Dominio;

namespace Oficina.Testes;

/// <summary>Regras puras: rodam sem API e sem banco.</summary>
public class RegrasTestes
{
    static readonly DateTimeOffset Agora = DateTimeOffset.Parse("2027-03-10T09:00:00-03:00");

    [Theory, Trait("Regra", "R5.5"), Trait("Regra", "R5.6"), Trait("Regra", "R5.7")]
    [InlineData("342.10", "0.00")]
    [InlineData("499.99", "0.00")]
    [InlineData("500.00", "25.00")]
    [InlineData("500.10", "25.01")]
    [InlineData("999.99", "50.00")]
    [InlineData("1000.00", "100.00")]
    public void Desconto_segue_a_faixa(string subtotal, string esperado)
    {
        var c = System.Globalization.CultureInfo.InvariantCulture;
        Assert.Equal(decimal.Parse(esperado, c), Desconto.Calcular(decimal.Parse(subtotal, c)));
    }

    [Theory, Trait("Regra", "R8.1")]
    [InlineData("2027-03-10", true)]
    [InlineData("2027-06-08", true)]
    [InlineData("2027-06-09", false)]
    public void Garantia_vale_ate_o_ultimo_dia(string retorno, bool valida) =>
        Assert.Equal(valida, Garantia.EstaValida(new DateOnly(2027, 3, 10), DateOnly.Parse(retorno)));

    [Fact, Trait("Regra", "R8.3")]
    public void Garantia_recusa_retorno_antes_da_entrega() =>
        Assert.Throws<DadoInvalidoException>(() => Garantia.EstaValida(new DateOnly(2027, 3, 10), new DateOnly(2027, 3, 9)));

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

    [Fact, Trait("Regra", "R10.3")]
    public void Mes_comeca_e_termina_no_horario_de_Brasilia()
    {
        var (inicio, fim) = Relogio.LimitesDoMes(2027, 1);
        Assert.Equal(DateTimeOffset.Parse("2027-01-01T03:00:00Z"), inicio);
        Assert.Equal(DateTimeOffset.Parse("2027-02-01T03:00:00Z"), fim);
    }

    static Ordem Em(EstadoOrdem estado)
    {
        var ordem = Ordem.Abrir(1, "Barulho", new DateOnly(2027, 3, 12), Agora);
        ordem.Incluir(new Servico { Id = 1, Nome = "Revisão", Preco = 100m }, 1);
        if (estado == EstadoOrdem.Cancelada) { ordem.Cancelar("Desistiu", false, Agora); return ordem; }
        if (estado == EstadoOrdem.Aberta) return ordem;
        ordem.Aprovar("Ana", MeioAprovacao.Presencial, 1, Agora);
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
            if (acao == "aprovar") ordem.Aprovar("Ana", MeioAprovacao.Presencial, 1, Agora);
            else if (acao == "concluir") ordem.Concluir(Agora);
            else ordem.Cancelar("Motivo", ehGerente: true, Agora);
        }
        if (aceita) { Mudar(); Assert.NotEqual(de, ordem.Estado); }
        else { Assert.Throws<RegraVioladaException>(Mudar); Assert.Equal(de, ordem.Estado); }
    }

    [Fact, Trait("Regra", "R4.2")]
    public void Atendente_nao_cancela_ordem_aprovada()
    {
        var ordem = Em(EstadoOrdem.Aprovada);
        Assert.Throws<AcessoNegadoException>(() => ordem.Cancelar("Motivo", ehGerente: false, Agora));
        Assert.Equal(EstadoOrdem.Aprovada, ordem.Estado);
    }

    [Theory, Trait("Regra", "R5.1")]
    [InlineData(EstadoOrdem.Aprovada)]
    [InlineData(EstadoOrdem.Concluida)]
    [InlineData(EstadoOrdem.Cancelada)]
    public void Itens_so_mudam_com_a_ordem_aberta(EstadoOrdem estado)
    {
        var ordem = Em(estado);
        Assert.Throws<RegraVioladaException>(() => ordem.Incluir(new Servico { Id = 2, Nome = "Outro", Preco = 1m }, 1));
        Assert.Throws<RegraVioladaException>(() => ordem.AlterarQuantidade(0, 2));
        Assert.Throws<RegraVioladaException>(() => ordem.Remover(0));
        Assert.Equal(100m, ordem.Total);
    }
}

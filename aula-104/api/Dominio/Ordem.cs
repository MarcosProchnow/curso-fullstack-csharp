namespace Oficina.Dominio;

public enum EstadoOrdem { Aberta, Aprovada, Concluida, Cancelada }

public class ItemOrdem
{
    public int Id { get; private set; }
    public int OrdemId { get; private set; }
    public int? ServicoId { get; init; }
    public int? PecaId { get; init; }
    public required string Descricao { get; init; }
    public decimal PrecoUnitario { get; init; }
    public int Quantidade { get; internal set; }
    public decimal Total => PrecoUnitario * Quantidade;
}

/// <summary>A ordem só muda pelos métodos daqui, e cada um confere a regra antes.</summary>
public class Ordem
{

    readonly List<ItemOrdem> _itens = [];

    private Ordem() { }

    public int Id { get; private set; }
    public int VeiculoId { get; private set; }
    public Veiculo? Veiculo { get; private set; }
    public string Problema { get; private set; } = "";
    public EstadoOrdem Estado { get; private set; }
    public DateTimeOffset AbertaEm { get; private set; }
    public DateOnly PrevisaoEntrega { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal Desconto { get; private set; }
    public decimal Total { get; private set; }
    public DateTimeOffset? ConcluidaEm { get; private set; }
    public DateTimeOffset? CanceladaEm { get; private set; }
    public string? MotivoCancelamento { get; private set; }
    public IReadOnlyList<ItemOrdem> Itens => _itens;

    public static Ordem Abrir(int veiculoId, string problema, DateOnly previsaoEntrega, DateTimeOffset agora)
    {
        if (previsaoEntrega < Relogio.DataEmBrasilia(agora))
            throw new DadoInvalidoException("previsaoEntrega", "A previsão não pode ser anterior a hoje.");
        return new Ordem { VeiculoId = veiculoId, Problema = problema, PrevisaoEntrega = previsaoEntrega, AbertaEm = agora };
    }

    public void Aprovar()
    {
        ExigirAberta();
        Estado = EstadoOrdem.Aprovada;
    }

    public void Concluir(DateTimeOffset agora)
    {
        if (Estado != EstadoOrdem.Aprovada)
            throw new RegraVioladaException($"Só uma ordem aprovada pode ser concluída. Esta está {Nome(Estado)}.");
        Estado = EstadoOrdem.Concluida;
        ConcluidaEm = agora;
    }

    public void Cancelar(string motivo, DateTimeOffset agora)
    {
        if (Estado is EstadoOrdem.Concluida or EstadoOrdem.Cancelada)
            throw new RegraVioladaException($"A ordem está {Nome(Estado)} e não muda mais.");
        Estado = EstadoOrdem.Cancelada;
        MotivoCancelamento = motivo;
        CanceladaEm = agora;
    }

    void ExigirAberta()
    {
        if (Estado != EstadoOrdem.Aberta)
            throw new RegraVioladaException($"A ordem está {Nome(Estado)}. Só uma ordem aberta aceita esta mudança.");
    }

    static string Nome(EstadoOrdem estado) => estado switch
    {
        EstadoOrdem.Aberta => "aberta",
        EstadoOrdem.Aprovada => "aprovada",
        EstadoOrdem.Concluida => "concluída",
        _ => "cancelada"
    };
}

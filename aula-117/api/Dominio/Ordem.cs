namespace Oficina.Dominio;

public enum EstadoOrdem { Aberta, Aprovada, Concluida, Cancelada }

public enum MeioAprovacao { Presencial, Telefone, Mensagem }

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
    public const int QuantidadeMaxima = 999;
    public const decimal SubtotalMaximo = 9_999_999.99m;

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
    public string? AutorizadaPor { get; private set; }
    public MeioAprovacao? MeioAprovacao { get; private set; }
    public DateTimeOffset? AprovadaEm { get; private set; }
    public int? AprovadaPorUsuarioId { get; private set; }
    public Usuario? AprovadaPorUsuario { get; private set; }
    public DateTimeOffset? ConcluidaEm { get; private set; }
    public DateTimeOffset? CanceladaEm { get; private set; }
    public string? MotivoCancelamento { get; private set; }
    /// <summary>O SQL Server troca este valor a cada alteração. Serve para notar mudança simultânea.</summary>
    public byte[] Versao { get; private set; } = [];
    public IReadOnlyList<ItemOrdem> Itens => _itens;

    public static Ordem Abrir(int veiculoId, string problema, DateOnly previsaoEntrega, DateTimeOffset agora)
    {
        if (previsaoEntrega < Relogio.DataEmBrasilia(agora))
            throw new DadoInvalidoException("previsaoEntrega", "A previsão não pode ser anterior a hoje.");
        return new Ordem { VeiculoId = veiculoId, Problema = problema, PrevisaoEntrega = previsaoEntrega, AbertaEm = agora };
    }

    public void Incluir(Servico servico, int quantidade) =>
        Incluir(i => i.ServicoId == servico.Id, quantidade, () => new ItemOrdem
        {
            ServicoId = servico.Id, Descricao = servico.Nome, PrecoUnitario = servico.Preco
        });

    public void Incluir(Peca peca, int quantidade) =>
        Incluir(i => i.PecaId == peca.Id, quantidade, () => new ItemOrdem
        {
            PecaId = peca.Id, Descricao = peca.Nome, PrecoUnitario = peca.Preco
        });

    void Incluir(Func<ItemOrdem, bool> mesmoItem, int quantidade, Func<ItemOrdem> criar)
    {
        ExigirAberta();
        var item = _itens.FirstOrDefault(mesmoItem);
        ConferirQuantidade(quantidade);
        ConferirQuantidade((item?.Quantidade ?? 0) + quantidade);
        if (item is null) _itens.Add(item = criar());
        item.Quantidade += quantidade;
        Recalcular();
    }

    public void AlterarQuantidade(int itemId, int quantidade)
    {
        ExigirAberta();
        ConferirQuantidade(quantidade);
        BuscarItem(itemId).Quantidade = quantidade;
        Recalcular();
    }

    public void Remover(int itemId)
    {
        ExigirAberta();
        _itens.Remove(BuscarItem(itemId));
        Recalcular();
    }

    public void Aprovar(string autorizadaPor, MeioAprovacao meio, int usuarioId, DateTimeOffset agora)
    {
        ExigirAberta();
        if (_itens.Count == 0)
            throw new RegraVioladaException("Inclua ao menos um item antes de aprovar.");
        Estado = EstadoOrdem.Aprovada;
        AutorizadaPor = autorizadaPor;
        MeioAprovacao = meio;
        AprovadaPorUsuarioId = usuarioId;
        AprovadaEm = agora;
    }

    public void Concluir(DateTimeOffset agora)
    {
        if (Estado != EstadoOrdem.Aprovada)
            throw new RegraVioladaException($"Só uma ordem aprovada pode ser concluída. Esta está {Nome(Estado)}.");
        Estado = EstadoOrdem.Concluida;
        ConcluidaEm = agora;
    }

    public void Cancelar(string motivo, bool ehGerente, DateTimeOffset agora)
    {
        if (Estado is EstadoOrdem.Concluida or EstadoOrdem.Cancelada)
            throw new RegraVioladaException($"A ordem está {Nome(Estado)} e não muda mais.");
        if (Estado == EstadoOrdem.Aprovada && !ehGerente)
            throw new AcessoNegadoException("Só o gerente cancela uma ordem aprovada.");
        Estado = EstadoOrdem.Cancelada;
        MotivoCancelamento = motivo;
        CanceladaEm = agora;
    }

    void ExigirAberta()
    {
        if (Estado != EstadoOrdem.Aberta)
            throw new RegraVioladaException($"A ordem está {Nome(Estado)}. Só uma ordem aberta aceita esta mudança.");
    }

    static void ConferirQuantidade(int quantidade)
    {
        if (quantidade is < 1 or > QuantidadeMaxima)
            throw new DadoInvalidoException("quantidade", $"A quantidade vai de 1 a {QuantidadeMaxima}, somando o que já está na ordem.");
    }

    ItemOrdem BuscarItem(int itemId) =>
        _itens.FirstOrDefault(i => i.Id == itemId) ?? throw new NaoEncontradoException("Item não encontrado nesta ordem.");

    void Recalcular()
    {
        var subtotal = _itens.Sum(i => i.Total);
        if (subtotal > SubtotalMaximo)
            throw new RegraVioladaException("O orçamento passou do limite de R$ 9.999.999,99.");
        Subtotal = subtotal;
        Desconto = Dominio.Desconto.Calcular(subtotal);
        Total = Subtotal - Desconto;
    }

    static string Nome(EstadoOrdem estado) => estado switch
    {
        EstadoOrdem.Aberta => "aberta",
        EstadoOrdem.Aprovada => "aprovada",
        EstadoOrdem.Concluida => "concluída",
        _ => "cancelada"
    };
}

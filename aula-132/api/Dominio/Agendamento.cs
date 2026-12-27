namespace Oficina.Dominio;

public enum EstadoAgendamento { Marcado, Atendido, Cancelado }

/// <summary>
/// O dia e a hora são os do relógio da oficina, e não um instante em UTC:
/// "terça, às 9h" continua às 9h, mesmo se a regra do fuso mudar até lá.
/// </summary>
public class Agendamento
{
    public const int PrimeiraHora = 8, UltimaHora = 16, VagasPorHora = 2;

    private Agendamento() { }

    public int Id { get; private set; }
    public int VeiculoId { get; private set; }
    public Veiculo? Veiculo { get; private set; }
    public DateOnly Dia { get; private set; }
    public int Hora { get; private set; }
    /// <summary>1 ou 2. Com o dia e a hora, forma o índice único que segura o terceiro veículo.</summary>
    public int Vaga { get; private set; }
    public string Motivo { get; private set; } = "";
    public EstadoAgendamento Estado { get; private set; }
    public string? MotivoCancelamento { get; private set; }
    public int? OrdemId { get; private set; }
    public Ordem? Ordem { get; private set; }
    public byte[] Versao { get; private set; } = [];

    public static bool Atende(DateOnly dia) => dia.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);

    public static bool JaPassou(DateOnly dia, int hora, DateTime agoraNaOficina) =>
        dia.ToDateTime(new TimeOnly(hora, 0)) < agoraNaOficina;

    public static Agendamento Marcar(int veiculoId, DateOnly dia, int hora, int vaga, string motivo, DateTime agoraNaOficina)
    {
        if (!Atende(dia))
            throw new DadoInvalidoException("dia", "A oficina atende de segunda a sexta.");
        if (hora is < PrimeiraHora or > UltimaHora)
            throw new DadoInvalidoException("hora", $"Os horários vão das {PrimeiraHora}h às {UltimaHora}h.");
        if (JaPassou(dia, hora, agoraNaOficina))
            throw new DadoInvalidoException("hora", "Este horário já passou.");
        return new Agendamento { VeiculoId = veiculoId, Dia = dia, Hora = hora, Vaga = vaga, Motivo = motivo };
    }

    /// <summary>O carro chegou: abre a ordem com o veículo e o motivo que já estavam marcados.</summary>
    public void RegistrarChegada(DateOnly previsaoEntrega, DateTimeOffset agora)
    {
        ExigirMarcado();
        Ordem = Ordem.Abrir(VeiculoId, Motivo, previsaoEntrega, agora);
        Estado = EstadoAgendamento.Atendido;
    }

    public void Cancelar(string motivo)
    {
        ExigirMarcado();
        Estado = EstadoAgendamento.Cancelado;
        MotivoCancelamento = motivo;
    }

    void ExigirMarcado()
    {
        if (Estado != EstadoAgendamento.Marcado)
            throw new RegraVioladaException($"Este agendamento já foi {(Estado == EstadoAgendamento.Atendido ? "atendido" : "cancelado")}.");
    }
}

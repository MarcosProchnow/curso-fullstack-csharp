namespace Oficina.Dominio;

/// <summary>Grava em UTC e responde "que dia é hoje" no horário de Brasília.</summary>
public class Relogio(TimeProvider tempo)
{
    static readonly TimeZoneInfo Brasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public DateTimeOffset Agora => tempo.GetUtcNow();

    public DateOnly Hoje => DataEmBrasilia(Agora);

    /// <summary>O que o relógio da parede mostra. Serve para a agenda, que não usa UTC.</summary>
    public DateTime AgoraNaOficina => TimeZoneInfo.ConvertTime(Agora, Brasilia).DateTime;

    public static DateOnly DataEmBrasilia(DateTimeOffset instante) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instante, Brasilia).DateTime);

    /// <summary>Primeiro instante do mês e primeiro instante do mês seguinte, em UTC.</summary>
    public static (DateTimeOffset Inicio, DateTimeOffset Fim) LimitesDoMes(int ano, int mes)
    {
        var primeiro = new DateTime(ano, mes, 1);
        return (EmUtc(primeiro), EmUtc(primeiro.AddMonths(1)));

        static DateTimeOffset EmUtc(DateTime local) =>
            new DateTimeOffset(local, Brasilia.GetUtcOffset(local)).ToUniversalTime();
    }
}

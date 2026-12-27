namespace Oficina.Dominio;

/// <summary>Grava em UTC e responde "que dia é hoje" no horário de Brasília.</summary>
public class Relogio(TimeProvider tempo)
{
    static readonly TimeZoneInfo Brasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public DateTimeOffset Agora => tempo.GetUtcNow();

    public DateOnly Hoje => DataEmBrasilia(Agora);

    public static DateOnly DataEmBrasilia(DateTimeOffset instante) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instante, Brasilia).DateTime);

}

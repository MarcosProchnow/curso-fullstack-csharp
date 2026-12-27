using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Rotas;

public static class PainelRotas
{
    public static void MapearPainel(this IEndpointRouteBuilder api) =>
        api.MapGet("/painel", (Painel painel, Relogio relogio, int? ano, int? mes) =>
        {
            var hoje = relogio.Hoje;
            var (a, m) = (ano ?? hoje.Year, mes ?? hoje.Month);
            if (a is < 2000 or > 2100) throw new DadoInvalidoException("ano", "O ano vai de 2000 a 2100.");
            if (m is < 1 or > 12) throw new DadoInvalidoException("mes", "O mês vai de 1 a 12.");
            return painel.DoMesAsync(a, m);
        }).RequireAuthorization(Politicas.Gerente);
}

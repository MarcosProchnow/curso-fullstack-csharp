using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Rotas;

public record NovoAgendamento
{
    [Obrigatorio] public int? VeiculoId { get; init; }
    [Obrigatorio] public DateOnly? Dia { get; init; }
    [Inteiro(Agendamento.PrimeiraHora, Agendamento.UltimaHora)] public int? Hora { get; init; }
    [Texto(3, 200)] public string? Motivo { get; init; }
}

public record DadosChegada
{
    [Obrigatorio] public DateOnly? PrevisaoEntrega { get; init; }
}

public record AgendamentoResposta(int Id, DateOnly Dia, int Hora, string Motivo, EstadoAgendamento Estado, int? OrdemId,
    string Cliente, string Placa, string Modelo);

/// <summary>Livres é zero quando o horário lotou ou já passou.</summary>
public record HorarioResposta(int Hora, int Livres, IReadOnlyList<AgendamentoResposta> Agendamentos);

public record DiaDaAgenda(DateOnly Dia, IReadOnlyList<HorarioResposta> Horarios);

public static class AgendaRotas
{
    public static void MapearAgenda(this IEndpointRouteBuilder api)
    {
        var rotas = api.MapGroup("/agenda");

        rotas.MapGet("/", async (DateOnly? dia, Banco banco, Relogio relogio) =>
        {
            var escolhido = dia ?? relogio.Hoje;
            var agora = relogio.AgoraNaOficina;
            var marcados = await Respostas(banco.Agendamentos.Where(a => a.Dia == escolhido && a.Estado != EstadoAgendamento.Cancelado)).ToListAsync();
            var horas = Agendamento.Atende(escolhido)
                ? Enumerable.Range(Agendamento.PrimeiraHora, Agendamento.UltimaHora - Agendamento.PrimeiraHora + 1) : [];
            return new DiaDaAgenda(escolhido, [.. horas.Select(hora =>
            {
                var nesta = marcados.Where(a => a.Hora == hora).ToList();
                var livres = Agendamento.JaPassou(escolhido, hora, agora) ? 0 : Agendamento.VagasPorHora - nesta.Count;
                return new HorarioResposta(hora, livres, nesta);
            })]);
        });

        rotas.MapPost("/", async (NovoAgendamento dados, Agenda agenda, Banco banco) =>
        {
            var novo = await agenda.MarcarAsync(dados.VeiculoId!.Value, dados.Dia!.Value, dados.Hora!.Value, dados.Motivo!.Trim());
            return Results.Created($"/api/agenda?dia={novo.Dia:yyyy-MM-dd}", await RespostaAsync(novo.Id, banco));
        });

        rotas.MapPost("/{id:int}/chegada", async (int id, DadosChegada dados, Agenda agenda, Banco banco) =>
        {
            await agenda.RegistrarChegadaAsync(id, dados.PrevisaoEntrega!.Value);
            return await RespostaAsync(id, banco);
        });

        rotas.MapPost("/{id:int}/cancelamento", async (int id, DadosCancelamento dados, Agenda agenda, Banco banco) =>
        {
            await agenda.CancelarAsync(id, dados.Motivo!.Trim());
            return await RespostaAsync(id, banco);
        });
    }

    static Task<AgendamentoResposta> RespostaAsync(int id, Banco banco) => Respostas(banco.Agendamentos.Where(a => a.Id == id)).SingleAsync();

    static IQueryable<AgendamentoResposta> Respostas(IQueryable<Agendamento> agendamentos) =>
        agendamentos.OrderBy(a => a.Hora).ThenBy(a => a.Vaga).Select(a => new AgendamentoResposta(a.Id, a.Dia, a.Hora, a.Motivo, a.Estado, a.OrdemId,
            a.Veiculo!.Cliente!.Nome, a.Veiculo.Placa, a.Veiculo.Modelo));
}

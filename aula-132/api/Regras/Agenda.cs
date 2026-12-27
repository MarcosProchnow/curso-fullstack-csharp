using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Regras;

public class Agenda(Banco banco, Relogio relogio)
{
    /// <summary>Tenta a vaga 1 e depois a 2. Quem decide é o índice único, e não uma contagem feita antes.</summary>
    public async Task<Agendamento> MarcarAsync(int veiculoId, DateOnly dia, int hora, string motivo)
    {
        if (!await banco.Veiculos.AnyAsync(v => v.Id == veiculoId))
            throw new DadoInvalidoException("veiculoId", "O veículo informado não existe.");
        for (var vaga = 1; vaga <= Agendamento.VagasPorHora; vaga++)
        {
            var agendamento = Agendamento.Marcar(veiculoId, dia, hora, vaga, motivo, relogio.AgoraNaOficina);
            banco.Agendamentos.Add(agendamento);
            try
            {
                await banco.SaveChangesAsync();
                return agendamento;
            }
            catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 })
            {
                banco.Entry(agendamento).State = EntityState.Detached;   // vaga ocupada: tenta a próxima
            }
        }
        throw new RegraVioladaException($"As {Agendamento.VagasPorHora} vagas deste horário já foram ocupadas. Escolha outro.");
    }

    /// <summary>
    /// O SaveChanges grava a ordem e o agendamento juntos. Se outra pessoa registrou a chegada antes,
    /// a versão não confere, e nenhuma das duas mudanças fica.
    /// </summary>
    public async Task RegistrarChegadaAsync(int id, DateOnly previsaoEntrega)
    {
        var agendamento = await BuscarAsync(id);
        agendamento.RegistrarChegada(previsaoEntrega, relogio.Agora);
        await banco.SaveChangesAsync();
    }

    public async Task CancelarAsync(int id, string motivo)
    {
        var agendamento = await BuscarAsync(id);
        agendamento.Cancelar(motivo);
        await banco.SaveChangesAsync();
    }

    async Task<Agendamento> BuscarAsync(int id) =>
        await banco.Agendamentos.FindAsync(id) ?? throw new NaoEncontradoException("Agendamento não encontrado.");
}

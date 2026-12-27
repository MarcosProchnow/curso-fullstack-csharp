using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Regras;

public record LinhaDeServico(string Servico, int Quantidade, decimal Valor);

public record ResumoDoMes(int Ano, int Mes, decimal Faturamento, int Concluidas, decimal ValorMedio,
    int AguardandoAprovacao, int Atrasadas, int PecasARepor, IReadOnlyList<LinhaDeServico> Servicos);

public class Painel(Banco banco, Relogio relogio)
{
    public async Task<ResumoDoMes> DoMesAsync(int ano, int mes)
    {
        var (inicio, fim) = Relogio.LimitesDoMes(ano, mes);
        var hoje = relogio.Hoje;

        // só a ordem concluída tem ConcluidaEm, então o período já basta como filtro
        var concluidas = banco.Ordens.Where(o => o.ConcluidaEm >= inicio && o.ConcluidaEm < fim);
        var totais = await concluidas.GroupBy(_ => 1)
            .Select(g => new { Quantidade = g.Count(), Valor = g.Sum(o => o.Total) })
            .SingleOrDefaultAsync();
        var quantidade = totais?.Quantidade ?? 0;
        var faturamento = totais?.Valor ?? 0m;

        var servicos = await (
            from ordem in concluidas
            join item in banco.ItensOrdem on ordem.Id equals item.OrdemId
            join servico in banco.Servicos on item.ServicoId equals servico.Id
            group item by new { servico.Id, servico.Nome } into g
            orderby g.Sum(i => i.PrecoUnitario * i.Quantidade) descending, g.Key.Nome
            select new LinhaDeServico(g.Key.Nome, g.Sum(i => i.Quantidade), g.Sum(i => i.PrecoUnitario * i.Quantidade))
        ).ToListAsync();

        return new ResumoDoMes(ano, mes, faturamento, quantidade,
            quantidade == 0 ? 0 : Math.Round(faturamento / quantidade, 2, MidpointRounding.AwayFromZero),
            await banco.Ordens.CountAsync(o => o.Estado == EstadoOrdem.Aberta),
            await banco.Ordens.CountAsync(o => (o.Estado == EstadoOrdem.Aberta || o.Estado == EstadoOrdem.Aprovada) && o.PrevisaoEntrega < hoje),
            await banco.Pecas.CountAsync(p => p.Estoque <= p.EstoqueMinimo),
            servicos);
    }
}

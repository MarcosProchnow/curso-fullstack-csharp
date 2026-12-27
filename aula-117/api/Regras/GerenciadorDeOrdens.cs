using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Regras;

/// <summary>Junta a regra da ordem com o que depende do banco: estoque, transação e mudança simultânea.</summary>
public class GerenciadorDeOrdens(Banco banco, Relogio relogio)
{
    public async Task<Ordem> AbrirAsync(int veiculoId, string problema, DateOnly previsaoEntrega)
    {
        if (!await banco.Veiculos.AnyAsync(v => v.Id == veiculoId))
            throw new DadoInvalidoException("veiculoId", "O veículo informado não existe.");
        var ordem = Ordem.Abrir(veiculoId, problema, previsaoEntrega, relogio.Agora);
        banco.Ordens.Add(ordem);
        await banco.SaveChangesAsync();
        return ordem;
    }

    public async Task IncluirServicoAsync(int ordemId, int servicoId, int quantidade)
    {
        var ordem = await BuscarAsync(ordemId);
        var servico = await banco.Servicos.FindAsync(servicoId)
            ?? throw new DadoInvalidoException("servicoId", "O serviço informado não existe.");
        ordem.Incluir(servico, quantidade);
        await banco.SaveChangesAsync();
    }

    public async Task IncluirPecaAsync(int ordemId, int pecaId, int quantidade)
    {
        var ordem = await BuscarAsync(ordemId);
        var peca = await banco.Pecas.FindAsync(pecaId)
            ?? throw new DadoInvalidoException("pecaId", "A peça informada não existe.");
        ordem.Incluir(peca, quantidade);
        await banco.SaveChangesAsync();
    }

    public async Task AlterarQuantidadeAsync(int ordemId, int itemId, int quantidade)
    {
        var ordem = await BuscarAsync(ordemId);
        ordem.AlterarQuantidade(itemId, quantidade);
        await banco.SaveChangesAsync();
    }

    public async Task RemoverItemAsync(int ordemId, int itemId)
    {
        var ordem = await BuscarAsync(ordemId);
        ordem.Remover(itemId);
        await banco.SaveChangesAsync();
    }

    /// <summary>Aprova e baixa o estoque em uma transação: se faltar uma peça, nada é gravado.</summary>
    public async Task AprovarAsync(int ordemId, string autorizadaPor, MeioAprovacao meio, int usuarioId)
    {
        await using var transacao = await banco.Database.BeginTransactionAsync();
        var ordem = await BuscarAsync(ordemId);
        ordem.Aprovar(autorizadaPor, meio, usuarioId, relogio.Agora);
        // grava a ordem primeiro: se outra pessoa aprovou antes, para aqui, sem tocar no estoque
        await banco.SaveChangesAsync();

        var faltas = new List<FaltaDePeca>();
        foreach (var item in PecasDa(ordem))
        {
            // a condição vai no próprio UPDATE: duas ordens não levam a mesma última peça
            var baixou = await banco.Pecas
                .Where(p => p.Id == item.PecaId && p.Estoque >= item.Quantidade)
                .ExecuteUpdateAsync(p => p.SetProperty(x => x.Estoque, x => x.Estoque - item.Quantidade));
            if (baixou == 1) continue;
            var disponivel = await banco.Pecas.Where(p => p.Id == item.PecaId).Select(p => p.Estoque).SingleAsync();
            faltas.Add(new FaltaDePeca(item.PecaId!.Value, item.Descricao, item.Quantidade, disponivel));
        }
        if (faltas.Count > 0)
            throw new EstoqueInsuficienteException(faltas);
        await transacao.CommitAsync();
    }

    public async Task ConcluirAsync(int ordemId)
    {
        var ordem = await BuscarAsync(ordemId);
        ordem.Concluir(relogio.Agora);
        await banco.SaveChangesAsync();
    }

    /// <summary>Cancela e, se a ordem estava aprovada, devolve as peças ao estoque.</summary>
    public async Task CancelarAsync(int ordemId, string motivo, bool ehGerente)
    {
        await using var transacao = await banco.Database.BeginTransactionAsync();
        var ordem = await BuscarAsync(ordemId);
        var devolver = ordem.Estado == EstadoOrdem.Aprovada;
        ordem.Cancelar(motivo, ehGerente, relogio.Agora);
        await banco.SaveChangesAsync();
        if (devolver)
            foreach (var item in PecasDa(ordem))
                await banco.Pecas.Where(p => p.Id == item.PecaId)
                    .ExecuteUpdateAsync(p => p.SetProperty(x => x.Estoque, x => x.Estoque + item.Quantidade));
        await transacao.CommitAsync();
    }

    // sempre na mesma ordem, para duas transações não esperarem uma pela outra
    static IEnumerable<ItemOrdem> PecasDa(Ordem ordem) => ordem.Itens.Where(i => i.PecaId != null).OrderBy(i => i.PecaId);

    async Task<Ordem> BuscarAsync(int id) =>
        await banco.Ordens.Include(o => o.Itens).SingleOrDefaultAsync(o => o.Id == id)
        ?? throw new NaoEncontradoException("Ordem não encontrada.");
}

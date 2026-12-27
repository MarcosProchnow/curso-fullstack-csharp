using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Regras;

/// <summary>O único lugar que muda o estoque. Cada mudança leva a linha do histórico junto.</summary>
public class ControleDeEstoque(Banco banco, Relogio relogio)
{
    public async Task DarEntradaAsync(int pecaId, int quantidade, int usuarioId)
    {
        await using var transacao = await banco.Database.BeginTransactionAsync();
        if (!await MudarAsync(pecaId, quantidade, TipoMovimento.Entrada, usuarioId))
            throw new NaoEncontradoException("Peça não encontrada.");
        await transacao.CommitAsync();
    }

    /// <summary>Peça nova. Quem chama grava a peça e esta linha no mesmo SaveChanges.</summary>
    public void RegistrarSaldoInicial(Peca peca, int usuarioId)
    {
        if (peca.Estoque == 0) return;
        banco.Movimentos.Add(new MovimentoDeEstoque
        {
            Peca = peca, Tipo = TipoMovimento.SaldoInicial, Quantidade = peca.Estoque, SaldoDepois = peca.Estoque,
            UsuarioId = usuarioId, Quando = relogio.Agora
        });
    }

    /// <summary>Quantidade negativa tira do estoque. Devolve false, sem mudar nada, se faltar peça.</summary>
    public async Task<bool> MudarAsync(int pecaId, int quantidade, TipoMovimento tipo, int usuarioId, int? ordemId = null)
    {
        if (banco.Database.CurrentTransaction is null)
            throw new InvalidOperationException("O estoque e o histórico mudam juntos: abra uma transação antes.");
        // a condição vai no próprio UPDATE: duas ordens não levam a mesma última peça
        var mudou = await banco.Pecas
            .Where(p => p.Id == pecaId && p.Estoque + quantidade >= 0)
            .ExecuteUpdateAsync(p => p.SetProperty(x => x.Estoque, x => x.Estoque + quantidade));
        if (mudou == 0) return false;

        // o UPDATE travou a peça até o fim da transação, então este saldo é o desta mudança
        var saldo = await banco.Pecas.Where(p => p.Id == pecaId).Select(p => p.Estoque).SingleAsync();
        banco.Movimentos.Add(new MovimentoDeEstoque
        {
            PecaId = pecaId, Tipo = tipo, Quantidade = quantidade, SaldoDepois = saldo,
            OrdemId = ordemId, UsuarioId = usuarioId, Quando = relogio.Agora
        });
        await banco.SaveChangesAsync();
        return true;
    }
}

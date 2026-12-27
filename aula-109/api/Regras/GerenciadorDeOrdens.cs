using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Regras;

/// <summary>Junta a regra da ordem com o que depende do banco. A rota só recebe e responde.</summary>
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

    public async Task AprovarAsync(int ordemId, string autorizadaPor, MeioAprovacao meio)
    {
        var ordem = await BuscarAsync(ordemId);
        ordem.Aprovar(autorizadaPor, meio, relogio.Agora);
        await banco.SaveChangesAsync();
    }

    public async Task ConcluirAsync(int ordemId)
    {
        var ordem = await BuscarAsync(ordemId);
        ordem.Concluir(relogio.Agora);
        await banco.SaveChangesAsync();
    }

    public async Task CancelarAsync(int ordemId, string motivo)
    {
        var ordem = await BuscarAsync(ordemId);
        ordem.Cancelar(motivo, relogio.Agora);
        await banco.SaveChangesAsync();
    }

    async Task<Ordem> BuscarAsync(int id) =>
        await banco.Ordens.Include(o => o.Itens).SingleOrDefaultAsync(o => o.Id == id)
        ?? throw new NaoEncontradoException("Ordem não encontrada.");
}

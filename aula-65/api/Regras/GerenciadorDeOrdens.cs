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

}

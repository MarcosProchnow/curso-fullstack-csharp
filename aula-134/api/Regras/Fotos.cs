using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Regras;

public class Fotos(Banco banco, Relogio relogio)
{
    public async Task<int> IncluirAsync(int ordemId, byte[] conteudo, int usuarioId)
    {
        var tipo = FotoDaOrdem.TipoDe(conteudo) ?? throw new DadoInvalidoException("foto", "Envie uma imagem JPEG ou PNG.");
        await using var transacao = await banco.Database.BeginTransactionAsync();
        await TravarOrdemAsync(ordemId);
        if (await banco.Fotos.CountAsync(f => f.OrdemId == ordemId) >= FotoDaOrdem.MaximoPorOrdem)
            throw new RegraVioladaException($"A ordem já tem {FotoDaOrdem.MaximoPorOrdem} fotos, que é o limite.");
        var foto = new FotoDaOrdem { OrdemId = ordemId, Tipo = tipo, Conteudo = conteudo, UsuarioId = usuarioId, EnviadaEm = relogio.Agora };
        banco.Fotos.Add(foto);
        await banco.SaveChangesAsync();
        await transacao.CommitAsync();
        return foto.Id;
    }

    public async Task ExcluirAsync(int ordemId, int fotoId)
    {
        await using var transacao = await banco.Database.BeginTransactionAsync();
        await TravarOrdemAsync(ordemId);
        // apaga sem trazer a imagem do banco
        if (await banco.Fotos.Where(f => f.Id == fotoId && f.OrdemId == ordemId).ExecuteDeleteAsync() == 0)
            throw new NaoEncontradoException("Foto não encontrada nesta ordem.");
        await transacao.CommitAsync();
    }

    /// <summary>Segura a ordem até o fim: ninguém conclui no meio, e dois envios juntos não passam do limite.</summary>
    async Task TravarOrdemAsync(int ordemId)
    {
        var estados = await banco.Database.SqlQuery<string>(
            $"SELECT Estado AS Value FROM Ordens WITH (UPDLOCK, HOLDLOCK) WHERE Id = {ordemId}").ToListAsync();
        if (estados.Count == 0)
            throw new NaoEncontradoException("Ordem não encontrada.");
        if (Enum.Parse<EstadoOrdem>(estados[0]) is not (EstadoOrdem.Aberta or EstadoOrdem.Aprovada))
            throw new RegraVioladaException("A ordem está encerrada, e as fotos dela não mudam mais.");
    }
}

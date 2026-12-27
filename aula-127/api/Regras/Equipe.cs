using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Regras;

/// <summary>Cuida dos usuários. Ninguém é excluído: as ordens guardam quem aprovou.</summary>
public class Equipe(Banco banco, IPasswordHasher<Usuario> resumo)
{
    public async Task<Usuario> CriarAsync(string nome, string login, string senha, Perfil perfil)
    {
        if (await banco.Usuarios.AnyAsync(u => u.Login == login))
            throw new RegraVioladaException($"O usuário {login} já existe.");
        var usuario = new Usuario { Nome = nome, Login = login, SenhaHash = "", Perfil = perfil };
        usuario.SenhaHash = resumo.HashPassword(usuario, senha);
        banco.Usuarios.Add(usuario);
        await banco.SaveChangesAsync();
        return usuario;
    }

    public Task<Usuario> AlterarAsync(int id, string nome, Perfil perfil) =>
        MudarAsync(id, u => (u.Nome, u.Perfil) = (nome, perfil));

    public Task<Usuario> DesativarAsync(int id) => MudarAsync(id, u => u.Ativo = false);

    public Task<Usuario> ReativarAsync(int id) => MudarAsync(id, u => u.Ativo = true);

    /// <summary>A senha nova também desfaz o bloqueio por tentativas erradas.</summary>
    public Task<Usuario> TrocarSenhaAsync(int id, string senha) => MudarAsync(id, u =>
    {
        u.SenhaHash = resumo.HashPassword(u, senha);
        u.Tentativas = 0;
        u.BloqueadoAte = null;
    });

    async Task<Usuario> MudarAsync(int id, Action<Usuario> mudanca)
    {
        await using var transacao = await banco.Database.BeginTransactionAsync();
        // trava os gerentes até o fim: duas mudanças ao mesmo tempo entram em fila, e uma enxerga a outra
        var gerentes = await banco.Database.SqlQuery<int>(
            $"SELECT Id AS Value FROM Usuarios WITH (UPDLOCK, HOLDLOCK) WHERE Perfil = 'Gerente' AND Ativo = 1").ToListAsync();
        var usuario = await banco.Usuarios.FindAsync(id) ?? throw new NaoEncontradoException("Usuário não encontrado.");

        var antes = (usuario.Perfil, usuario.Ativo, usuario.SenhaHash);
        mudanca(usuario);
        var haOutroGerente = gerentes.Any(g => g != id);
        if (!haOutroGerente && usuario is not { Perfil: Perfil.Gerente, Ativo: true })
            throw new RegraVioladaException("A oficina precisa de ao menos um gerente ativo.");
        if (antes != (usuario.Perfil, usuario.Ativo, usuario.SenhaHash))
            usuario.VersaoDaSessao++;   // a sessão aberta com o número antigo deixa de valer

        await banco.SaveChangesAsync();
        await transacao.CommitAsync();
        return usuario;
    }
}

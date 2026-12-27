using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Regras;

public class Acesso(Banco banco, Relogio relogio, IPasswordHasher<Usuario> resumo)
{
    public const int LimiteDeErros = 5;
    public const int SenhaMinima = 12;
    public static readonly TimeSpan Bloqueio = TimeSpan.FromMinutes(15);

    // usado quando o login não existe, para a resposta levar o mesmo tempo
    static readonly string ResumoFalso = new PasswordHasher<Usuario>().HashPassword(null!, Guid.NewGuid().ToString());

    /// <summary>Devolve o usuário ou null, sem dizer qual foi o motivo da recusa.</summary>
    public async Task<Usuario?> EntrarAsync(string login, string senha)
    {
        var agora = relogio.Agora;
        var usuario = await banco.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.Login == login);
        var confere = resumo.VerifyHashedPassword(usuario!, usuario?.SenhaHash ?? ResumoFalso, senha) != PasswordVerificationResult.Failed;
        if (usuario is null || !usuario.Ativo) return null;

        // conta a tentativa em um único UPDATE, antes de aceitar: pedidos simultâneos não passam do limite
        var contou = await banco.Usuarios
            .Where(u => u.Id == usuario.Id && (u.BloqueadoAte == null || u.BloqueadoAte <= agora))
            .ExecuteUpdateAsync(u => u
                .SetProperty(x => x.Tentativas, x => x.BloqueadoAte == null ? x.Tentativas + 1 : 1)
                .SetProperty(x => x.BloqueadoAte, x => x.BloqueadoAte == null && x.Tentativas + 1 >= LimiteDeErros ? agora + Bloqueio : (DateTimeOffset?)null));
        if (contou == 0 || !confere) return null;

        await banco.Usuarios.Where(u => u.Id == usuario.Id).ExecuteUpdateAsync(u => u
            .SetProperty(x => x.Tentativas, 0)
            .SetProperty(x => x.BloqueadoAte, (DateTimeOffset?)null));
        return usuario;
    }

    /// <summary>Conferido a cada pedido: o cookie guarda como o acesso era na hora do login.</summary>
    public Task<bool> SessaoValeAsync(int usuarioId, int versao) =>
        banco.Usuarios.AnyAsync(u => u.Id == usuarioId && u.Ativo && u.VersaoDaSessao == versao);

    /// <summary>Usado só pelo comando de instalação. Não altera um usuário que já existe.</summary>
    public async Task<bool> CriarSeFaltarAsync(string login, string nome, string? senha, Perfil perfil)
    {
        if (await banco.Usuarios.AnyAsync(u => u.Login == login)) return false;
        if (senha is null || senha.Length < SenhaMinima)
            throw new InvalidOperationException($"A senha de '{login}' precisa ter no mínimo {SenhaMinima} caracteres.");
        var usuario = new Usuario { Login = login, Nome = nome, SenhaHash = "", Perfil = perfil };
        usuario.SenhaHash = resumo.HashPassword(usuario, senha);
        banco.Usuarios.Add(usuario);
        await banco.SaveChangesAsync();
        return true;
    }
}

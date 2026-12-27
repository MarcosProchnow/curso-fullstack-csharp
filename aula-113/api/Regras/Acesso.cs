using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Oficina.Dados;
using Oficina.Dominio;

namespace Oficina.Regras;

public class Acesso(Banco banco, IPasswordHasher<Usuario> resumo)
{
    public const int SenhaMinima = 12;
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

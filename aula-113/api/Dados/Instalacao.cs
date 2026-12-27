using Microsoft.EntityFrameworkCore;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Dados;

/// <summary>
/// Comando "instalar": cria as tabelas e os primeiros usuários.
/// Pode ser repetido: o que já existe fica como está.
/// </summary>
public static class Instalacao
{
    public static async Task ExecutarAsync(IServiceProvider servicos, IConfiguration config)
    {
        using var escopo = servicos.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<Banco>();
        await banco.Database.MigrateAsync();

        var acesso = escopo.ServiceProvider.GetRequiredService<Acesso>();
        await acesso.CriarSeFaltarAsync("gerente", "Gerente da Oficina", config["SenhaGerente"], Perfil.Gerente);
        await acesso.CriarSeFaltarAsync("atendente", "Atendente da Oficina", config["SenhaAtendente"], Perfil.Atendente);

        Console.WriteLine("Instalação concluída.");
    }

}

using Microsoft.EntityFrameworkCore;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Dados;

/// <summary>
/// Comando "instalar": cria as tabelas, o acesso da API ao banco e os primeiros usuários.
/// Pode ser repetido: o que já existe fica como está.
/// </summary>
public static class Instalacao
{
    public static async Task ExecutarAsync(IServiceProvider servicos, IConfiguration config, bool comExemplos)
    {
        using var escopo = servicos.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<Banco>();
        await banco.Database.MigrateAsync();

        if (config["SenhaDaApi"] is { Length: > 0 } senhaDaApi)
            await CriarAcessoDaApiAsync(banco, senhaDaApi);

        var acesso = escopo.ServiceProvider.GetRequiredService<Acesso>();
        await acesso.CriarSeFaltarAsync("gerente", "Gerente da Oficina", config["SenhaGerente"], Perfil.Gerente);
        await acesso.CriarSeFaltarAsync("atendente", "Atendente da Oficina", config["SenhaAtendente"], Perfil.Atendente);

        if (comExemplos && !await banco.Clientes.AnyAsync())
            await Exemplos.CriarAsync(banco, escopo.ServiceProvider.GetRequiredService<GerenciadorDeOrdens>(),
                escopo.ServiceProvider.GetRequiredService<ControleDeEstoque>(), escopo.ServiceProvider.GetRequiredService<Relogio>());
        Console.WriteLine("Instalação concluída.");
    }

    /// <summary>A API usa um login que lê e grava dados, mas não muda tabelas nem outros bancos.</summary>
    static Task CriarAcessoDaApiAsync(Banco banco, string senha) => banco.Database.ExecuteSqlAsync($"""
        DECLARE @senha nvarchar(128) = {senha}, @comando nvarchar(max);
        IF SUSER_ID('oficina_api') IS NULL
        BEGIN
            SET @comando = N'CREATE LOGIN oficina_api WITH PASSWORD = ' + QUOTENAME(@senha, '''');
            EXEC (@comando);
        END
        IF USER_ID('oficina_api') IS NULL
        BEGIN
            CREATE USER oficina_api FOR LOGIN oficina_api;
            ALTER ROLE db_datareader ADD MEMBER oficina_api;
            ALTER ROLE db_datawriter ADD MEMBER oficina_api;
        END
        """);
}

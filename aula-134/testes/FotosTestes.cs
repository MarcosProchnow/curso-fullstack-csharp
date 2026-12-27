using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Oficina.Dominio;

namespace Oficina.Testes;

public class FotosTestes(ApiDeTeste api) : TesteDaApi(api)
{
    /// <summary>Só o começo é de uma imagem de verdade. É o que o servidor confere.</summary>
    static byte[] Imagem(int tamanho = 500, bool png = false)
    {
        var bytes = new byte[tamanho];
        byte[] comeco = png ? [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A] : [0xFF, 0xD8, 0xFF, 0xE0];
        comeco.CopyTo(bytes, 0);
        return bytes;
    }

    static Task<HttpResponseMessage> Enviar(HttpClient http, int ordem, byte[] bytes, string tipo = "image/jpeg")
    {
        var corpo = new ByteArrayContent(bytes);
        corpo.Headers.ContentType = new MediaTypeHeaderValue(tipo);
        return http.PostAsync($"/api/ordens/{ordem}/fotos", corpo);
    }

    async Task<int> EnviarAsync(int ordem, byte[]? bytes = null) =>
        (int)(await EsperarAsync(201, Enviar(Atendente, ordem, bytes ?? Imagem())))!.AsArray().Last()!["id"]!;

    async Task<JsonArray> FotosAsync(int ordem) => (await BuscarAsync($"ordens/{ordem}/fotos")).AsArray();

    [Theory, Trait("Regra", "R16.2"), Trait("Regra", "R16.3")]
    [InlineData(false, "image/jpeg")]
    [InlineData(true, "image/png")]
    public async Task A_foto_volta_igual_e_com_o_tipo_conferido(bool png, string tipo)
    {
        var (ordem, enviada) = (await AbrirOrdemAsync(), Imagem(png: png));
        // quem envia diz que é outra coisa: vale o que os bytes mostram
        var resposta = await Enviar(Atendente, ordem, enviada, "text/html");
        Assert.Equal(201, (int)resposta.StatusCode);
        var volta = await Atendente.GetAsync(resposta.Headers.Location);
        Assert.Equal(enviada, await volta.Content.ReadAsByteArrayAsync());
        Assert.Equal(tipo, volta.Content.Headers.ContentType!.MediaType);
        Assert.Equal("nosniff", Assert.Single(volta.Headers.GetValues("X-Content-Type-Options")));
        Assert.Equal("Atendente Teste", (string?)Assert.Single(await FotosAsync(ordem))!["enviadaPor"]);
    }

    [Fact, Trait("Regra", "R16.3")]
    public async Task Arquivo_que_nao_e_imagem_e_recusado()
    {
        var ordem = await AbrirOrdemAsync();
        foreach (var conteudo in new[] { "isto é um texto com nome de foto", "<script>alert(1)</script>", "GIF89a", "" })
            Assert.NotNull(Erro(await EsperarAsync(400, Enviar(Atendente, ordem, Encoding.UTF8.GetBytes(conteudo))), "foto"));
        Assert.Empty(await FotosAsync(ordem));
    }

    [Fact, Trait("Regra", "R16.2")]
    public async Task Foto_tem_ate_2_MB()
    {
        var ordem = await AbrirOrdemAsync();
        await EsperarAsync(201, Enviar(Atendente, ordem, Imagem(FotoDaOrdem.TamanhoMaximo)));
        Assert.NotNull(Erro(await EsperarAsync(400, Enviar(Atendente, ordem, Imagem(FotoDaOrdem.TamanhoMaximo + 1))), "foto"));
    }

    [Fact, Trait("Regra", "R16.2")]
    public async Task Envios_ao_mesmo_tempo_nao_passam_de_8_fotos()
    {
        var ordem = await AbrirOrdemAsync();
        var respostas = await Task.WhenAll(Enumerable.Range(0, 12).Select(_ => Enviar(Atendente, ordem, Imagem())));
        Assert.Equal(8, respostas.Count(r => (int)r.StatusCode == 201));
        Assert.Equal(4, respostas.Count(r => (int)r.StatusCode == 409));
        Assert.Equal(8, (await FotosAsync(ordem)).Count);
        await EnviarAsync(await AbrirOrdemAsync());   // o limite é de cada ordem
    }

    [Fact, Trait("Regra", "R16.1")]
    public async Task Ordem_encerrada_so_mostra_as_fotos()
    {
        var ordem = await AbrirOrdemAsync();
        await EsperarAsync(200, IncluirAsync(Atendente, ordem, servicoId: await CriarServicoAsync()));
        await EnviarAsync(ordem);
        await EsperarAsync(200, AprovarAsync(Atendente, ordem));
        var foto = await EnviarAsync(ordem);   // aprovada ainda aceita
        await EsperarAsync(200, ConcluirAsync(Atendente, ordem));
        await EsperarAsync(409, Enviar(Atendente, ordem, Imagem()));
        await EsperarAsync(409, Gerente.DeleteAsync($"/api/ordens/{ordem}/fotos/{foto}"));
        Assert.Equal(2, (await FotosAsync(ordem)).Count);
        await EsperarAsync(404, Enviar(Atendente, 999_999, Imagem()));
    }

    [Fact, Trait("Regra", "R16.5"), Trait("Regra", "R16.7")]
    public async Task Sem_login_ninguem_ve_e_so_o_gerente_exclui()
    {
        var ordem = await AbrirOrdemAsync();
        var foto = $"/api/ordens/{ordem}/fotos/{await EnviarAsync(ordem)}";
        await EsperarAsync(401, Api.CreateClient().GetAsync(foto));
        await EsperarAsync(401, Enviar(Api.CreateClient(), ordem, Imagem()));
        await EsperarAsync(403, Atendente.DeleteAsync(foto));
        // o número da foto só vale junto com o da ordem dela
        await EsperarAsync(404, Atendente.GetAsync(foto.Replace($"ordens/{ordem}/", $"ordens/{await AbrirOrdemAsync()}/")));
        Assert.Empty((await EsperarAsync(200, Gerente.DeleteAsync(foto)))!.AsArray());
        await EsperarAsync(404, Atendente.GetAsync(foto));
    }

    [Fact, Trait("Regra", "R16.4")]
    public async Task O_nome_do_arquivo_nao_tem_onde_ficar_e_a_ordem_nao_carrega_a_imagem() =>
        await Api.NoBancoAsync((banco, _) =>
        {
            Assert.Equal(["Conteudo", "EnviadaEm", "Id", "OrdemId", "Tipo", "UsuarioId"],
                banco.Model.FindEntityType(typeof(FotoDaOrdem))!.GetProperties().Select(p => p.Name).Order());
            Assert.DoesNotContain(banco.Model.FindEntityType(typeof(Ordem))!.GetNavigations(), n => n.TargetEntityType.ClrType == typeof(FotoDaOrdem));
            return Task.FromResult(0);
        });
}

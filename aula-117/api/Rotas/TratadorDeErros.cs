using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Oficina.Dominio;

namespace Oficina.Rotas;

/// <summary>Transforma cada erro conhecido no código HTTP certo. O resto vira 500, sem expor detalhes.</summary>
public class TratadorDeErros(IProblemDetailsService respostas, ILogger<TratadorDeErros> registro) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception erro, CancellationToken cancelar)
    {
        ProblemDetails problema = erro switch
        {
            DadoInvalidoException e => Campos(e.Campo, e.Message),
            NaoEncontradoException => Novo(404, erro.Message),
            AcessoNegadoException => Novo(403, erro.Message),
            EstoqueInsuficienteException e => new ProblemDetails { Status = 409, Title = e.Message, Extensions = { ["faltas"] = e.Faltas } },
            RegraVioladaException => Novo(409, erro.Message),
            DbUpdateConcurrencyException => Novo(409, "Outra pessoa mudou este registro agora há pouco. Atualize a página e confira."),
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } } => Novo(409, "Já existe um registro com estes dados."),
            DbUpdateException { InnerException: SqlException { Number: 547 } } => Novo(409, "Este registro está ligado a outros e não pode ser mudado assim."),
            BadHttpRequestException e => Novo(e.StatusCode, "O pedido está incompleto ou em um formato inválido."),
            _ => Novo(500, "Algo deu errado. Tente de novo em instantes.")
        };
        if (problema.Status == 500)
            registro.LogError(erro, "Erro inesperado em {Metodo} {Caminho}", http.Request.Method, http.Request.Path);
        http.Response.StatusCode = problema.Status!.Value;
        return await respostas.TryWriteAsync(new() { HttpContext = http, ProblemDetails = problema });
    }

    static ProblemDetails Novo(int codigo, string mensagem) => new() { Status = codigo, Title = mensagem };

    static HttpValidationProblemDetails Campos(string campo, string mensagem) =>
        new(new Dictionary<string, string[]> { [campo] = [mensagem] }) { Status = 400, Title = "Confira os campos." };
}

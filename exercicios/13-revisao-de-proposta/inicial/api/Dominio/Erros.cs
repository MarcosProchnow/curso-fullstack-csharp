namespace Oficina.Dominio;

/// <summary>O pedido contraria uma regra da oficina. A API responde 409.</summary>
public class RegraVioladaException(string mensagem) : Exception(mensagem);

/// <summary>O registro não existe. A API responde 404.</summary>
public class NaoEncontradoException(string mensagem) : Exception(mensagem);

/// <summary>Um campo veio com valor inválido. A API responde 400 e diz qual é o campo.</summary>
public class DadoInvalidoException(string campo, string mensagem) : Exception(mensagem)
{
    public string Campo { get; } = campo;
}

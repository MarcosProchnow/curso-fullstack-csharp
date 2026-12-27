namespace Oficina.Dominio;

/// <summary>O pedido contraria uma regra da oficina. A API responde 409.</summary>
public class RegraVioladaException(string mensagem) : Exception(mensagem);

/// <summary>O registro não existe. A API responde 404.</summary>
public class NaoEncontradoException(string mensagem) : Exception(mensagem);

/// <summary>O usuário entrou, mas não tem permissão. A API responde 403.</summary>
public class AcessoNegadoException(string mensagem) : Exception(mensagem);

/// <summary>Um campo veio com valor inválido. A API responde 400 e diz qual é o campo.</summary>
public class DadoInvalidoException(string campo, string mensagem) : Exception(mensagem)
{
    public string Campo { get; } = campo;
}

public record FaltaDePeca(int PecaId, string Nome, int Pedido, int Disponivel);

public class EstoqueInsuficienteException(IReadOnlyList<FaltaDePeca> faltas) : RegraVioladaException(
    "Falta peça no estoque: " + string.Join("; ", faltas.Select(f => $"{f.Nome}, pedido {f.Pedido}, disponível {f.Disponivel}")) + ".")
{
    public IReadOnlyList<FaltaDePeca> Faltas { get; } = faltas;
}

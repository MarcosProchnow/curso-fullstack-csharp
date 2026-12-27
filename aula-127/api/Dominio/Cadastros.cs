namespace Oficina.Dominio;

public class Cliente
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public required string Telefone { get; set; }
    public string? Email { get; set; }
    public List<Veiculo> Veiculos { get; } = [];
}

public class Veiculo
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public required string Placa { get; set; }
    public required string Marca { get; set; }
    public required string Modelo { get; set; }
    public int Ano { get; set; }
}

public class Servico
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public decimal Preco { get; set; }
}

public class Peca
{
    public int Id { get; set; }
    public required string Codigo { get; set; }
    public required string Nome { get; set; }
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public int EstoqueMinimo { get; set; }
}

public enum Perfil { Atendente, Gerente }

public class Usuario
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public required string Login { get; set; }
    public required string SenhaHash { get; set; }
    public Perfil Perfil { get; set; }
    public bool Ativo { get; set; } = true;
    /// <summary>Muda junto com o acesso. A sessão aberta com o número antigo deixa de valer.</summary>
    public int VersaoDaSessao { get; set; }
    public int Tentativas { get; set; }
    public DateTimeOffset? BloqueadoAte { get; set; }
}

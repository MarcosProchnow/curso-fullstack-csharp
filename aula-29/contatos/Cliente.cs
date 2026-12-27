public class Cliente
{
    public string Nome { get; }
    public string Telefone { get; }
    public string? Email { get; set; }

    public Cliente(string nome, string telefone)
    {
        Nome = nome;
        Telefone = telefone;
    }
}

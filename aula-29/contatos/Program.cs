Cliente ana = new Cliente("Ana Exemplo", "11900000001");
Console.WriteLine($"E-mail: {ana.Email}");
if (ana.Email is null)
{
    Console.WriteLine("Sem e-mail. Ligar para o cliente.");
}
else
{
    Console.WriteLine(ana.Email.ToLower());
}

string contato = ana.Email ?? ana.Telefone;
Console.WriteLine($"Contato: {contato}");

Console.WriteLine($"Para a etiqueta: {ana.Email?.ToLower() ?? "não informado"}");
ana.Email = "ANA@EXEMPLO.TEST";
Console.WriteLine($"Para a etiqueta: {ana.Email?.ToLower() ?? "não informado"}");

List<Cliente> clientes = [ana, new Cliente("José Modelo", "11900000002")];
Cliente? achado = Buscar("José Modelo");
Console.WriteLine(achado is null ? "Cliente não encontrado." : achado.Telefone);

DateOnly? concluidaEm = null;
Console.WriteLine(concluidaEm is null ? "Ainda em serviço." : $"Entregue em {concluidaEm.Value:dd/MM}.");
Cliente? Buscar(string nome)
{
    foreach (Cliente cliente in clientes)
    {
        if (cliente.Nome == nome)
        {
            return cliente;
        }
    }
    return null;
}

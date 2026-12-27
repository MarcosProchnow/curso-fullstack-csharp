public class Veiculo
{
    public string Placa = "";
    public string Modelo = "";
    public int Ano;

    public Veiculo(string placa, string modelo, int ano)
    {
        placa = placa.Trim().ToUpper().Replace("-", "");
        if (placa.Length != 7)
        {
            throw new ArgumentException("A placa precisa ter 7 caracteres.");
        }
        if (ano < 1950)
        {
            throw new ArgumentException("O ano precisa ser 1950 ou depois.");
        }
        Placa = placa;
        Modelo = modelo;
        Ano = ano;
    }
}

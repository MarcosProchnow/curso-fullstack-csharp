public class Veiculo
{
    public string Placa = "";
    public string Modelo = "";
    public int Ano;
    public Cliente Dono = new Cliente();

    public string Descrever()
    {
        return $"{Modelo} {Ano}, placa {Placa}, de {Dono.Nome}";
    }
}

public class Veiculo
{
    public string Placa { get; }
    public string Cor { get; set; }
    int quilometragem;
    public int Quilometragem
    {
        get { return quilometragem; }
        set
        {
            if (value < quilometragem)
            {
                throw new ArgumentException($"A quilometragem não pode voltar de {quilometragem} para {value}.");
            }
            quilometragem = value;
        }
    }

    public int ProximaRevisao => quilometragem + 10000;

    public int Visitas { get; private set; }

    public Veiculo(string placa, string cor)
    {
        Placa = placa;
        Cor = cor;
    }

    public void RegistrarVisita(int leitura)
    {
        Quilometragem = leitura;
        Visitas += 1;
    }
}

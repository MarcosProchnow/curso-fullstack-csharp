int casos = 0;
int certos = 0;

// ordem aberta
Ordem nova = new Ordem();
Conferir("nasce aberta", nova.Estado == EstadoOrdem.Aberta);
Conferir("aberta aceita incluir", Aceita(nova, "incluir", EstadoOrdem.Aberta) && nova.Itens.Count == 1);
Conferir("aberta sem itens recusa aprovar", Recusa(new Ordem(), "aprovar"));
Conferir("aberta recusa concluir", Recusa(Criar(EstadoOrdem.Aberta), "concluir"));

// escreva aqui os outros 15 casos de testes/casos.md

Console.WriteLine($"{certos} de {casos} casos certos");

// escreve o resultado de um caso e conta
void Conferir(string nome, bool passou)
{
    casos += 1;
    if (passou)
    {
        certos += 1;
    }
    string resultado = passou ? "certo" : "falhou";
    Console.WriteLine($"{resultado,-9}{nome}");
}

// verdadeiro quando a ação funciona e a ordem termina no estado esperado
bool Aceita(Ordem ordem, string acao, EstadoOrdem esperado)
{
    try
    {
        Fazer(ordem, acao);
    }
    catch (InvalidOperationException)
    {
        return false;
    }
    return ordem.Estado == esperado;
}

// verdadeiro quando a ação é recusada e nada muda na ordem
bool Recusa(Ordem ordem, string acao)
{
    EstadoOrdem estado = ordem.Estado;
    int itens = ordem.Itens.Count;
    try
    {
        Fazer(ordem, acao);
        return false;
    }
    catch (InvalidOperationException)
    {
        return ordem.Estado == estado && ordem.Itens.Count == itens;
    }
    catch (ArgumentException)
    {
        return ordem.Estado == estado && ordem.Itens.Count == itens;
    }
}

void Fazer(Ordem ordem, string acao)
{
    switch (acao)
    {
        case "incluir":
            ordem.Incluir(new Item("Troca de óleo", 1, 120.00m));
            break;
        case "aprovar":
            ordem.Aprovar();
            break;
        case "concluir":
            ordem.Concluir();
            break;
        case "cancelar":
            ordem.Cancelar("O cliente desistiu.");
            break;
        case "cancelar sem motivo":
            ordem.Cancelar("   ");
            break;
        default:
            throw new NotSupportedException($"Ação desconhecida: {acao}");
    }
}

// entrega uma ordem com um item, já no estado pedido
Ordem Criar(EstadoOrdem estado)
{
    Ordem ordem = new Ordem();
    Fazer(ordem, "incluir");
    if (estado == EstadoOrdem.Aprovada || estado == EstadoOrdem.Concluida)
    {
        ordem.Aprovar();
    }
    if (estado == EstadoOrdem.Concluida)
    {
        ordem.Concluir();
    }
    if (estado == EstadoOrdem.Cancelada)
    {
        Fazer(ordem, "cancelar");
    }
    return ordem;
}

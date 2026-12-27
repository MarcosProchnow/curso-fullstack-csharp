using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

Produto oleo = new Produto("Troca de óleo", 120.00m);
Peca filtro = new Peca("FILTRO-01", "Filtro de óleo", 38.50m);
Console.WriteLine(filtro.Detalhar());

List<Produto> orcamento = [oleo, filtro];
foreach (Produto produto in orcamento)
{
    Console.WriteLine(produto.Detalhar());
}

Servico troca = new Servico("Troca de óleo", 40, 120.00m);
Peca oleo5w30 = new Peca("OLEO-5W30", "Óleo 5W30", 45.90m);
Kit revisao = new Kit("Revisão rápida", [troca, oleo5w30, filtro]);
Console.WriteLine($"{revisao.Nome}: {revisao.Preco():C}");

Servico alinhamento = new Servico("Alinhamento", 30, 150.00m);
Kit completa = new Kit("Revisão completa", [troca, oleo5w30, filtro, alinhamento]);
Console.WriteLine($"{completa.Nome}: {completa.Preco():C}");
Console.WriteLine(alinhamento.Detalhar());

using Microsoft.EntityFrameworkCore;
using Oficina.Dominio;
using Oficina.Regras;

namespace Oficina.Dados;

/// <summary>Dados inventados, para o aluno não começar com a tela vazia.</summary>
public static class Exemplos
{
    public static async Task CriarAsync(Banco banco, GerenciadorDeOrdens ordens, ControleDeEstoque estoque, Relogio relogio)
    {
        var ana = new Cliente { Nome = "Ana Exemplo", Telefone = "11900000001", Email = "ana@exemplo.test" };
        ana.Veiculos.Add(new Veiculo { Placa = "ABC1D23", Marca = "Fiat", Modelo = "Uno", Ano = 2014 });
        var jose = new Cliente { Nome = "José Modelo", Telefone = "11900000002" };
        jose.Veiculos.Add(new Veiculo { Placa = "DEF4567", Marca = "Volkswagen", Modelo = "Gol", Ano = 2010 });
        jose.Veiculos.Add(new Veiculo { Placa = "GHI8J90", Marca = "Honda", Modelo = "CG 160", Ano = 2021 });
        var clara = new Cliente { Nome = "Clara Teste", Telefone = "1130000003", Email = "clara@exemplo.test" };
        clara.Veiculos.Add(new Veiculo { Placa = "JKL2M34", Marca = "Chevrolet", Modelo = "Onix", Ano = 2019 });
        banco.Clientes.AddRange(ana, jose, clara);

        var oleoServico = new Servico { Nome = "Troca de óleo", Preco = 120.00m };
        var freio = new Servico { Nome = "Revisão dos freios", Preco = 280.00m };
        banco.Servicos.AddRange(oleoServico, freio, new Servico { Nome = "Alinhamento e balanceamento", Preco = 150.00m });

        var oleo = new Peca { Codigo = "OLEO-5W30", Nome = "Óleo 5W30, 1 litro", Preco = 45.90m, Estoque = 24, EstoqueMinimo = 8 };
        var filtro = new Peca { Codigo = "FILTRO-01", Nome = "Filtro de óleo", Preco = 38.50m, Estoque = 6, EstoqueMinimo = 4 };
        var pastilha = new Peca { Codigo = "PAST-D01", Nome = "Pastilha de freio dianteira", Preco = 165.00m, Estoque = 1, EstoqueMinimo = 2 };
        banco.Pecas.AddRange(oleo, filtro, pastilha);
        var gerente = await banco.Usuarios.SingleAsync(u => u.Login == "gerente");
        var atendente = await banco.Usuarios.SingleAsync(u => u.Login == "atendente");
        foreach (var peca in new[] { oleo, filtro, pastilha }) estoque.RegistrarSaldoInicial(peca, gerente.Id);
        await banco.SaveChangesAsync();

        // concluída: 120,00 + 4 x 45,90 + 38,50 = 342,10
        var concluida = await ordens.AbrirAsync(ana.Veiculos[0].Id, "Troca de óleo dos 10 mil km", relogio.Hoje);
        await ordens.IncluirServicoAsync(concluida.Id, oleoServico.Id, 1);
        await ordens.IncluirPecaAsync(concluida.Id, oleo.Id, 4);
        await ordens.IncluirPecaAsync(concluida.Id, filtro.Id, 1);
        await ordens.AprovarAsync(concluida.Id, "Ana Exemplo", MeioAprovacao.Telefone, atendente.Id);
        await ordens.ConcluirAsync(concluida.Id);

        // aberta, com falta de peça de propósito: pede 2 pastilhas e só há 1
        var aberta = await ordens.AbrirAsync(jose.Veiculos[0].Id, "Barulho ao frear", relogio.Hoje.AddDays(3));
        await ordens.IncluirServicoAsync(aberta.Id, freio.Id, 1);
        await ordens.IncluirPecaAsync(aberta.Id, pastilha.Id, 2);

        await ordens.AbrirAsync(clara.Veiculos[0].Id, "Carro puxando para a direita", relogio.Hoje.AddDays(1));
    }
}

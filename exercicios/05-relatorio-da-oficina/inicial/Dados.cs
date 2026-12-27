// Ordens inventadas para o exercício. Não mude este arquivo: os testes contam com estes valores.
public static class Dados
{
    public static List<Ordem> Carregar()
    {
        return
        [
            new Ordem(1, "Ana Exemplo", EstadoOrdem.Concluida, new DateOnly(2027, 1, 12), new DateOnly(2027, 1, 12),
                [new Item("Troca de óleo", 1, 120.00m), new Item("Óleo 5W30, 1 litro", 4, 45.90m), new Item("Filtro de óleo", 1, 38.50m)]),
            new Ordem(2, "José Modelo", EstadoOrdem.Concluida, new DateOnly(2027, 1, 20), new DateOnly(2027, 1, 22),
                [new Item("Revisão dos freios", 1, 280.00m), new Item("Pastilha de freio dianteira", 2, 165.00m)]),
            new Ordem(3, "Clara Teste", EstadoOrdem.Concluida, new DateOnly(2027, 1, 28), new DateOnly(2027, 1, 31),
                [new Item("Alinhamento e balanceamento", 1, 150.00m)]),
            new Ordem(4, "José Modelo", EstadoOrdem.Concluida, new DateOnly(2027, 3, 3), new DateOnly(2027, 3, 4),
                [new Item("Troca de óleo", 1, 120.00m), new Item("Óleo 5W30, 1 litro", 1, 45.90m)]),
            new Ordem(5, "Ana Exemplo", EstadoOrdem.Concluida, new DateOnly(2027, 3, 8), new DateOnly(2027, 3, 10),
                [new Item("Revisão dos freios", 1, 280.00m)]),
            new Ordem(6, "José Modelo", EstadoOrdem.Cancelada, new DateOnly(2027, 3, 9), null,
                [new Item("Alinhamento e balanceamento", 1, 150.00m)]),
            new Ordem(7, "Clara Teste", EstadoOrdem.Aprovada, new DateOnly(2027, 3, 11), null,
                [new Item("Troca de óleo", 1, 120.00m), new Item("Filtro de óleo", 1, 38.50m)]),
            new Ordem(8, "José Modelo", EstadoOrdem.Aberta, new DateOnly(2027, 3, 12), null,
                [new Item("Revisão dos freios", 1, 280.00m), new Item("Óleo 5W30, 1 litro", 1, 45.90m), new Item("Pastilha de freio dianteira", 2, 165.00m)])
        ];
    }
}

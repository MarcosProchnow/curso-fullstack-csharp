// Três arruelas a dez centavos, pagas com trinta centavos
decimal preco = 0.10m;
decimal total = preco * 3;
decimal troco = 0.30m - total;

Console.Write("Total: ");
Console.WriteLine(total);
Console.Write("Troco: ");
Console.WriteLine(troco);

// Desconto de 5% em um serviço
decimal soma = 500.10m;
decimal desconto = Math.Round(
    soma * 0.05m, 2, MidpointRounding.AwayFromZero);
Console.Write("Desconto: ");
Console.WriteLine(desconto);

// 3,5 litros de óleo
decimal litros = 3.5m;
decimal custo = litros * 45.90m;
Console.Write("Óleo: ");
Console.WriteLine(custo);

// Conta de 100 reais dividida por três pessoas
decimal parte = Math.Round(
    100.00m / 3, 2, MidpointRounding.AwayFromZero);
Console.Write("Cada um: ");
Console.WriteLine(parte);
Console.Write("Os três juntos: ");
Console.WriteLine(parte * 3);

# Casos de teste

Execute `dados-de-estudo.sql` antes. A ordem das linhas também conta.

| Nº | Pergunta | Precisa aparecer, nesta ordem |
|---|---|---|
| 1 | Clientes com e-mail | Ana Exemplo, Carla Amostra, Clara Teste |
| 2 | Veículos de 2019 em diante | GHI8J90, MNO5P67, JKL2M34 |
| 3 | Peças para repor | PAST-D01 |
| 4 | Ordens que não terminaram | 7, 8 |
| 5 | Ordens que falam de freio | 5, 8 |

Se não bater:

- pergunta 1 sem nenhuma linha: compare com nulo usando `IS NOT NULL`;
- pergunta 2 sem o JKL2M34: o ano de 2019 também entra;
- pergunta 5 com a ordem 2: ela diz "frear", e a pergunta é sobre freio.

Um limite destes casos: hoje, nenhuma peça está exatamente no mínimo. Com `<` no lugar de `<=`, a pergunta 3 mostra a mesma resposta, mas a regra é igual ou menor.

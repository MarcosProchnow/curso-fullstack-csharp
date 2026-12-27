# Exercício 06: Consultas do balcão

**Aula 45, nível 2.** Usa as aulas 38 a 44.

O atendente da oficina tem cinco perguntas, e as respostas estão no banco. Cada resposta é um `SELECT` em uma tabela só.

| Nº | Pergunta | Resultado esperado |
|---|---|---|
| 1 | Quais clientes têm e-mail, em ordem alfabética? | Ana Exemplo, Carla Amostra, Clara Teste |
| 2 | Quais veículos são de 2019 ou mais novos, do mais novo para o mais antigo? | GHI8J90, MNO5P67, JKL2M34 |
| 3 | Quais peças precisam de reposição, com estoque igual ou menor que o mínimo? | PAST-D01 |
| 4 | Quais ordens ainda não terminaram, da mais antiga para a mais nova? | 7 e 8 |
| 5 | Quais ordens falam de freio no problema relatado? | 5 e 8 |

Na pergunta 5, repare que a ordem 2 fala em "frear" e não deve aparecer.

## Como fazer

1. Execute `dados-de-estudo.sql`, da aula 44. Ele põe os dados no começo.
2. Abra `inicial/consultas.sql` e escreva cada consulta embaixo da pergunta dela.
3. Na pasta `inicial`, execute: `sqlcmd --ascii -i consultas.sql`
4. Compare com [testes/casos.md](testes/casos.md).

## Está pronto quando

- [ ] as cinco respostas batem;
- [ ] nenhuma consulta usa `SELECT *`;
- [ ] toda lista tem uma ordem definida;
- [ ] o arquivo inteiro executa sem erro.

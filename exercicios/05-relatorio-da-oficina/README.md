# Exercício 05: Relatório da oficina no terminal

**Aula 37, nível 3.** Usa as aulas 7 a 36.

O dono da oficina quer saber quanto entrou em cada mês e quem mais gastou. As oito ordens já estão em `Dados.cs`.

## O que mostrar

1. A quantidade de ordens concluídas.
2. Uma linha para cada mês de janeiro a março de 2027, com a quantidade e o faturamento. Fevereiro aparece com zero.
3. Quem mais gastou no período, com o valor.
4. O resumo do mês que a pessoa escolher: quantidade, faturamento, valor médio e quem mais gastou nele.

## Regras

1. Só ordens concluídas entram na conta.
2. O mês é o da conclusão, e não o da abertura.
3. O valor da ordem é a soma dos itens, sem desconto.
4. Mês sem ordem mostra um aviso, sem média e sem cliente.
5. O mês é um número de 1 a 12. Resposta inválida: o programa explica e pergunta de novo.
6. Não mude os dados.

## Como fazer

1. Comece pela pasta `inicial` e execute: 8 ordens carregadas.
2. Siga os comentários numerados do `Program.cs`, uma parte por vez.
3. Confira os valores de [testes/casos.md](testes/casos.md).

Com estes dados, trocar a conclusão pela abertura não muda os números, porque cada ordem foi aberta e concluída no mesmo mês. Por isso, a regra 2 você confere lendo o seu código.

## Está pronto quando

- [ ] compila sem avisos;
- [ ] os cinco casos de teste batem;
- [ ] nenhuma digitação encerra o programa com erro;
- [ ] nenhum `!` foi usado para calar o compilador;
- [ ] a consulta usa a data de conclusão.

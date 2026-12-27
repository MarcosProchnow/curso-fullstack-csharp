# Exercício 07: Relatório da oficina em SQL

**Aula 51, nível 3.** Usa as aulas 38 a 50 e os números do exercício 05.

Faça com SQL o relatório que você fez com LINQ no exercício 05. Os dados são os mesmos, então os números também precisam ser.

## O que mostrar

1. **Faturamento de janeiro a março de 2027.** O mês sem ordem aparece com zero.

| Mês | Ordens | Faturamento |
|---|---|---|
| 1 | 3 | 1.102,10 |
| 2 | 0 | 0,00 |
| 3 | 2 | 445,90 |

2. **Cliente que mais gastou no período:** José Modelo, com 775,90.

## Regras

1. Só ordens concluídas entram na conta.
2. O mês é o da conclusão, e não o da abertura. O ano é 2027.
3. O valor da ordem é a soma dos itens, quantidade vezes preço, sem desconto.
4. Uma ordem tem vários itens: cada ordem conta uma vez.
5. Não mude os dados.

## Como fazer

1. Execute `dados-de-estudo.sql`, da aula 44. Ele põe os dados no começo.
2. Abra `inicial/relatorio.sql`. A lista dos três meses já vem pronta.
3. Na pasta `inicial`, execute: `sqlcmd --ascii -i relatorio.sql`
4. Compare com [testes/casos.md](testes/casos.md). O caso 2 usa `testes/mais-ordens.sql`, com três ordens a mais.

No terminal, os valores aparecem com ponto e sem o R$. O aviso `Warning: Null value is eliminated` fala de fevereiro, que não tem itens para somar, e não é um erro.

## Está pronto quando

- [ ] os três meses aparecem, em ordem;
- [ ] os valores são os mesmos do exercício 05;
- [ ] o caso 2, com as ordens a mais, também bate;
- [ ] o arquivo inteiro executa sem erro;
- [ ] a consulta usa a data de conclusão, com o ano.

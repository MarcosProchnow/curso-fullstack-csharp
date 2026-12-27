# Exercício 02: Tabela de parcelas

**Aula 17, nível 2.** Usa as aulas 7 a 16.

Crie um programa que divide uma compra em parcelas mensais. A soma das parcelas precisa ser igual ao total, sem sobrar nem faltar um centavo.

## Entradas

| Entrada | Regra |
|---|---|
| Total da compra | com vírgula, sem ponto, no mínimo R$ 10,00 |
| Número de parcelas | inteiro, de 1 a 12 |
| Data da primeira parcela | dia/mês/ano, e precisa existir |

Resposta inválida: o programa explica o motivo e pergunta de novo.

## Regras

1. Todas as parcelas são iguais, menos a última. O valor é o total dividido pelo número de parcelas, com duas casas, e meio centavo sobe.
2. A última parcela é o que falta para completar o total. Pode ser maior ou menor que as outras.
3. As parcelas vencem uma vez por mês, sempre contadas a partir da **primeira** data: 31/01, 28/02, 31/03.
4. No fim, mostre a soma das parcelas, acumulada por você. Repetir o total digitado não vale como conferência.

## Exemplo

```
Total da compra (ex.: 342,10): 100,00
Total da compra: R$ 100,00
Número de parcelas (1 a 12): 3
Data da primeira parcela (ex.: 31/01/2027): 31/01/2027

 1   31/01/2027     R$ 33,33
 2   28/02/2027     R$ 33,33
 3   31/03/2027     R$ 33,34
Soma: R$ 100,00
```

## Como fazer

1. Escreva os passos no papel.
2. Comece pela pasta `inicial`. A primeira leitura já está pronta e serve de modelo.
3. Confira os casos de [testes/casos.md](testes/casos.md).

## Está pronto quando

- [ ] compila sem avisos;
- [ ] os casos de teste batem;
- [ ] a soma vem das parcelas, e não do total digitado;
- [ ] nenhuma resposta errada encerra o programa.

## Desafio

Digite 3 parcelas a partir de 31/12/9999. A data existe, mas não há mês seguinte no calendário do C#, e o programa para com erro. Recuse os anos acima de 2100, com uma mensagem própria.

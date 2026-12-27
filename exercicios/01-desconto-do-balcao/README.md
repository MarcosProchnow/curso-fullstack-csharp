# Exercício 01: Desconto do balcão

**Aula 14, nível 1.** Usa as aulas 7 a 13.

Crie o programa que o atendente usa para fechar uma conta. Ele lê o valor das peças, o valor da mão de obra e a forma de pagamento, e mostra a soma, o desconto e o total.

## Regras

O desconto depende da soma das peças com a mão de obra:

| Soma | Desconto |
|---|---|
| até R$ 499,99 | nenhum |
| de R$ 500,00 a R$ 999,99 | 5% |
| a partir de R$ 1.000,00 | 10% |

1. O desconto é arredondado para duas casas, e meio centavo sobe: 25,005 vira 25,01.
2. As formas de pagamento são 1 (Pix), 2 (Cartão) e 3 (Dinheiro). Outra opção mostra um aviso.
3. Abaixo de R$ 500,00, mostre quanto falta para o desconto de 5%. De R$ 500,00 a R$ 999,99, quanto falta para o de 10%. A partir de R$ 1.000,00, nenhum aviso.

## Exemplo

```
Valor das peças (ex.: 222,10): 380,10
Valor da mão de obra (ex.: 120,00): 120,00
1 - Pix
2 - Cartão
3 - Dinheiro
Pagamento: 2

Soma: R$ 500,10
Desconto: R$ 25,01
Total: R$ 475,09
Pagamento: Cartão
Falta para o desconto de 10%: R$ 499,90
```

## Como fazer

1. Comece pela pasta `inicial` e siga os comentários numerados.
2. Execute a cada parte pronta.
3. Confira os casos de [testes/casos.md](testes/casos.md).

## Está pronto quando

- [ ] compila sem avisos;
- [ ] os casos de teste batem, centavo por centavo;
- [ ] todo valor em dinheiro é `decimal`;
- [ ] uma forma de pagamento inválida recebe uma mensagem.

Digitar letras no lugar de um valor ainda encerra o programa com erro. A aula 15 resolve isso.

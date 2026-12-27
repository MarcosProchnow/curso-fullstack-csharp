# Exercício 03: Orçamento no terminal

**Aula 23, nível 3.** Usa as aulas 7 a 22.

Crie um programa que monta o orçamento de um cliente, com serviços e peças do catálogo da oficina.

## O menu

| Opção | O que faz |
|---|---|
| 1 | Adiciona um item: pede o código e a quantidade |
| 2 | Remove um item inteiro, pelo código |
| 3 | Mostra os itens, o subtotal, o desconto e o total |
| 0 | Encerra |

Depois de cada ação, o menu volta.

## O catálogo

| Código | Nome | Preço |
|---|---|---|
| SRV-OLEO | Troca de óleo | R$ 120,00 |
| SRV-FREIO | Revisão dos freios | R$ 280,00 |
| SRV-ALINHA | Alinhamento e balanceamento | R$ 150,00 |
| OLEO-5W30 | Óleo 5W30, 1 litro | R$ 45,90 |
| FILTRO-01 | Filtro de óleo | R$ 38,50 |
| PAST-D01 | Pastilha de freio dianteira | R$ 165,00 |

## Regras

1. O código vale em maiúsculas ou minúsculas. Se não existir no catálogo, o programa avisa e volta ao menu.
2. A quantidade é um número inteiro, de 1 a 99. Resposta inválida: o programa explica e pergunta de novo.
3. Adicionar um item que já está no orçamento soma as quantidades.
4. Remover um código que não está no orçamento mostra um aviso.
5. O desconto é o do exercício 01, calculado sobre o subtotal.
6. Orçamento vazio mostra um aviso, e não uma tabela com zeros.

## Como fazer

1. Comece pela pasta `inicial`. O catálogo e o menu já estão prontos.
2. Uma ordem que ajuda: mostrar, adicionar, validar, remover e, por fim, o desconto.
3. Confira a sequência de [testes/casos.md](testes/casos.md).

## Está pronto quando

- [ ] compila sem avisos;
- [ ] a sequência de testes bate;
- [ ] nenhuma digitação encerra o programa;
- [ ] cada opção do menu tem o seu método;
- [ ] todo valor em dinheiro é `decimal`.

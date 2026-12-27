# Casos de teste

São os 12 casos da página `conferir.html`, na ordem. Cada um começa com o quadro recém-aberto.

| Caso | O que acontece | Resultado esperado |
|---|---|---|
| 1 | abrir o quadro | quatro colunas: Aberta, Aprovada, Concluída e Cancelada |
| 2 | abrir o quadro | títulos `Aberta (2)`, `Aprovada (1)`, `Concluída (0)` e `Cancelada (0)` |
| 3 | abrir o quadro | `Nenhuma ordem aqui.` só em Concluída e Cancelada |
| 4 | olhar a ordem do José, que está aberta | botões para Aprovada e Cancelada |
| 5 | olhar a ordem da Ana, que está aprovada | botões para Concluída e Cancelada |
| 6 | mover o José para Aprovada | ele sai de Aberta e aparece em Aprovada, uma vez só |
| 7 | mover o José para Aprovada | os títulos viram `Aberta (1)` e `Aprovada (2)` |
| 8 | mover o José para Aprovada | a etiqueta diz Aprovada, e os botões são os de aprovada |
| 9 | mover a Ana para Concluída | nenhum botão de mover no cartão dela |
| 10 | cancelar o José e a Clara | `Aberta (0)`, com a frase da coluna vazia |
| 11 | mover o José e a Ana, um depois do outro | as duas mudanças valem, e nenhuma ordem some |
| 12 | mover e olhar a lista de exemplo | `ordensDeExemplo` continua igual |

O caso 12 é o de quem escreve `ordem.estado = ...` direto na ordem.

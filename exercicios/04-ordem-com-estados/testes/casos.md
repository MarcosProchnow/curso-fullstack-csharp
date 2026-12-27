# Casos de teste

São 19 casos. Os casos 1, 2, 3 e 5 já estão no `Program.cs`. Em toda recusa, o método lança uma exceção e nada muda na ordem.

| Caso | Ordem | O que acontece | Depois |
|---|---|---|---|
| 1 | aberta | nasce aberta | a ordem nova está Aberta |
| 2 | aberta | aceita incluir | continua Aberta, com 1 item |
| 3 | aberta | recusa aprovar sem itens | continua Aberta |
| 4 | aberta | aceita aprovar com itens | passa para Aprovada |
| 5 | aberta | recusa concluir | continua Aberta, com os mesmos itens |
| 6 | aberta | aceita cancelar com motivo | passa para Cancelada |
| 7 | aberta | recusa cancelar sem motivo | continua Aberta, com os mesmos itens |
| 8 | aprovada | recusa incluir | continua Aprovada, com os mesmos itens |
| 9 | aprovada | recusa aprovar de novo | continua Aprovada, com os mesmos itens |
| 10 | aprovada | aceita concluir | passa para Concluida |
| 11 | aprovada | aceita cancelar com motivo | passa para Cancelada |
| 12 | concluída | recusa incluir | continua Concluida, com os mesmos itens |
| 13 | concluída | recusa aprovar | continua Concluida, com os mesmos itens |
| 14 | concluída | recusa concluir | continua Concluida, com os mesmos itens |
| 15 | concluída | recusa cancelar | continua Concluida, com os mesmos itens |
| 16 | cancelada | recusa incluir | continua Cancelada, com os mesmos itens |
| 17 | cancelada | recusa aprovar | continua Cancelada, com os mesmos itens |
| 18 | cancelada | recusa concluir | continua Cancelada, com os mesmos itens |
| 19 | cancelada | recusa cancelar | continua Cancelada, com os mesmos itens |

A prova final: apague uma das suas regras e execute. Algum caso precisa falhar. Se nenhum falhar, falta um teste: escreva esse caso. Depois, desfaça a mudança.

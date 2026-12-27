# Casos de teste

São os 20 casos que o `conferir.cs` executa, na ordem.

| Caso | Pedido | Precisa acontecer |
|---|---|---|
| 1 | `GET /api/pecas` | 200, com `itens` e `total` |
| 2 | buscar uma peça que não existe | 404 |
| 3 | cadastrar | 201 |
| 4 | seguir o endereço que veio em `Location` | 200, com a mesma peça |
| 5 | cadastrar com o código `" t8-...-a "` | guardado em maiúsculas, sem espaços |
| 6 | preço 39,90 | volta 39,90 |
| 7 | estoque 6 e estoque mínimo 4 | voltam 6 e 4 |
| 8 | buscar por `oleo`, sem acento | acha a peça que tem `Óleo` no nome |
| 9 | buscar por parte do código | acha a peça |
| 10 | buscar um texto que ninguém tem | `total` 0 |
| 11 | pedir `tamanho=1` | 1 item, e o `total` continua contando todos |
| 12 | cadastrar o mesmo código em minúsculas | 409 |
| 13 | alterar o preço, com o mesmo código | 200 |
| 14 | buscar a peça alterada | o preço novo |
| 15 | alterar usando o código de outra peça | 409 |
| 16 | alterar uma peça que não existe | 404 |
| 17 | excluir | 204 |
| 18 | buscar a peça excluída | 404 |
| 19 | excluir de novo | 404 |
| 20 | 8 cadastros iguais ao mesmo tempo, em 10 rodadas | só 1 é gravado em cada rodada |

O caso 20 é o do índice único. Sem ele, os outros 19 passam, e o estoque fica com peças repetidas.

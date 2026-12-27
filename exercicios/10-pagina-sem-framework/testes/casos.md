# Casos de teste

São os 13 casos da página `conferir.html`, na ordem.

| Caso | O que acontece | Resultado esperado |
|---|---|---|
| 1 | abrir a página | os quatro clientes, na primeira coluna |
| 2 | abrir a página | o telefone de cada um, na segunda coluna |
| 3 | abrir a página | a situação não diz mais "Carregando" |
| 4 | digitar `ana` | só Ana Exemplo |
| 5 | digitar `JOSÉ` | só José Modelo |
| 6 | digitar `fict` | só Bruno Fictício: o texto pode estar no meio do nome |
| 7 | digitar `clara` com espaços nas pontas | só Clara Teste |
| 8 | digitar `zeca` | tabela vazia e a frase `Nenhum cliente encontrado.` |
| 9 | digitar `zeca` e apagar | os quatro voltam |
| 10 | receber outra lista, com dois clientes | aparecem esses dois |
| 11 | receber um nome com sinais de HTML | os sinais aparecem como texto |
| 12 | o servidor responde 404, com uma lista vazia | uma mensagem de falha, e não "Nenhum cliente encontrado." |
| 13 | o servidor não responde | uma mensagem de falha |

O caso 12 é o de quem esquece o `resposta.ok`. O `fetch` não reclama do 404, e a página diria que não há clientes.

A busca por `jose`, sem acento, não acha o José. Isso está certo: faz parte do desafio extra.

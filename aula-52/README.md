# Aula 52: O que é uma API

Leia um pedido e uma resposta HTTP, com o verbo, o endereço, o código e os dados em JSON.

## Comandos desta aula

```bash
curl -i http://example.com
curl -v http://localhost:5080/api/clientes/1
curl -i --json "@pedidos/marta.json" http://localhost:5080/api/clientes
curl -i -X DELETE http://localhost:5080/api/clientes/1
```

Só o primeiro comando funciona agora. Os outros usam a API, que você constrói nas próximas aulas.

## No Windows

- no PowerShell, escreva curl.exe no lugar de curl

## Arquivos da aula

- [aulas/modulo-05/52-pedido-e-resposta.txt](aulas/modulo-05/52-pedido-e-resposta.txt)
- [pedidos/marta.json](pedidos/marta.json)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

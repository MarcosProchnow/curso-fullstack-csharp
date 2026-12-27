# Aula 59: Alterar e excluir pela API

Altere com PUT, exclua com DELETE e veja por que o PUT pede a ficha inteira.

## Comandos desta aula

```bash
curl -i -X PUT --json "@pedidos/marta-nova.json" http://localhost:5080/api/clientes/6
curl -i -X DELETE http://localhost:5080/api/clientes/7
```

## No Windows

- no PowerShell, escreva curl.exe no lugar de curl

## Arquivos da aula

- [api/Rotas/ClientesRotas.cs](api/Rotas/ClientesRotas.cs)
- [pedidos/marta-nova.json](pedidos/marta-nova.json)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

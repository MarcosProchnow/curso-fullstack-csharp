# Aula 58: Cadastrar pela API

Receba um cliente em JSON, grave no banco e responda 201, com o endereço dele.

## Comandos desta aula

```bash
curl -i --json "@pedidos/marta.json" http://localhost:5080/api/clientes
curl http://localhost:5080/api/clientes/6
```

## No Windows

- no PowerShell, escreva curl.exe no lugar de curl, e mantenha as aspas em "@pedidos/marta.json"

## Arquivos da aula

- [api/Rotas/ClientesRotas.cs](api/Rotas/ClientesRotas.cs)
- [pedidos/sem-telefone.json](pedidos/sem-telefone.json)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

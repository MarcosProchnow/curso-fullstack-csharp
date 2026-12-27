# Aula 56: Listar e buscar por código

Separe as rotas de clientes em um arquivo, busque pelo código e responda 404 quando não existe.

## Comandos desta aula

```bash
curl http://localhost:5080/api/clientes
curl -i http://localhost:5080/api/clientes/2
curl -i http://localhost:5080/api/clientes/99
```

## No Windows

- no PowerShell, escreva curl.exe no lugar de curl

## Arquivos da aula

- [api/Program.cs](api/Program.cs)
- [api/Rotas/ClientesRotas.cs](api/Rotas/ClientesRotas.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

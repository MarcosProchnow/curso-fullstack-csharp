# Aula 65: Serviços e injeção de dependência

Tire a regra de dentro da rota e entenda quem cria as classes que você pede nos parênteses.

## Comandos desta aula

```bash
curl -i --json "@pedidos/ordem.json" http://localhost:5080/api/ordens
curl http://localhost:5080/api/ordens/1
curl http://localhost:5080/api/veiculos/1 -X DELETE
```

## No Windows

- no PowerShell, escreva curl.exe no lugar de curl

## Arquivos da aula

- [api/Program.cs](api/Program.cs)
- [api/Regras/GerenciadorDeOrdens.cs](api/Regras/GerenciadorDeOrdens.cs)
- [api/Rotas/OrdensRotas.cs](api/Rotas/OrdensRotas.cs)
- [api/Rotas/VeiculosRotas.cs](api/Rotas/VeiculosRotas.cs)
- [pedidos/ordem.json](pedidos/ordem.json)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

# Aula 61: DTO: o que entra e o que sai

Separe o que entra e o que sai da API com DTOs, para ninguém preencher campo que não deve.

## Comandos desta aula

```bash
curl -i --json "@pedidos/com-id.json" http://localhost:5080/api/clientes
dotnet run 08-api-de-pecas/testes/conferir.cs
```

## No Windows

- no PowerShell, escreva curl.exe no lugar de curl

## Antes de copiar

O arquivo `api/Rotas/PecasRotas.cs` não está nesta pasta, porque é a resposta do [exercício 08](../exercicios/08-api-de-pecas/README.md). Faça no seu as mesmas mudanças de `ClientesRotas.cs`: `DadosPeca` entra, `PecaResposta` sai, e a conferência do código repetido fica em um método só.

## Arquivos da aula

- [api/Rotas/ClientesRotas.cs](api/Rotas/ClientesRotas.cs)
- [pedidos/com-id.json](pedidos/com-id.json)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

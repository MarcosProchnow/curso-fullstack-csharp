# Aula 62: Validar o que chega

Confira os dados antes de gravar e responda com o nome do campo e uma frase em português.

## Comandos desta aula

```bash
curl -i --json "@pedidos/ruim.json" http://localhost:5080/api/clientes
curl "http://localhost:5080/api/clientes?tamanho=1000"
```

## No Windows

- no PowerShell, escreva curl.exe no lugar de curl

## Antes de copiar

O `api/Rotas/PecasRotas.cs` é a resposta do [exercício 08](../exercicios/08-api-de-pecas/README.md) e não está aqui. No seu, ponha as etiquetas em `DadosPeca`, como em `ClientesRotas.cs`, e a interrogação nos números, para o campo esquecido não virar zero.

## Arquivos da aula

- [api/Program.cs](api/Program.cs)
- [api/Rotas/ClientesRotas.cs](api/Rotas/ClientesRotas.cs)
- [api/Rotas/Validacao.cs](api/Rotas/Validacao.cs)
- [pedidos/ruim.json](pedidos/ruim.json)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

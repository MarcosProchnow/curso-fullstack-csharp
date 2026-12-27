# Exercício 08: API de peças

**Aula 60, nível 3.** Usa as aulas 52 a 59.

Crie o cadastro completo de peças, no mesmo molde de clientes. A peça tem código, nome, preço, estoque e estoque mínimo.

## As rotas

| Pedido | O que faz | Resposta |
|---|---|---|
| `GET /api/pecas` | lista em páginas, com `busca`, `pagina` e `tamanho` | 200 |
| `GET /api/pecas/{id}` | devolve uma peça | 200 ou 404 |
| `POST /api/pecas` | cadastra | 201, com o endereço da peça, ou 409 |
| `PUT /api/pecas/{id}` | altera a ficha inteira | 200, 404 ou 409 |
| `DELETE /api/pecas/{id}` | exclui | 204 ou 404 |

No JSON, os nomes são `codigo`, `nome`, `preco`, `estoque` e `estoqueMinimo`.

## Regras

1. A busca procura por parte do nome **ou** do código. No nome, acento não conta: `oleo` acha `Óleo`.
2. O código é guardado em maiúsculas, sem espaços nas pontas.
3. Código repetido é recusado com 409, no cadastro e na alteração. Salvar a peça com o próprio código continua valendo.
4. O banco também recusa o código repetido, com um índice único.
5. O preço é `decimal`, com duas casas.

## Como fazer

1. Ponha a pasta `08-api-de-pecas` dentro da pasta `oficina`.
2. Continue o seu projeto da aula 59. Se ele se perdeu, use a pasta `inicial`: ela tem a API como ficou naquela aula. Copie o conteúdo de `inicial/api` para a sua pasta `api` e guarde de novo a ligação com o banco, como na aula 54.
3. Siga esta ordem: a classe, o `Banco`, a migração `Pecas` e as rotas, uma de cada vez.
4. Com a API ligada, abra outro terminal na pasta `oficina` e confira:

```
dotnet run 08-api-de-pecas/testes/conferir.cs
```

O programa confere os 20 casos de [testes/casos.md](testes/casos.md). Ele cria peças que começam com `T8-` e apaga no fim. No começo, 1 de 20 já passa: é o que espera um 404.

## Está pronto quando

- [ ] os 20 casos dão ok;
- [ ] a migração cria o índice único do código;
- [ ] o cadastro de clientes continua funcionando;
- [ ] você sabe explicar por que a pergunta (`AnyAsync`) não basta sem o índice.

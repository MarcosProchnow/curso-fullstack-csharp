# Aula 116: Login: exigir em todas as rotas

Feche todas as rotas de uma vez, abra só as três exceções e trate a sessão vencida na tela.

## As duas linhas que fecham a casa, em api/Program.cs

```
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
```

**Prove pelo terminal, sem cookie:** a resposta precisa ser 401.

```
curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5080/api/clientes
```

No Windows, use curl.exe no lugar de curl.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [api/Program.cs](api/Program.cs)
- [api/Rotas/SessaoRotas.cs](api/Rotas/SessaoRotas.cs)
- [oficina-web/src/App.tsx](oficina-web/src/App.tsx)
- [oficina-web/src/api.ts](oficina-web/src/api.ts)
- [oficina-web/src/sessao.ts](oficina-web/src/sessao.ts)
- [oficina-web/src/telas.test.tsx](oficina-web/src/telas.test.tsx)
- [oficina-web/src/telas/Entrar.tsx](oficina-web/src/telas/Entrar.tsx)
- [testes/AcessoTestes.cs](testes/AcessoTestes.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

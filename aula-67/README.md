# Aula 67: Testes da API com banco de verdade

Teste a API de ponta a ponta, com um SQL Server de verdade e um banco criado só para os testes.

## Comandos desta aula

```bash
chmod +x testar.sh
./testar.sh
```

## No Windows

- não use o testar.sh
- `$env:OFICINA_TESTES_SQL = "Server=localhost;Integrated Security=true;TrustServerCertificate=true"`
- `dotnet test --project testes`

Cuidado: os testes apagam as tabelas do banco deles antes de cada caso. Nunca aponte a variável para o servidor de um cliente.

## Antes de copiar

Os testes de `CadastrosTestes.cs` também conferem as peças: eles usam a sua API do [exercício 08](../exercicios/08-api-de-pecas/README.md).

## Arquivos da aula

- [api/Program.cs](api/Program.cs)
- [api/Rotas/ClientesRotas.cs](api/Rotas/ClientesRotas.cs)
- [testar.sh](testar.sh)
- [testes/ApiDeTeste.cs](testes/ApiDeTeste.cs)
- [testes/CadastrosTestes.cs](testes/CadastrosTestes.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

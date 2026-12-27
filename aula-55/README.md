# Aula 55: Migrações: o banco acompanha o código

Crie o banco do sistema com migrações, a partir das classes.

## Comandos desta aula

```bash
dotnet new tool-manifest
dotnet tool install dotnet-ef --version 10.0.16
dotnet add api package Microsoft.EntityFrameworkCore.Design --version 10.0.16
source .env
dotnet user-secrets set "ConnectionStrings:Oficina" "Server=localhost,14330;Database=Oficina;User Id=sa;Password=$SENHA_BANCO;TrustServerCertificate=true" --project api
dotnet ef migrations add Clientes --project api --output-dir Dados/Migracoes
dotnet ef database update --project api
sqlcmd --ascii -i copiar-clientes.sql
```

## No Windows

- a ligação com o banco novo: dotnet user-secrets set "ConnectionStrings:Oficina" "Server=localhost;Database=Oficina;Integrated Security=true;TrustServerCertificate=true" --project api

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [copiar-clientes.sql](copiar-clientes.sql)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

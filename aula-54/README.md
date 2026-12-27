# Aula 54: Entity Framework: ligar classe e tabela

Ligue uma classe a uma tabela do SQL Server com o Entity Framework Core.

## Comandos desta aula

```bash
dotnet add api package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16
dotnet user-secrets init --id oficina-modelo --project api
source .env
dotnet user-secrets set "ConnectionStrings:Oficina" "Server=localhost,14330;Database=OficinaEstudo;User Id=sa;Password=$SENHA_BANCO;TrustServerCertificate=true" --project api
```

## No Windows

- não use o source .env
- guarde esta ligação, que usa o seu usuário do Windows: dotnet user-secrets set "ConnectionStrings:Oficina" "Server=localhost;Database=OficinaEstudo;Integrated Security=true;TrustServerCertificate=true" --project api
- no PowerShell, escreva curl.exe no lugar de curl

TrustServerCertificate só serve para o banco do seu computador.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dominio/Cadastros.cs](api/Dominio/Cadastros.cs)
- [api/Program.cs](api/Program.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

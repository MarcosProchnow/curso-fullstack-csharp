# Aula 53: Primeira rota no ar

Crie um projeto com ASP.NET Core, ponha a primeira rota no ar e leia a resposta em JSON.

## Comandos desta aula

```bash
dotnet new web -n Oficina.Api -o api --no-https
cd api
dotnet run
curl -i http://localhost:5080/api/saude
```

## No Windows

- no PowerShell, escreva curl.exe no lugar de curl

Para desligar a API: Ctrl+C, no terminal em que ela está ligada.

## Arquivos da aula

- [.gitignore](.gitignore)
- [api/Program.cs](api/Program.cs)
- [api/Properties/launchSettings.json](api/Properties/launchSettings.json)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

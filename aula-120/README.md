# Aula 120: A consulta lenta

Crie 300 mil ordens inventadas, meça a consulta do faturamento, crie um índice e meça de novo.

## Use sempre um banco separado

```
sqlcmd -Q "CREATE DATABASE OficinaMedicao"
dotnet ef migrations script --idempotent --project api -o ../medicao.sql
sqlcmd -b -d OficinaMedicao -i ../medicao.sql
sqlcmd --ascii -b -d OficinaMedicao -i banco/gerar-ordens.sql
sqlcmd --ascii -b -d OficinaMedicao -i banco/medir-indice.sql
```

## A migração você gera, na raiz do projeto, com a API desligada

```
dotnet ef migrations add IndiceDoFaturamento --project api --output-dir Dados/Migracoes
dotnet ef database update --project api
```

**No fim, apague o banco de medição.** Leia o nome duas vezes: este comando não tem volta.

```
sqlcmd -Q "DROP DATABASE OficinaMedicao"
```

As medidas do vídeo foram feitas em um Mac com chip Apple, onde o SQL Server roda por tradução (Rosetta), sem suporte da Microsoft. O tempo muda de um computador para outro. As páginas lidas são a melhor comparação.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [banco/gerar-ordens.sql](banco/gerar-ordens.sql)
- [banco/medir-indice.sql](banco/medir-indice.sql)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

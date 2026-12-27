# Aula 109: Aprovação: API

Registre quem autorizou, por onde e quando, e deixe só uma aprovação valer quando duas chegam juntas.

## A migração você gera, na raiz do projeto, com a API desligada

```
dotnet ef migrations add Aprovacao --project api --output-dir Dados/Migracoes
dotnet ef database update --project api
```

**Não tem o Claude Code?** Dá para acompanhar: o plano aparece no vídeo, e o código está nesta pasta.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dominio/Ordem.cs](api/Dominio/Ordem.cs)
- [api/Regras/GerenciadorDeOrdens.cs](api/Regras/GerenciadorDeOrdens.cs)
- [api/Rotas/OrdensRotas.cs](api/Rotas/OrdensRotas.cs)
- [api/Rotas/TratadorDeErros.cs](api/Rotas/TratadorDeErros.cs)
- [testes/OrdensTestes.cs](testes/OrdensTestes.cs)
- [testes/RegrasTestes.cs](testes/RegrasTestes.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

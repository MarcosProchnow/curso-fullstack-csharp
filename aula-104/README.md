# Aula 104: Modelo de dados do sistema

Crie a tabela de itens da ordem e entenda por que o preço é copiado, e não buscado.

## A migração você gera, na raiz do projeto, com a API desligada

```
dotnet ef migrations add Orcamento --project api --output-dir Dados/Migracoes
dotnet ef database update --project api
```

Leia a migração antes de aplicar. Ela é o que vai acontecer com o seu banco.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dominio/Ordem.cs](api/Dominio/Ordem.cs)
- [docs/modelo-de-dados.md](docs/modelo-de-dados.md)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

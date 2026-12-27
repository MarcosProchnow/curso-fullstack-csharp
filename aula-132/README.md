# Aula 132: Agenda: a chegada do carro

Faça a chegada do carro abrir a ordem de serviço, uma única vez, sem digitar nada de novo.

## A migração você gera, na raiz do projeto, com a API desligada

```
dotnet ef migrations add ChegadaDoCarro --project api --output-dir Dados/Migracoes
dotnet ef database update --project api
```

## Só os testes da chegada

```
./testar.sh --filter-method "*chegada*"
```

**Um defeito foi colocado de propósito** nesta aula, para mostrar o teste que percebe. Desfaça com git restore, como no vídeo.

No Windows, use os comandos da aula 67 no lugar do ./testar.sh.

**Não tem o Claude Code?** Dá para acompanhar: o plano aparece no vídeo, e o código está nesta pasta.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dominio/Agendamento.cs](api/Dominio/Agendamento.cs)
- [api/Regras/Agenda.cs](api/Regras/Agenda.cs)
- [api/Rotas/AgendaRotas.cs](api/Rotas/AgendaRotas.cs)
- [docs/modelo-de-dados.md](docs/modelo-de-dados.md)
- [docs/requisitos.md](docs/requisitos.md)
- [testes/AgendaTestes.cs](testes/AgendaTestes.cs)

Esta aula faz parte do módulo extra, na Udemy: https://www.udemy.com/course/full-stack-com-c-sql-server-react-e-ia-sistema-completo/?referralCode=FAB107065705E959DFB5

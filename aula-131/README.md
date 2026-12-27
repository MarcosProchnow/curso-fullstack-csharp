# Aula 131: Agenda: API

Marque horários com no máximo dois carros por hora, mesmo quando os pedidos chegam juntos.

Copie primeiro o docs/requisitos.md: a regra vem antes do código.

## A migração você gera, na raiz do projeto, com a API desligada

```
dotnet ef migrations add Agenda --project api --output-dir Dados/Migracoes
dotnet ef database update --project api
```

**Antes de aplicar, procure na migração:** unique: true e o filtro que deixa os cancelados de fora.

**Três pedidos ao mesmo tempo, no Mac e no Linux.** Troque a data do arquivo pedidos/agendamento.json por um dia útil da sua semana que vem:

```
seq 3 | xargs -P 3 -I{} curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5080/api/agenda -b ../atendente.txt --json "@pedidos/agendamento.json"
```

A agenda não conhece feriados.

No Windows, use os comandos da aula 67 no lugar do ./testar.sh.

**Não tem o Claude Code?** Dá para acompanhar: o plano aparece no vídeo, e o código está nesta pasta.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dominio/Agendamento.cs](api/Dominio/Agendamento.cs)
- [api/Dominio/Relogio.cs](api/Dominio/Relogio.cs)
- [api/Program.cs](api/Program.cs)
- [api/Regras/Agenda.cs](api/Regras/Agenda.cs)
- [api/Rotas/AgendaRotas.cs](api/Rotas/AgendaRotas.cs)
- [api/Rotas/VeiculosRotas.cs](api/Rotas/VeiculosRotas.cs)
- [docs/modelo-de-dados.md](docs/modelo-de-dados.md)
- [docs/requisitos.md](docs/requisitos.md)
- [testes/AgendaTestes.cs](testes/AgendaTestes.cs)
- [testes/ApiDeTeste.cs](testes/ApiDeTeste.cs)

Esta aula faz parte do módulo extra, na Udemy: https://www.udemy.com/course/full-stack-com-c-sql-server-react-e-ia-sistema-completo/?referralCode=FAB107065705E959DFB5

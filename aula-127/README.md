# Aula 127: Usuários: API

Crie, altere e desative usuários pela API, e encerre na hora a sessão de quem perdeu o acesso.

Copie primeiro o docs/requisitos.md: a regra vem antes do código.

## A migração você gera, na raiz do projeto, com a API desligada

```
dotnet ef migrations add AcessoDosUsuarios --project api --output-dir Dados/Migracoes
dotnet ef database update --project api
```

**Antes de aplicar, confira:** na coluna Ativo, o valor padrão precisa ser true. Com false, ninguém mais entra no sistema.

Depois desta aula, quem já estava no sistema precisa entrar de novo. É o esperado: o cookie antigo não tem a versão da sessão.

No Windows, use os comandos da aula 67 no lugar do ./testar.sh.

**Não tem o Claude Code?** Dá para acompanhar: o plano aparece no vídeo, e o código está nesta pasta.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dominio/Cadastros.cs](api/Dominio/Cadastros.cs)
- [api/Program.cs](api/Program.cs)
- [api/Regras/Acesso.cs](api/Regras/Acesso.cs)
- [api/Regras/Equipe.cs](api/Regras/Equipe.cs)
- [api/Rotas/SessaoRotas.cs](api/Rotas/SessaoRotas.cs)
- [api/Rotas/UsuariosRotas.cs](api/Rotas/UsuariosRotas.cs)
- [api/Rotas/Validacao.cs](api/Rotas/Validacao.cs)
- [docs/modelo-de-dados.md](docs/modelo-de-dados.md)
- [docs/requisitos.md](docs/requisitos.md)
- [testes/ApiDeTeste.cs](testes/ApiDeTeste.cs)
- [testes/MigracoesTestes.cs](testes/MigracoesTestes.cs)
- [testes/UsuariosTestes.cs](testes/UsuariosTestes.cs)

Esta aula faz parte do módulo extra, na Udemy: https://www.udemy.com/course/full-stack-com-c-sql-server-react-e-ia-sistema-completo/?referralCode=FAB107065705E959DFB5

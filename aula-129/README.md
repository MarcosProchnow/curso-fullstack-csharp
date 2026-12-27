# Aula 129: Histórico do estoque: API

Registre cada mudança do estoque com quem, quando e por quê, na mesma transação do número.

Copie primeiro o docs/requisitos.md: a regra vem antes do código.

## A migração você gera, na raiz do projeto, com a API desligada

```
dotnet ef migrations add HistoricoDoEstoque --project api --output-dir Dados/Migracoes
dotnet ef database update --project api
```

## Antes de aplicar, acrescente o saldo inicial no fim do método Up da migração

```
migrationBuilder.Sql("""
    INSERT INTO MovimentosDeEstoque (PecaId, Tipo, Quantidade, SaldoDepois, Quando)
    SELECT Id, 'SaldoInicial', Estoque, Estoque, SYSDATETIMEOFFSET() FROM Pecas WHERE Estoque > 0;
    """);
```

**Um teste antigo vai falhar, e é de propósito.** Em testes/CadastrosTestes.cs, a peça que será excluída passa a nascer com estoque zero: CriarPecaAsync(estoque: 0).

Em um sistema em uso, faça uma cópia do banco antes de atualizar.

No Windows, use os comandos da aula 67 no lugar do ./testar.sh.

**Não tem o Claude Code?** Dá para acompanhar: o plano aparece no vídeo, e o código está nesta pasta.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dados/Exemplos.cs](api/Dados/Exemplos.cs)
- [api/Dados/Instalacao.cs](api/Dados/Instalacao.cs)
- [api/Dominio/MovimentoDeEstoque.cs](api/Dominio/MovimentoDeEstoque.cs)
- [api/Program.cs](api/Program.cs)
- [api/Regras/ControleDeEstoque.cs](api/Regras/ControleDeEstoque.cs)
- [api/Regras/GerenciadorDeOrdens.cs](api/Regras/GerenciadorDeOrdens.cs)
- [api/Rotas/OrdensRotas.cs](api/Rotas/OrdensRotas.cs)
- [api/Rotas/PecasRotas.cs](api/Rotas/PecasRotas.cs)
- [api/Rotas/SessaoRotas.cs](api/Rotas/SessaoRotas.cs)
- [docs/modelo-de-dados.md](docs/modelo-de-dados.md)
- [docs/requisitos.md](docs/requisitos.md)
- [testes/ApiDeTeste.cs](testes/ApiDeTeste.cs)
- [testes/CadastrosTestes.cs](testes/CadastrosTestes.cs)
- [testes/HistoricoTestes.cs](testes/HistoricoTestes.cs)
- [testes/MigracoesTestes.cs](testes/MigracoesTestes.cs)

Esta aula faz parte do módulo extra, na Udemy: https://www.udemy.com/course/full-stack-com-c-sql-server-react-e-ia-sistema-completo/?referralCode=FAB107065705E959DFB5

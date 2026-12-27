# Aula 117: Perfis: atendente e gerente

Separe o que é do gerente, impeça no servidor e registre quem lançou cada aprovação.

## A migração você gera, na raiz do projeto, com a API desligada

```
dotnet ef migrations add QuemAprovou --project api --output-dir Dados/Migracoes
dotnet ef database update --project api
```

**401 e 403:** o primeiro quer dizer que a API não sabe quem é você. O segundo, que sabe, e você não pode.

**Um defeito foi colocado de propósito** nesta aula, para mostrar o teste que percebe. Desfaça com git restore, como no vídeo.

**Sobre o comando da revisão:** no vídeo, a licença é Bash(git diff *). Para repetir em casa, prefira Bash(git diff), sem o asterisco: com a opção --output, o git diff grava um arquivo.

No Windows, use os comandos da aula 67 no lugar do ./testar.sh.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [CLAUDE.md](CLAUDE.md)
- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dominio/Erros.cs](api/Dominio/Erros.cs)
- [api/Dominio/Ordem.cs](api/Dominio/Ordem.cs)
- [api/Program.cs](api/Program.cs)
- [api/Regras/GerenciadorDeOrdens.cs](api/Regras/GerenciadorDeOrdens.cs)
- [api/Rotas/OrdensRotas.cs](api/Rotas/OrdensRotas.cs)
- [api/Rotas/PecasRotas.cs](api/Rotas/PecasRotas.cs)
- [api/Rotas/ServicosRotas.cs](api/Rotas/ServicosRotas.cs)
- [api/Rotas/SessaoRotas.cs](api/Rotas/SessaoRotas.cs)
- [api/Rotas/TratadorDeErros.cs](api/Rotas/TratadorDeErros.cs)
- [oficina-web/src/App.tsx](oficina-web/src/App.tsx)
- [oficina-web/src/componentes/Cadastro.tsx](oficina-web/src/componentes/Cadastro.tsx)
- [oficina-web/src/sessao.ts](oficina-web/src/sessao.ts)
- [oficina-web/src/telas.test.tsx](oficina-web/src/telas.test.tsx)
- [oficina-web/src/telas/Cadastros.tsx](oficina-web/src/telas/Cadastros.tsx)
- [oficina-web/src/telas/DetalheDaOrdem.tsx](oficina-web/src/telas/DetalheDaOrdem.tsx)
- [oficina-web/src/testes.apoio.tsx](oficina-web/src/testes.apoio.tsx)
- [oficina-web/src/tipos.ts](oficina-web/src/tipos.ts)
- [testes/AcessoTestes.cs](testes/AcessoTestes.cs)
- [testes/ApiDeTeste.cs](testes/ApiDeTeste.cs)
- [testes/CadastrosTestes.cs](testes/CadastrosTestes.cs)
- [testes/OrdensTestes.cs](testes/OrdensTestes.cs)
- [testes/RegrasTestes.cs](testes/RegrasTestes.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

# Aula 134: Fotos do veículo: API

Receba fotos do carro na API, conferindo o conteúdo do arquivo, e não o nome.

Copie primeiro o docs/requisitos.md: a regra vem antes do código.

## A migração você gera, na raiz do projeto, com a API desligada

```
dotnet ef migrations add FotosDaOrdem --project api --output-dir Dados/Migracoes
dotnet ef database update --project api
```

As imagens da pasta fotos são desenhos feitos para o curso, com placa inventada.

**O que esta conferência não garante:** um começo certo não prova que o resto do arquivo é inofensivo. Este sistema não tem antivírus.

No Windows, use os comandos da aula 67 no lugar do ./testar.sh.

**Não tem o Claude Code?** Dá para acompanhar: o plano aparece no vídeo, e o código está nesta pasta.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Antes de copiar

A pasta `fotos` não vai dentro da `oficina`: ela fica do lado de fora, ao lado dela.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dominio/FotoDaOrdem.cs](api/Dominio/FotoDaOrdem.cs)
- [api/Program.cs](api/Program.cs)
- [api/Regras/Fotos.cs](api/Regras/Fotos.cs)
- [api/Rotas/FotosRotas.cs](api/Rotas/FotosRotas.cs)
- [docs/modelo-de-dados.md](docs/modelo-de-dados.md)
- [docs/requisitos.md](docs/requisitos.md)
- [fotos/gol.jpg](fotos/gol.jpg)
- [fotos/leia-me.txt](fotos/leia-me.txt)
- [fotos/painel.jpg](fotos/painel.jpg)
- [testes/FotosTestes.cs](testes/FotosTestes.cs)

Esta aula faz parte do módulo extra, na Udemy: https://www.udemy.com/course/full-stack-com-c-sql-server-react-e-ia-sistema-completo/?referralCode=FAB107065705E959DFB5

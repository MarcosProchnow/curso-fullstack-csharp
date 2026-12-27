# Aula 105: Orçamento: itens na API

Inclua, altere e remova itens do orçamento pela API, com as regras dentro da ordem.

## Para conferir

```bash
./testar.sh
```

No Windows, use os comandos da aula 67 no lugar do ./testar.sh.

**Não tem o Claude Code?** Dá para acompanhar: o plano aparece no vídeo, e o código está nesta pasta.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Antes de copiar

O `api/Rotas/OrdensRotas.cs` desta pasta já traz a correção do [exercício 13](../exercicios/13-revisao-de-proposta/README.md). Se ainda não fez, faça antes de olhar.

O projeto também usa o `api/Dominio/Garantia.cs`, que nasce naquele exercício. Ele não está nesta pasta: use o seu, já corrigido.

## Arquivos da aula

- [api/Dominio/Ordem.cs](api/Dominio/Ordem.cs)
- [api/Regras/GerenciadorDeOrdens.cs](api/Regras/GerenciadorDeOrdens.cs)
- [api/Rotas/OrdensRotas.cs](api/Rotas/OrdensRotas.cs)
- [api/Rotas/PecasRotas.cs](api/Rotas/PecasRotas.cs)
- [api/Rotas/ServicosRotas.cs](api/Rotas/ServicosRotas.cs)
- [testes/ApiDeTeste.cs](testes/ApiDeTeste.cs)
- [testes/CadastrosTestes.cs](testes/CadastrosTestes.cs)
- [testes/OrdensTestes.cs](testes/OrdensTestes.cs)
- [testes/RegrasTestes.cs](testes/RegrasTestes.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

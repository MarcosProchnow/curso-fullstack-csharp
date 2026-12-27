# Aula 99: Revisar cada mudança

Leia o diff com um método, ache o que ninguém pediu e recuse só essa parte. O sistema ganha busca e páginas.

**A proposta desta aula é uma simulação:** duas mudanças foram plantadas de propósito, para todos treinarem com o mesmo código.

## Comandos desta aula

```
git apply ../proposta-simulada.patch
git status --short
git diff api
git restore api/Rotas/Pagina.cs
git diff oficina-web/src/telas.test.tsx
```

## A ordem da leitura

- a lista de arquivos
- o que está fora do pedido
- os testes: linha a menos é alerta
- o código, do risco maior para o menor
- executar e olhar a tela

## Antes de copiar

Deixe o arquivo `proposta-simulada.patch` na pasta de cima da `oficina`. Os outros arquivos mostram como o projeto fica no fim da aula, já sem a parte recusada. Se preferir copiar em vez de aplicar a proposta, apague `SelecaoDeCliente.tsx` e `Tabela.tsx`, da pasta `componentes`: ninguém mais usa os dois.

## Arquivos da aula

- [oficina-web/src/api.ts](oficina-web/src/api.ts)
- [oficina-web/src/componentes/Basicos.tsx](oficina-web/src/componentes/Basicos.tsx)
- [oficina-web/src/componentes/Cadastro.tsx](oficina-web/src/componentes/Cadastro.tsx)
- [oficina-web/src/componentes/CaixaDeBusca.tsx](oficina-web/src/componentes/CaixaDeBusca.tsx)
- [oficina-web/src/componentes/Escolha.tsx](oficina-web/src/componentes/Escolha.tsx)
- [oficina-web/src/estilo.css](oficina-web/src/estilo.css)
- [oficina-web/src/telas.test.tsx](oficina-web/src/telas.test.tsx)
- [oficina-web/src/telas/Cadastros.tsx](oficina-web/src/telas/Cadastros.tsx)
- [oficina-web/src/telas/Ordens.tsx](oficina-web/src/telas/Ordens.tsx)
- [proposta-simulada.patch](proposta-simulada.patch)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

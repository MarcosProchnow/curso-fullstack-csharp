# Aula 98: Planejar antes de mudar

Peça um plano antes do código, corrija o plano e só então autorize. O sistema ganha editar e excluir nos quatro cadastros.

## Depois, apague os formulários e as telas antigas

```
git rm -q "oficina-web/src/componentes/FormularioDe*.tsx"
git rm -q oficina-web/src/telas/Clientes.tsx oficina-web/src/telas/Veiculos.tsx oficina-web/src/telas/Servicos.tsx oficina-web/src/telas/Pecas.tsx
```

## Para conferir, na raiz do projeto

```
npm test --prefix oficina-web
npm run build --prefix oficina-web
```

## As cinco perguntas para um plano

- Resolve o que eu pedi, e só isso?
- Que arquivos mudam, e quais somem?
- O que acontece quando dá errado?
- Que teste prova que ficou pronto?
- Instala alguma coisa nova?

**O modo de planejar não é uma trava:** ele não edita antes do seu sim, mas um comando de investigação ainda pode mudar alguma coisa. No fim, confira com git status.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Antes de copiar

A partir desta aula, o código do sistema já contém o que os exercícios 08, 09 e 12 pedem, porque o projeto continua em cima deles. Se ainda não fez esses exercícios, faça antes de olhar.

## Arquivos da aula

- [oficina-web/src/App.tsx](oficina-web/src/App.tsx)
- [oficina-web/src/componentes/Cadastro.tsx](oficina-web/src/componentes/Cadastro.tsx)
- [oficina-web/src/estilo.css](oficina-web/src/estilo.css)
- [oficina-web/src/formatos.ts](oficina-web/src/formatos.ts)
- [oficina-web/src/telas.test.tsx](oficina-web/src/telas.test.tsx)
- [oficina-web/src/telas/Cadastros.tsx](oficina-web/src/telas/Cadastros.tsx)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

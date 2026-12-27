# Exercício 11: Quadro de ordens

**Aula 82, nível 3.** Usa as aulas 77 a 81.

A lista de ordens vira um quadro, com uma coluna para cada estado. O atendente clica em um botão, e a ordem muda de coluna. Os dados são os de `src/ordensDeExemplo.ts`, sem API: ao recarregar a página, tudo volta ao começo.

## O que o quadro precisa fazer

1. Mostrar quatro colunas, nesta ordem: Aberta, Aprovada, Concluída e Cancelada.
2. Mostrar no título de cada coluna o nome e a quantidade, como em `Aberta (2)`.
3. Mostrar `Nenhuma ordem aqui.` na coluna que não tem ordem.
4. Dar a cada ordem um botão para cada mudança permitida:

| Estado | Botões |
|---|---|
| Aberta | `Mover para Aprovada` e `Mover para Cancelada` |
| Aprovada | `Mover para Concluída` e `Mover para Cancelada` |
| Concluída | nenhum |
| Cancelada | nenhum |

5. Ao clicar, passar a ordem para a outra coluna. Os números e a etiqueta do cartão acompanham.
6. Não mudar a lista de `ordensDeExemplo.ts`. Crie sempre uma lista nova.

## Os nomes que a conferência procura

- O componente se chama `QuadroDeOrdens` e fica em `src/componentes/QuadroDeOrdens.tsx`.
- Cada coluna é uma `section` com o nome no `aria-label`, e o título é um `h2`:

```tsx
<section className="folha" aria-label="Aberta">
  <h2>Aberta (2)</h2>
</section>
```

- Dentro da coluna, use o `CartaoDaOrdem` que você já tem.
- As classes `quadro` (em volta das colunas) e `botoes` (em volta dos botões) já estão no `estilo.css` da aula 77.

## Uma peça nova: Record

`Record<Estado, string>` é um objeto que tem **todos** os estados como nome e um texto para cada um. Se faltar um, o TypeScript avisa.

```ts
const nomes: Record<Estado, string> = {
  Aberta: 'Aberta',
  Aprovada: 'Aprovada',
  Concluida: 'Concluída',
  Cancelada: 'Cancelada',
}

nomes['Concluida'] // 'Concluída'
```

O mesmo serve para as mudanças permitidas, com uma lista no lugar do texto: `Record<Estado, Estado[]>`.

## Como fazer

1. Ponha a pasta `11-quadro-de-ordens` dentro da pasta `oficina`.
2. Continue o seu projeto da aula 81. Se ele se perdeu, use a pasta `inicial`: ela tem o `oficina-web` como ficou naquela aula. Depois de copiar, execute `npm install` dentro dele.
3. Copie `testes/conferir.html` e `testes/conferir.tsx` para dentro de `oficina-web`, ao lado do `index.html`.
4. Com `npm run dev` ligado, abra `http://localhost:5173` para usar o quadro e `http://localhost:5173/conferir.html` para conferir os 12 casos de [testes/casos.md](testes/casos.md).
5. No `App.tsx`, troque a `ListaDeOrdens` pelo `QuadroDeOrdens`.

## Está pronto quando

- [ ] os 12 casos dão ok;
- [ ] `npm run build` termina sem erros;
- [ ] `ordensDeExemplo.ts` continua como estava;
- [ ] você sabe explicar cada linha.

## Desafio extra

Mostre acima do quadro quantas ordens ainda não terminaram, como em `2 ordens em andamento`. Aberta e aprovada contam. Dica: você não precisa de mais nenhum estado.

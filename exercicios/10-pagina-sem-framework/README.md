# Exercício 10: Página de clientes sem framework

**Aula 75, nível 2.** Usa as aulas 69 a 74.

O atendente quer achar um cliente digitando parte do nome. A página já existe, com o campo e a tabela vazia. Falta o programa: escreva o arquivo `inicial/script.js`.

## O que a página precisa fazer

1. Mostrar os clientes do arquivo `clientes.json`, com nome e telefone.
2. Filtrar por parte do nome a cada letra digitada, sem diferenciar maiúsculas e sem contar espaços nas pontas.
3. Se ninguém combinar, esvaziar a tabela e mostrar exatamente `Nenhum cliente encontrado.`
4. Se o campo for apagado, trazer todos de volta.
5. Se a lista não carregar, mostrar na página uma mensagem que diga o que houve. Isso vale também quando o servidor responde com um código de erro.
6. Mostrar o nome sempre como texto, mesmo que ele tenha sinais de HTML.

Não mude o `index.html`. Ele tem três elementos para você usar:

| Elemento | Para quê |
|---|---|
| `#filtro` | o campo de busca |
| `#situacao` | o parágrafo das mensagens, que começa com "Carregando…" |
| `#linhas` | o corpo da tabela |

## Três peças novas

| Peça | O que faz |
|---|---|
| `filtro.addEventListener('input', mostrar)` | chama a função `mostrar` a cada letra. Veja `exemplo/eco.html` |
| `texto.toLowerCase().includes('ana')` | responde se o texto contém outro |
| `linhas.replaceChildren()` | apaga tudo o que está dentro da tabela |

## Como fazer

1. Ponha a pasta `10-pagina-sem-framework` dentro da pasta `oficina`.
2. No terminal, na pasta `oficina`, ligue o servidor:

```
npx serve 10-pagina-sem-framework/inicial
```

3. Abra `http://localhost:3000` para usar a página e `http://localhost:3000/conferir.html` para conferir os 13 casos de [testes/casos.md](testes/casos.md). Se o terminal mostrar outra porta, use a que ele mostrar.
4. Crie o `script.js`, salve e recarregue as duas páginas a cada passo. No começo, 0 de 13 passa.

No Windows, se o PowerShell disser que a execução de scripts está desabilitada, escreva `npx.cmd` no lugar de `npx`.

## Está pronto quando

- [ ] os 13 casos dão ok;
- [ ] você trocou o nome do arquivo no `fetch` e viu a sua mensagem na página;
- [ ] a lista completa continua guardada depois de um filtro;
- [ ] você sabe explicar cada linha.

## Desafio extra

Faça `jose` encontrar o José. Dica: `texto.normalize('NFD').replace(/\p{Diacritic}/gu, '')` separa os acentos das letras e tira os acentos. Use nos dois lados da comparação.

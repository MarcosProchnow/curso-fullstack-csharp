# Exercício 12: Tela de peças

**Aula 93, nível 4.** Usa as aulas 83 a 92 e a API do exercício 08.

O estoque já existe no banco e na API. Falta a tela. Crie a tela de peças com os componentes que você montou nas últimas aulas.

## O que a tela precisa fazer

1. Ficar no endereço `/pecas`, com o item `Peças` no menu.
2. Mostrar uma tabela com cinco colunas: `Código`, `Peça`, `Preço`, `Estoque` e `Mínimo`. O preço aparece em reais.
3. Tratar carregando, erro com `Tentar de novo` e lista vazia.
4. Ter o botão `Nova peça`, que abre o formulário com os campos `Código`, `Nome`, `Preço`, `Estoque` e `Estoque mínimo`. O preço aceita vírgula.
5. Depois de salvar, fechar o formulário, mostrar `Cadastro salvo.` e atualizar a lista.
6. Se a API recusar um campo, mostrar a mensagem ao lado dele. Campo de número vazio vai como `null`, nunca como zero.
7. Se o código já existir, mostrar a mensagem da API e manter o que foi digitado.
8. Ter um teste para o item 7, escrito por você.

## O que a API devolve

`GET /api/pecas` responde uma página, como as outras listas:

```json
{
  "itens": [
    { "id": 1, "codigo": "F100", "nome": "Filtro de óleo", "preco": 38.5, "estoque": 8, "estoqueMinimo": 3 }
  ],
  "total": 1, "numero": 1, "tamanho": 20
}
```

`POST /api/pecas` recebe `codigo`, `nome`, `preco`, `estoque` e `estoqueMinimo`. Ela responde 201 quando cadastra, 400 com a lista de campos quando falta alguma coisa e 409, só com o `title`, quando o código já existe.

## Como fazer

1. Ponha a pasta `12-tela-de-pecas` dentro da pasta `oficina`.
2. Continue o seu projeto da aula 92. Se ele se perdeu, use a pasta `inicial`: ela tem o `oficina-web` como ficou naquela aula. Depois de copiar, execute `npm install` dentro dele.
3. A sua API precisa ter as rotas do exercício 08. Confira em `http://localhost:5080/api/pecas`.
4. Copie `testes/pecas.test.tsx` para `oficina-web/src`.
5. Siga esta ordem: o tipo `Peca`, a tela só com a lista, a rota e o menu, o formulário e, por último, o seu teste.
6. A cada passo, em `oficina-web`:

```
npm test
```

O arquivo traz 6 casos, explicados em [testes/casos.md](testes/casos.md). No começo, os 6 falham. Escreva o seu teste em `src/telas.test.tsx`, junto dos outros.

## Está pronto quando

- [ ] os 6 casos passam, e o seu teste também;
- [ ] o seu teste falha quando você tira do formulário a linha que mostra o erro;
- [ ] `npm run build` termina sem erros;
- [ ] você cadastra uma peça só com o teclado, com a API de verdade ligada.

## Desafio extra

Destaque as peças com o estoque abaixo do mínimo. Escreva uma palavra, como `Repor`, e não só uma cor. Dica: a coluna recebe uma função, e ela pode devolver um componente.

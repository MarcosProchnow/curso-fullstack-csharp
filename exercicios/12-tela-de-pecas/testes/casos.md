# Casos de teste

São os 6 casos de `pecas.test.tsx`. A API é simulada: não precisa estar ligada.

| Caso | O que acontece | Resultado esperado |
|---|---|---|
| 1 | abrir Serviços e clicar em Peças, no menu | a tela de peças, com o título Peças |
| 2 | abrir com duas peças | as cinco colunas, com o preço em reais |
| 3 | abrir com a lista vazia | "Carregando…" e, depois, "Nenhum registro por aqui ainda." |
| 4 | abrir sem rede, e a rede volta | a mensagem, o botão "Tentar de novo" e, depois do clique, a lista |
| 5 | cadastrar só com o teclado, com o preço `45,90` | a API recebe 45.9, o recado aparece e a lista é buscada de novo |
| 6 | salvar com os campos em branco | a mensagem da API ao lado de cada campo, e os números enviados como `null` |

O caso 7 é seu: o código repetido. Ele precisa conferir duas coisas, a mensagem da API na tela e o nome da peça ainda no campo.

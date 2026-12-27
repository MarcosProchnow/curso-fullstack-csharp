# Exercício 14: Trocar a minha senha

O pedido do gerente foi este: "Quem cria a senha de todo mundo sou eu, e eu não quero saber a senha de ninguém. Cada um precisa conseguir trocar a sua."

Leve o pedido até o teste, sozinho. Você pode usar o Claude Code ou fazer tudo à mão.

1. Antes de programar, escreva as perguntas que o pedido deixou em aberto e responda cada uma. As respostas viram a regra R17 em `docs/requisitos.md`.
2. Complete a tabela de casos abaixo. Faltam pelo menos quatro.
3. Se usar a IA, peça um plano antes e corrija o que estiver errado nele.
4. Faça a API e a tela. A pessoa informa a senha atual e a nova.
5. Escreva um teste para cada caso da tabela. Cada teste precisa falhar sem a regra.

| Caso | Resultado esperado |
|---|---|
| senha atual certa e senha nova com 12 caracteres | troca, e a pessoa continua no sistema |
| senha atual errada | recusa, aponta o campo, e nada muda |
| senha nova com 11 caracteres | ? |
| ? | ? |

Cuidado: nenhuma senha de verdade aparece na conversa com a IA, no código ou no Git. Nos testes, use senhas inventadas.

Uma pista: a API já sabe conferir uma senha, contar os erros e encerrar sessões. Procure antes de criar.

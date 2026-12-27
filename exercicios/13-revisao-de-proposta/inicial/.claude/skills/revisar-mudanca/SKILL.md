---
name: revisar-mudanca
description: Revisa as mudanças ainda não gravadas no Git, antes do commit. Use quando alguém pedir para revisar ou conferir uma mudança.
---

# Revisar a mudança

Não altere nenhum arquivo. O resultado é uma lista para uma pessoa decidir.

1. Leia o `git diff` inteiro e os arquivos novos do `git status`.
2. Compare com o que foi pedido. Aponte o que ninguém pediu.
3. Para cada regra mudada, responda:
   - O que acontece exatamente no limite?
   - O que a regra diz e o código não diz?
   - Que dado real pode ser diferente do exemplo? Pense em hora, fuso, vazio e repetido.
4. Procure o teste de cada resposta. Se não houver, escreva qual falta.
5. Execute os testes e mostre o resultado como veio.

Entregue os problemas do mais grave para o menos grave, com o arquivo e a linha. Se não encontrar nenhum, diga o que conferiu.

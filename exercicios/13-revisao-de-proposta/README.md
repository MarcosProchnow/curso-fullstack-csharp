# Exercício 13: Revisão de uma proposta da IA

**Aula 102, nível 4.** Usa a regra da garantia da aula 100 e o método das aulas 99 e 101.

**Esta proposta é uma simulação.** O defeito foi colocado de propósito, para todos treinarem com o mesmo código. Você não precisa de nenhuma ferramenta paga.

O pedido enviado foi: "Mostre a garantia da ordem concluída, com a mesma regra da aula 100, e crie testes."

A proposta compila, traz testes, e todos passam. Mesmo assim, existe um defeito nela. Encontre, prove com um teste e corrija.

## A regra

- São 90 dias corridos, contados do dia da entrega. No sistema, é o dia em que a ordem foi concluída.
- O último dia vale inteiro. A hora não conta.
- Um retorno antes da entrega é recusado.
- Ordem que não foi concluída não tem garantia.

## O que a proposta acrescenta

- `GET /api/ordens/{id}` passa a trazer `garantiaAte`, que fica vazio enquanto a ordem não é concluída.
- `GET /api/ordens/{id}/garantia?retorno=2027-06-08` responde `retorno`, `validaAte` e `valida`. Sem o `retorno`, usa o dia de hoje.

## Como fazer

1. Deixe a pasta `13-revisao-de-proposta` ao lado da pasta `oficina`, e não dentro dela.
2. Continue o seu projeto da aula 101, com tudo guardado: `git status` não pode mostrar nada pendente. Se ele se perdeu, use a pasta `inicial`, que tem a API e os testes como ficaram naquela aula. Nela, execute `git init`, `git add .` e um primeiro commit, e crie o seu `.env` a partir do `.env.exemplo`.
3. Na pasta `oficina`, aplique a proposta:

```
git apply ../13-revisao-de-proposta/proposta-da-ia.patch
```

4. Leia a lista com `git status --short` e o `git diff` inteiro. Abra também o arquivo novo, que não aparece no diff.
5. Execute os testes com `./testar.sh`. Todos passam. No Windows, use os dois comandos da descrição da aula 67.
6. Preencha a tabela de [testes/casos.md](testes/casos.md) antes de procurar o defeito no código.

Para recomeçar do zero: `git restore .` e apague `api/Dominio/Garantia.cs`.

## O que você entrega

1. O defeito, em uma frase que o dono da oficina entenda.
2. Um teste, em `testes/OrdensTestes.cs`, que falha por causa dele.
3. A correção, só do defeito. Não arrume o resto da proposta.
4. Todos os testes passando.

## Está pronto quando

- [ ] a sua frase diz a situação, o que devia acontecer e o que aconteceu;
- [ ] o seu teste falhou antes da correção, com a mensagem que você esperava;
- [ ] o diff da correção é pequeno;
- [ ] nenhum teste que já existia foi apagado;
- [ ] `./testar.sh` termina sem falhas.

## Pistas, uma de cada vez

1. O defeito não está na conta dos 90 dias.
2. A garantia começa no dia da conclusão. Como o código descobre que dia foi esse?
3. A oficina fica no Brasil. Releia o `CLAUDE.md`.
4. Corrigiu e o teste ainda falha? Leia em qual linha ele parou.

## Desafio extra

Se você tem o Claude Code, desfaça tudo, aplique a proposta de novo e use a skill da aula 101. Compare a lista dela com a sua. Ela achou o defeito? Achou algo que você não viu?

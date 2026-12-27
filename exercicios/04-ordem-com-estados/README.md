# Exercício 04: Ordem de serviço com estados

**Aula 34, nível 3.** Usa as aulas 24 a 33.

Escreva as regras de estado da ordem de serviço e prove, com testes, que a classe recusa o que não pode.

## O caminho da ordem

| De | Pode ir para |
|---|---|
| Aberta | Aprovada ou Cancelada |
| Aprovada | Concluida ou Cancelada |
| Concluida | nenhum outro estado |
| Cancelada | nenhum outro estado |

## Regras

1. Item só entra em ordem aberta.
2. Para aprovar, a ordem precisa ter pelo menos um item.
3. Para concluir, a ordem precisa estar aprovada.
4. Para cancelar, é preciso escrever um motivo. Texto vazio ou só com espaços não serve.
5. Ação fora de hora lança `InvalidOperationException`. Motivo que não serve lança `ArgumentException`.
6. Quando um método recusa, nada muda: nem o estado, nem os itens.

## Como fazer

1. Comece pela pasta `inicial` e execute: 2 de 4 casos certos.
2. Escolha uma linha de [testes/casos.md](testes/casos.md), escreva o caso no `Program.cs` e veja falhar.
3. Escreva a regra em `Ordem.cs` e veja passar. Só então vá para a próxima linha.

Os métodos `Conferir`, `Aceita`, `Recusa`, `Fazer` e `Criar` já estão prontos no `Program.cs`. Você só escreve os casos.

## Está pronto quando

- [ ] compila sem avisos;
- [ ] os 19 casos passam;
- [ ] o estado só muda pelos métodos da classe;
- [ ] ao apagar uma regra, algum caso falha. Se nenhum falhar, falta um teste: escreva esse caso.

## Desafio

Os 19 casos não conferem duas coisas: qual das duas exceções foi lançada (regra 5) e se o motivo do cancelamento ficou guardado. Escreva os casos que faltam.

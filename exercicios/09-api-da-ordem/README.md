# Exercício 09: API da ordem de serviço

**Aula 68, nível 4.** Usa as aulas 56 a 67.

As regras da ordem já existem em `api/Dominio/Ordem.cs`, e abrir uma ordem já funciona. Falta o resto do caminho. Desta vez, os testes também são seus.

## As rotas

| Pedido | O que faz |
|---|---|
| `GET /api/ordens` | lista em páginas, da mais nova para a mais antiga, com os filtros abaixo |
| `POST /api/ordens/{id}/aprovacao` | aprova a ordem aberta |
| `POST /api/ordens/{id}/conclusao` | conclui a ordem aprovada |
| `POST /api/ordens/{id}/cancelamento` | cancela, com `motivo` obrigatório, de 3 a 200 letras |

As três mudanças devolvem 200 e a ordem atualizada.

| Filtro da lista | Exemplo |
|---|---|
| `estado` | `?estado=Aprovada` |
| `atrasadas` | `?atrasadas=true` |
| `busca` | parte da placa, parte do nome do cliente ou o número da ordem: `1`, `000001` ou `OS 000001` |

Cada linha da lista traz `id`, `estado`, `cliente`, `placa`, `modelo`, `abertaEm`, `previsaoEntrega` e `atrasada`.

## Regras

1. Mudança de estado não permitida responde 409, e a ordem fica como estava.
2. Ordem que não existe responde 404, e cancelamento sem motivo, 400.
3. Atrasada é a ordem aberta ou aprovada com a previsão antes de hoje, no dia de Brasília.
4. A regra fica no domínio. A rota só recebe e responde.

## Como fazer

1. Ponha a pasta `09-api-da-ordem` dentro da pasta `oficina`, e continue o seu projeto da aula 67.
2. Copie os dois arquivos de `inicial` para a sua pasta `testes`. O `ApiDeTeste.cs` substitui o que você já tem.
3. Escreva um teste, veja falhar, escreva o código e veja passar. Depois, o próximo. A lista está em [testes/casos.md](testes/casos.md).
4. Para executar tudo: `./testar.sh`. Para um teste só: `./testar.sh --filter-method "*Recusa*"`.
5. Quando os seus passarem, copie `testes/ConferirOrdens.cs` para a sua pasta `testes` e execute de novo.

## Está pronto quando

- [ ] os seus testes passam;
- [ ] os testes do `ConferirOrdens.cs` também passam;
- [ ] os testes das aulas 66 e 67 continuam passando;
- [ ] a rota e o gerenciador não perguntam em que estado a ordem está.

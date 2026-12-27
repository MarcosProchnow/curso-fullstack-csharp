# Casos de teste

O caso 1 já vem pronto em `inicial/OrdensTestes.cs`. Os outros são seus.

| Caso | O que fazer | Precisa acontecer |
|---|---|---|
| 1 | abrir uma ordem | 201, com o estado `Aberta` |
| 2 | aprovar e depois concluir | 200 nas duas, e o estado `Concluida` |
| 3 | concluir uma ordem aberta | 409, e a ordem continua `Aberta` |
| 4 | aprovar duas vezes | a segunda dá 409, e a ordem continua `Aprovada` |
| 5 | cancelar com motivo | 200, estado `Cancelada`, com o motivo guardado |
| 6 | cancelar sem motivo | 400, no campo `motivo`, e a ordem continua como estava |
| 7 | cancelar uma ordem concluída | 409 |
| 8 | aprovar, concluir e cancelar uma ordem que não existe | 404 |
| 9 | ordem com previsão para o dia 12, no dia 12 | não está atrasada |
| 10 | a mesma ordem, no dia 13 | está atrasada, na resposta, na lista e no filtro |
| 11 | cancelar a ordem atrasada | deixa de estar atrasada |
| 12 | filtrar por estado | só as ordens daquele estado |
| 13 | buscar por parte da placa e por parte do nome | acha a ordem |
| 14 | buscar por `OS 000001`, `os1` e `000001` | acha só a ordem 1 |
| 15 | lista com várias ordens | a mais nova vem primeiro, e o `total` conta todas |

Nos casos 9 a 11, use `Horario("2027-03-13T00:01:00-03:00")` para mudar o relógio do teste.

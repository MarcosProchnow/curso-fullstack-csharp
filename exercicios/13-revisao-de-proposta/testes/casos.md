# Casos de teste

Preencha com a regra e um calendário, sem olhar para o código. Os horários são de Brasília. Depois, veja o que a API responde: onde as duas respostas forem diferentes, está o defeito.

| Caso | Ordem concluída em | Retorno do cliente | O que a regra manda | O que a API respondeu |
|---|---|---|---|---|
| 1 | 10/03/2027, às 14h | 08/06/2027 | vale: é o último dia | |
| 2 | 10/03/2027, às 14h | 09/06/2027 | não vale mais | |
| 3 | 10/03/2027, às ____ | | | |
| 4 | | | | |
| 5 | | | | |
| 6 | ordem ainda aprovada | qualquer dia | | |

Para mudar a hora em um teste, use `Horario("2027-03-10T14:00:00-03:00")` antes de abrir a ordem. O final `-03:00` é o fuso de Brasília.

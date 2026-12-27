# Casos de teste

Em todos os casos, o começo do relatório é o mesmo:

- Ordens concluídas: 5
- janeiro 3 R$ 1.102,10
- fevereiro 0 R$ 0,00
- março 2 R$ 445,90
- Quem mais gastou: José Modelo, R$ 775,90

Depois, digite o mês:

| Caso | Digite | Precisa aparecer |
|---|---|---|
| 1 | `1` | Ordens: 3<br>Faturamento: R$ 1.102,10<br>Média: R$ 367,37<br>Quem mais gastou: José Modelo, R$ 610,00 |
| 2 | `2` | Nenhuma ordem concluída neste mês.<br>e nenhuma média |
| 3 | `3` | Ordens: 2<br>Faturamento: R$ 445,90<br>Média: R$ 222,95<br>Quem mais gastou: Ana Exemplo, R$ 280,00 |
| 4 | `12` | Nenhuma ordem concluída neste mês.<br>e nenhuma média |
| 5 | `13`, `março`, só Enter, `3` | Digite um número de 1 a 12.<br>Ordens: 2<br>Faturamento: R$ 445,90<br>Média: R$ 222,95<br>Quem mais gastou: Ana Exemplo, R$ 280,00 |

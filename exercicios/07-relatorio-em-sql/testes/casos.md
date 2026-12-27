# Casos de teste

## Caso 1: os dados de estudo

Execute `dados-de-estudo.sql` e depois o seu relatório.

| Mês | Ordens | Faturamento |
|---|---|---|
| 1 | 3 | 1.102,10 |
| 2 | 0 | 0,00 |
| 3 | 2 | 445,90 |

Quem mais gastou: José Modelo, 775,90.

## Caso 2: três ordens a mais

Execute `dados-de-estudo.sql`, depois `testes/mais-ordens.sql` e o seu relatório de novo. As ordens novas testam o mês da conclusão, o ano e o fim do período.

| Mês | Ordens | Faturamento |
|---|---|---|
| 1 | 3 | 1.102,10 |
| 2 | 1 | 120,00 |
| 3 | 2 | 445,90 |

Quem mais gastou: José Modelo, 775,90.

## O que estes casos não percebem

Só as ordens concluídas têm data de conclusão. Sem o filtro do estado, os números saem iguais. Escreva o filtro mesmo assim: ele é uma regra da oficina.

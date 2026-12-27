# Casos de teste

Os cinco primeiros casos formam uma sequência só: faça sem fechar o programa.

| Caso | Digite | Precisa aparecer |
|---|---|---|
| 1 | `3` | O orçamento está vazio. |
| 2 | `1`, `SRV-OLEO`, `1`, `1`, `OLEO-5W30`, `4`, `1`, `FILTRO-01`, `1`, `3` | 4 x Óleo 5W30, 1 litro<br>R$ 183,60<br>Subtotal R$ 342,10<br>Desconto R$ 0,00<br>Total R$ 342,10 |
| 3 | `1`, `srv-freio`, `1`, `3` | Subtotal R$ 622,10<br>Desconto R$ 31,11<br>Total R$ 590,99 |
| 4 | `1`, `PAST-D01`, `2`, `1`, `PAST-D01`, `1`, `3` | 3 x Pastilha de freio dianteira<br>Subtotal R$ 1.117,10<br>Desconto R$ 111,71<br>Total R$ 1.005,39 |
| 5 | `2`, `PAST-D01`, `3` | Subtotal R$ 622,10<br>Total R$ 590,99<br>e nenhuma pastilha na lista |
| 6 | `1`, `VELA-01`, `2`, `PAST-D01`, `7`, `1`, `FILTRO-01`, `zero`, `0`, `100`, `1`, `0` | O código 'VELA-01' não está no catálogo.<br>O código 'PAST-D01' não está no orçamento.<br>A opção '7' não existe.<br>Digite um número inteiro, de 1 a 99.<br>Até logo! |

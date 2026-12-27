# Casos de teste

Digite as peças, a mão de obra e a forma de pagamento, nesta ordem.

| Caso | Digite | Precisa aparecer |
|---|---|---|
| 1 | `222,10`, `120,00`, `1` | Soma: R$ 342,10<br>Desconto: R$ 0,00<br>Total: R$ 342,10<br>Pagamento: Pix<br>Falta para o desconto de 5%: R$ 157,90 |
| 2 | `379,99`, `120,00`, `1` | Soma: R$ 499,99<br>Desconto: R$ 0,00<br>Total: R$ 499,99<br>Falta para o desconto de 5%: R$ 0,01 |
| 3 | `380,00`, `120,00`, `2` | Soma: R$ 500,00<br>Desconto: R$ 25,00<br>Total: R$ 475,00<br>Pagamento: Cartão<br>Falta para o desconto de 10%: R$ 500,00 |
| 4 | `380,10`, `120,00`, `2` | Soma: R$ 500,10<br>Desconto: R$ 25,01<br>Total: R$ 475,09<br>Falta para o desconto de 10%: R$ 499,90 |
| 5 | `719,99`, `280,00`, `3` | Soma: R$ 999,99<br>Desconto: R$ 50,00<br>Total: R$ 949,99<br>Pagamento: Dinheiro<br>Falta para o desconto de 10%: R$ 0,01 |
| 6 | `720,00`, `280,00`, `9` | Soma: R$ 1.000,00<br>Desconto: R$ 100,00<br>Total: R$ 900,00<br>A forma de pagamento '9' não existe.<br>e nenhum aviso de próxima faixa |

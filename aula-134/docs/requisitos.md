# Requisitos do sistema da oficina

A Oficina Modelo é fictícia. O sistema registra clientes, veículos e ordens de serviço, calcula o orçamento, controla o estoque de peças e mostra os números do mês.

A IA ajuda a construir o sistema no módulo 9. O sistema em si não tem recurso de IA.

## Decisões confirmadas

| Nº | Pergunta | Decisão | Alternativa descartada |
|---|---|---|---|
| D1 | Quando a peça sai do estoque? | na aprovação do orçamento, para não faltar depois | na conclusão do serviço |
| D2 | Quem cancela uma ordem já aprovada? | só o gerente, e as peças voltam ao estoque | qualquer atendente |
| D3 | Como é o desconto? | automático, por faixa de valor | digitado, com limite por perfil |
| D4 | O sistema controla pagamento? | não | registrar pagamento e parcelas, com aulas novas |

## Quem usa

| Perfil | Pode |
|---|---|
| Atendente | cadastrar clientes e veículos, marcar e cancelar horário na agenda, registrar a chegada do carro, consultar serviços e peças, abrir ordem, montar e aprovar orçamento, enviar fotos do veículo, concluir ordem, cancelar ordem aberta |
| Gerente | tudo o que o atendente pode, mais: cadastrar serviços e peças, dar entrada no estoque, cancelar ordem aprovada, excluir foto, ver o painel e o histórico do estoque e cuidar dos usuários |

O cliente da oficina não entra no sistema. Quem registra a aprovação dele é o atendente.

## Dados

| Tabela | Campos principais |
|---|---|
| Clientes | nome, telefone, e-mail opcional |
| Veiculos | cliente, placa, marca, modelo, ano |
| Servicos | nome, preço |
| Pecas | código, nome, preço, estoque, estoque mínimo |
| Ordens | veículo, problema relatado, estado, abertura, previsão de entrega, aprovação, conclusão, cancelamento, desconto e total |
| ItensOrdem | ordem, serviço ou peça, descrição, quantidade, preço unitário |
| Usuarios | nome, login, senha protegida, perfil, ativo |
| Agendamentos | veículo, dia, hora, vaga, motivo, estado, ordem aberta na chegada |
| FotosDaOrdem | ordem, imagem, tipo, usuário, data e hora |
| MovimentosDeEstoque | peça, tipo, quantidade, saldo depois, ordem, usuário, data e hora |

CPF e endereço ficam de fora de propósito: o sistema não precisa deles.

## Regras e critérios de aceite

### R1. Clientes

- R1.1 Nome com 2 a 100 caracteres e telefone com 10 ou 11 números são obrigatórios. E-mail é opcional, mas, se vier, precisa ser válido.
- R1.2 A busca por nome aceita parte do nome e não diferencia maiúsculas nem acentos: "jose" encontra "José".
- R1.3 As listas têm 20 linhas por página, com máximo de 100.
- R1.4 Cliente com veículo não pode ser excluído: resposta 409, e nada é apagado.

### R2. Veículos

- R2.1 Todo veículo pertence a um cliente que existe.
- R2.2 A placa aceita os formatos ABC1234 e ABC1D23. É guardada em maiúsculas e sem hífen: "abc-1234" vira "ABC1234".
- R2.3 Placa repetida é recusada com 409, mesmo se digitada de outro jeito.
- R2.4 O ano vai de 1950 até o ano seguinte ao atual.
- R2.5 Veículo com ordem ou com agendamento não pode ser excluído.

### R3. Serviços e peças

- R3.1 O preço é maior que zero e tem até duas casas decimais.
- R3.2 O código da peça é único. Código repetido é recusado com 409.
- R3.3 Mudar o preço no cadastro não muda ordens que já têm o item.
- R3.4 Serviço ou peça usados em alguma ordem não podem ser excluídos. Para as peças, a R14.6 aperta esta regra.

### R4. Ordem de serviço

- R4.1 A ordem nasce aberta, com veículo, problema relatado e previsão de entrega. A previsão não pode ser anterior ao dia da abertura.
- R4.2 Só estas mudanças de estado são aceitas:

| De | Para | Condição | Quem |
|---|---|---|---|
| Aberta | Aprovada | ao menos um item e estoque suficiente | atendente ou gerente |
| Aberta | Cancelada | motivo informado, como "orçamento recusado" | atendente ou gerente |
| Aprovada | Concluída | nenhuma | atendente ou gerente |
| Aprovada | Cancelada | motivo informado; as peças voltam ao estoque | gerente |

- R4.3 Qualquer outra mudança é recusada com 409, e a ordem fica como estava.
- R4.4 Ordem concluída ou cancelada não muda mais. A ordem é concluída quando o veículo é entregue ao cliente.
- R4.5 Ordem aberta ou aprovada com previsão vencida aparece como atrasada. No próprio dia da previsão ainda não está atrasada.

### R5. Orçamento

- R5.1 Os itens só mudam com a ordem aberta.
- R5.2 A quantidade é um número inteiro de 1 a 999.
- R5.3 Incluir de novo o mesmo serviço ou a mesma peça soma na quantidade da linha que já existe, sem passar de 999.
- R5.4 O item guarda a descrição e o preço do momento em que foi incluído.
- R5.5 O desconto depende da soma dos itens:

| Soma dos itens | Desconto |
|---|---|
| até R$ 499,99 | nenhum |
| de R$ 500,00 a R$ 999,99 | 5% |
| a partir de R$ 1.000,00 | 10% |

- R5.6 O desconto é arredondado para duas casas, e meio centavo sobe. Todo o cálculo é feito no servidor, em `decimal`.
- R5.7 Casos que viram teste:

| Soma | Desconto | Total | O que prova |
|---|---|---|---|
| 342,10 | 0,00 | 342,10 | sem desconto |
| 499,99 | 0,00 | 499,99 | último valor sem desconto |
| 500,00 | 25,00 | 475,00 | primeiro valor com 5% |
| 500,10 | 25,01 | 475,09 | 25,005 sobe para 25,01 |
| 999,99 | 50,00 | 949,99 | último valor com 5% |
| 1.000,00 | 100,00 | 900,00 | primeiro valor com 10% |

### R6. Aprovação

- R6.1 A aprovação registra o nome de quem autorizou, o meio (presencial, telefone ou mensagem), a data e a hora.
- R6.2 Depois que o login existe, registra também o usuário que lançou.
- R6.3 Se dois atendentes aprovarem a mesma ordem ao mesmo tempo, só uma aprovação vale. A outra recebe 409.
- R6.4 O orçamento recusado vira ordem cancelada, com o motivo.

### R7. Estoque

- R7.1 A aprovação baixa todas as peças da ordem em uma transação. Se faltar uma, nenhuma é baixada e a ordem continua aberta.
- R7.2 A resposta diz qual peça falta, quanto foi pedido e quanto há.
- R7.3 O estoque nunca fica negativo, nem quando duas ordens disputam a última peça.
- R7.4 A tela avisa a falta antes da confirmação. A decisão final é do servidor.
- R7.5 O estoque só muda por entrada, aprovação ou cancelamento de ordem aprovada. Alterar o cadastro da peça não muda o estoque.
- R7.6 Peça com estoque igual ou menor que o mínimo aparece como "repor".

### R8. Garantia

- R8.1 São 90 dias corridos a partir da data da conclusão, que é a entrega do veículo, como na aula 100. O último dia vale inteiro, e a hora não conta.
- R8.2 A ordem concluída mostra a data final. Concluída em 10/03/2027, vale até 08/06/2027.
- R8.3 Retorno com data anterior à conclusão é recusado como dado inválido. É a resposta para a pergunta deixada na aula 100.

### R9. Login e perfis

- R9.1 A senha tem no mínimo 12 caracteres e é guardada só como resumo criptográfico com sal.
- R9.2 Login errado mostra sempre a mesma mensagem, sem dizer se o usuário existe.
- R9.3 Cinco erros seguidos bloqueiam o usuário por 15 minutos.
- R9.4 A sessão dura até 8 horas e fica em um cookie que o JavaScript não lê.
- R9.5 Sem login, a API responde 401. Com login e sem permissão, 403. Isso vale mesmo com o botão escondido na tela.
- R9.6 Os primeiros usuários são criados por um comando de instalação, com a senha vinda da configuração. Nenhuma senha fica no código ou no Git.

### R10. Painel do mês

- R10.1 Mostra faturamento, ordens concluídas, valor médio por ordem, ordens que aguardam aprovação, ordens atrasadas e peças a repor.
- R10.2 Mostra uma tabela com quantidade e valor por serviço, antes do desconto. A tela avisa isso, porque a soma da tabela pode ser diferente do faturamento.
- R10.3 O faturamento soma o total das ordens concluídas no mês, pela data de conclusão no horário de Brasília. Uma ordem concluída em 31/01 às 23h entra em janeiro.
- R10.4 Mês sem ordem mostra zeros, sem erro.

### R11. Mensagens e telas

- R11.1 Dado inválido responde 400, com a mensagem de cada campo. Registro inexistente responde 404. Conflito com uma regra responde 409.
- R11.2 Erro inesperado responde 500 com mensagem genérica. O detalhe fica só no registro do servidor.
- R11.3 Toda tela que busca dados trata carregando, erro e lista vazia.
- R11.4 Todo campo tem rótulo, e os formulários funcionam só com o teclado.
- R11.5 As telas funcionam no computador e em celular com 360 pixels de largura.

### R12. Qualidade e entrega

- R12.1 As consultas ao banco usam sempre parâmetros. Um nome como `O'Neil` é gravado e encontrado normalmente.
- R12.2 Cada regra de R1 a R10 tem ao menos um teste que falha se a regra for quebrada.
- R12.3 Os testes da API usam um SQL Server de verdade, separado do banco de uso.
- R12.4 O GitHub Actions executa os testes da API e da tela em cada mudança e bloqueia a que falhar.
- R12.5 Em uma cópia limpa, um comando sobe banco, API e tela. Os dados continuam lá depois de reiniciar.
- R12.6 A aula da consulta lenta usa 300 mil ordens geradas por script. O tempo antes e depois do índice é medido, não prometido.

### R13. Usuários

- R13.1 Só o gerente vê, cria e altera usuários. O atendente recebe 403.
- R13.2 O login tem de 3 a 50 caracteres, sem espaço, e não se repete. Repetido: 409.
- R13.3 A senha inicial tem no mínimo 12 caracteres e nunca volta em resposta nem em registro.
- R13.4 Usuário não é excluído, porque as ordens citam quem aprovou. Ele é desativado e pode ser reativado.
- R13.5 Desativar, mudar o perfil ou trocar a senha encerra a sessão aberta daquele usuário no pedido seguinte.
- R13.6 Sempre resta ao menos um gerente ativo. A mudança que deixaria a oficina sem gerente recebe 409, mesmo com dois pedidos ao mesmo tempo.

### R14. Histórico do estoque

- R14.1 Entrada, aprovação e cancelamento de ordem aprovada criam uma linha com peça, quantidade, saldo depois, ordem (se houver), usuário, data e hora.
- R14.2 A linha e o estoque são gravados na mesma transação. Se um falhar, nenhum fica.
- R14.3 A soma das linhas de uma peça é sempre igual ao estoque dela.
- R14.4 Nenhuma rota altera ou apaga uma linha.
- R14.5 Peça com estoque começa com uma linha "saldo inicial": na migração, para as que já existem, e no cadastro, para as novas. O sistema não inventa o passado.
- R14.6 Peça com movimento não pode ser excluída.
- R14.7 Só o gerente vê o histórico, porque ele mostra quem fez cada mudança.

### R15. Agenda

- R15.1 O agendamento tem veículo cadastrado, dia, hora e motivo.
- R15.2 Os horários são de segunda a sexta, de hora em hora, das 8h às 16h, com até 2 veículos por horário.
- R15.3 Horário que já passou é recusado, no relógio de Brasília.
- R15.4 O terceiro veículo do mesmo horário recebe 409, mesmo se os pedidos chegarem juntos.
- R15.5 Quando o carro chega, o agendamento abre a ordem com o veículo e o motivo, uma única vez. O atendente informa a previsão de entrega.
- R15.6 Cancelar exige motivo e libera o horário.

### R16. Fotos do veículo

- R16.1 A foto pertence a uma ordem e só entra com ela aberta ou aprovada. Ordem concluída ou cancelada só mostra as fotos.
- R16.2 Aceita JPEG e PNG, com até 2 MB por foto e 8 fotos por ordem.
- R16.3 O servidor confere o tipo pelos primeiros bytes do arquivo. O nome e a extensão não valem como prova.
- R16.4 O nome original não é guardado nem usado como caminho.
- R16.5 Só quem entrou no sistema vê a foto. Sem login: 401.
- R16.6 A tela reduz a foto para até 1.600 pixels antes de enviar.
- R16.7 Só o gerente exclui uma foto, com confirmação.

## Fora do sistema

Nota fiscal, pagamento e parcelas, feriados na agenda, fornecedores, envio de mensagens, antivírus para as fotos, mais de uma oficina e recuperação de senha.

As parcelas do exercício 02 são só treino de C#.

# Modelo de dados

```mermaid
erDiagram
    Clientes ||--o{ Veiculos : tem
    Veiculos ||--o{ Ordens : recebe
    Ordens ||--o{ ItensOrdem : contem
    Servicos |o--o{ ItensOrdem : "pode ser"
    Pecas |o--o{ ItensOrdem : "pode ser"
    Usuarios |o--o{ Ordens : aprova
    Veiculos ||--o{ Agendamentos : marca
    Agendamentos |o--o| Ordens : abre
    Ordens ||--o{ FotosDaOrdem : mostra
    Usuarios ||--o{ FotosDaOrdem : envia
    Pecas ||--o{ MovimentosDeEstoque : registra
    Ordens |o--o{ MovimentosDeEstoque : causa
    Usuarios |o--o{ MovimentosDeEstoque : lanca
```

| Escolha | Motivo |
|---|---|
| O item guarda a descrição e o preço | mudar o cadastro não pode mudar uma ordem antiga |
| O item é de um serviço ou de uma peça, nunca dos dois | o banco confere com uma restrição |
| A ordem guarda subtotal, desconto e total | o valor aprovado não muda se a regra do desconto mudar |
| O estado é um texto com valores conhecidos | dá para ler a tabela sem uma legenda |
| As datas têm fuso | o servidor pode estar em outro fuso, e o mês é o de Brasília |
| O movimento guarda o saldo depois da mudança | dá para conferir uma linha sem somar todas as anteriores |
| O agendamento guarda o dia e a hora sem fuso | é a exceção: quem marca às 9h quer as 9h do relógio da oficina |
| O agendamento tem um número de vaga | o índice único por dia, hora e vaga segura o terceiro veículo |
| A foto fica no banco, em uma tabela só dela | uma cópia de segurança só, e a lista de ordens não carrega imagem |
| Nada é apagado em cascata | excluir um cliente não pode sumir com o histórico |

A tabela de usuários entra na aula 113, com o login. Na aula 127, ela ganha duas colunas: `Ativo`, porque ninguém é excluído, e `VersaoDaSessao`, que muda junto com o acesso e encerra a sessão aberta.

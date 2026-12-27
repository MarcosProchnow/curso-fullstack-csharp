# Full Stack com C#, SQL Server, React e IA

Código e exercícios do curso do **Professor Prochnow**. Você começa do zero em C# e termina com o sistema de uma oficina funcionando: API, banco de dados, telas, login, testes e Docker.

- [Curso completo na Udemy](https://www.udemy.com/course/full-stack-com-c-sql-server-react-e-ia-sistema-completo/?referralCode=FAB107065705E959DFB5), com as resoluções dos exercícios em vídeo e o módulo 10
- [Aulas no YouTube](https://www.youtube.com/playlist?list=PLGDs9M0erl9o), às quartas e sextas, a partir de 03/03/2027

## O sistema do curso

- Cadastro de clientes, veículos, serviços e peças
- Ordem de serviço com orçamento, desconto, aprovação e garantia
- Baixa do estoque na aprovação, sem vender a mesma peça duas vezes
- Login com dois perfis, gerente e atendente
- Painel com o faturamento do mês
- No módulo 10: usuários, histórico do estoque, agenda e fotos do veículo

## Módulos

| Nº | Módulo | Aulas | O que você faz |
|---|---|---|---|
| 1 | [Ambiente e primeiro programa](#modulo-1) | 1 a 6 | instala as ferramentas e escreve o primeiro programa |
| 2 | [Fundamentos de C#](#modulo-2) | 7 a 23 | variáveis, decisões, repetições, métodos e listas |
| 3 | [Orientação a objetos e LINQ](#modulo-3) | 24 a 37 | classes, regras de negócio e consultas com LINQ |
| 4 | [SQL Server](#modulo-4) | 38 a 51 | tabelas, consultas, junções e transações |
| 5 | [API com ASP.NET Core](#modulo-5) | 52 a 68 | a API da oficina, com banco, validação e testes |
| 6 | [Base da web](#modulo-6) | 69 a 75 | HTML, CSS, JavaScript e TypeScript |
| 7 | [React](#modulo-7) | 76 a 93 | as telas do sistema, ligadas à API |
| 8 | [Programar com IA](#modulo-8) | 94 a 102 | Claude Code: pedir, revisar, recusar e testar |
| 9 | [Sistema final com IA](#modulo-9) | 103 a 123 | o sistema completo, do requisito ao Docker |
| 10 | [Evoluir o sistema com o Claude Code no VS Code](#modulo-10) | 124 a 136 | quatro melhorias com o Claude Code no VS Code (só na Udemy) |

## Como usar

1. Assista à aula e digite o código junto, sem copiar e colar.
2. Se travar, compare com a pasta da aula.
3. Faça os exercícios e confira o resultado com os casos de teste.

Para baixar tudo de uma vez, clique em **Code** e em **Download ZIP**. Com o Git instalado:

```bash
git clone https://github.com/MarcosProchnow/curso-fullstack-csharp.git
```

### Módulos 1 a 4

Cada pasta funciona sozinha. Nas aulas de C#, entre na pasta do projeto, onde está o arquivo `.csproj`, e digite `dotnet run`. Nas aulas de SQL, execute o arquivo `.sql` com o `sqlcmd`.

### Módulo 5 em diante

O projeto é um só e cresce a cada aula. A pasta traz os arquivos que a aula criou ou mudou, no mesmo caminho em que ficam na sua pasta `oficina`. Siga na ordem: uma pasta sozinha não executa.

Quando a aula muda o banco, a migração não vem pronta. Você gera a sua, com o comando que está na página da aula.

## Ferramentas

| Ferramenta | A partir de |
|---|---|
| .NET 10 e VS Code com a extensão C# Dev Kit | aulas 2 e 3 |
| SQL Server 2025 e `sqlcmd` 1.11 ou mais novo | aula 38 (Windows) ou 39 (Mac e Linux) |
| Node.js 26 (LTS) | aula 71 |
| Claude Code, opcional e pago | aula 94 |
| Docker | aula 39 no Mac e no Linux, aula 122 no Windows |

Sem o Claude Code também dá para acompanhar: o código de cada aula está aqui.

## Aulas

<a id="modulo-1"></a>

### Módulo 1: Ambiente e primeiro programa

| Aula | Assunto |
|---|---|
| 1 | [O sistema que você vai construir](aula-01/README.md) |
| 2 | [Instalar o .NET e o VS Code no Windows](aula-02/README.md) |
| 3 | [Instalar o .NET e o VS Code no Mac e no Linux](aula-03/README.md) |
| 4 | [Primeiro programa em C#](aula-04/README.md) |
| 5 | [Depurar passo a passo](aula-05/README.md) |
| 6 | [Salvar o projeto no Git e no GitHub](aula-06/README.md) |

<a id="modulo-2"></a>

### Módulo 2: Fundamentos de C#

| Aula | Assunto |
|---|---|
| 7 | [Variáveis e tipos](aula-07/README.md) |
| 8 | [Dinheiro sem erro de centavo: decimal](aula-08/README.md) |
| 9 | [Texto e interpolação](aula-09/README.md) |
| 10 | [Ler do teclado e converter](aula-10/README.md) |
| 11 | [Datas e prazos](aula-11/README.md) |
| 12 | [Decisões com if e else](aula-12/README.md) |
| 13 | [Escolhas com switch](aula-13/README.md) |
| 14 | [Exercício 01: Desconto do balcão](aula-14/README.md) |
| 15 | [Repetir com while e validar a entrada](aula-15/README.md) |
| 16 | [Contar com for](aula-16/README.md) |
| 17 | [Exercício 02: Tabela de parcelas](aula-17/README.md) |
| 18 | [Métodos: dar nome a uma tarefa](aula-18/README.md) |
| 19 | [Parâmetros e retorno](aula-19/README.md) |
| 20 | [Listas e foreach](aula-20/README.md) |
| 21 | [Dicionários: achar pela chave](aula-21/README.md) |
| 22 | [Exceções: quando algo dá errado](aula-22/README.md) |
| 23 | [Exercício 03: Orçamento no terminal](aula-23/README.md) |

<a id="modulo-3"></a>

### Módulo 3: Orientação a objetos e LINQ

| Aula | Assunto |
|---|---|
| 24 | [Classes e objetos](aula-24/README.md) |
| 25 | [Construtores: nascer válido](aula-25/README.md) |
| 26 | [Propriedades](aula-26/README.md) |
| 27 | [Encapsulamento: proteger a regra](aula-27/README.md) |
| 28 | [Enum: os estados da ordem](aula-28/README.md) |
| 29 | [Nulos: o valor que não veio](aula-29/README.md) |
| 30 | [Records: dados que não mudam](aula-30/README.md) |
| 31 | [Composição: a ordem tem itens](aula-31/README.md) |
| 32 | [Interfaces: combinar o que será feito](aula-32/README.md) |
| 33 | [Herança e quando evitar](aula-33/README.md) |
| 34 | [Exercício 04: Ordem de serviço com estados](aula-34/README.md) |
| 35 | [LINQ: filtrar e ordenar](aula-35/README.md) |
| 36 | [LINQ: agrupar e somar](aula-36/README.md) |
| 37 | [Exercício 05: Relatório da oficina no terminal](aula-37/README.md) |

<a id="modulo-4"></a>

### Módulo 4: SQL Server

| Aula | Assunto |
|---|---|
| 38 | [Instalar o SQL Server no Windows](aula-38/README.md) |
| 39 | [SQL Server em Docker no Mac e no Linux](aula-39/README.md) |
| 40 | [Criar tabelas e escolher tipos](aula-40/README.md) |
| 41 | [Chaves e relacionamentos](aula-41/README.md) |
| 42 | [Inserir dados](aula-42/README.md) |
| 43 | [Alterar e excluir com segurança](aula-43/README.md) |
| 44 | [Consultar com SELECT](aula-44/README.md) |
| 45 | [Exercício 06: Consultas do balcão](aula-45/README.md) |
| 46 | [JOIN: juntar tabelas](aula-46/README.md) |
| 47 | [LEFT JOIN: o que ficou sem par](aula-47/README.md) |
| 48 | [Totais com GROUP BY](aula-48/README.md) |
| 49 | [Transações: tudo ou nada](aula-49/README.md) |
| 50 | [Índices: a primeira noção](aula-50/README.md) |
| 51 | [Exercício 07: Relatório da oficina em SQL](aula-51/README.md) |

<a id="modulo-5"></a>

### Módulo 5: API com ASP.NET Core

| Aula | Assunto |
|---|---|
| 52 | [O que é uma API](aula-52/README.md) |
| 53 | [Primeira rota no ar](aula-53/README.md) |
| 54 | [Entity Framework: ligar classe e tabela](aula-54/README.md) |
| 55 | [Migrações: o banco acompanha o código](aula-55/README.md) |
| 56 | [Listar e buscar por código](aula-56/README.md) |
| 57 | [Filtrar e paginar sem abrir brecha](aula-57/README.md) |
| 58 | [Cadastrar pela API](aula-58/README.md) |
| 59 | [Alterar e excluir pela API](aula-59/README.md) |
| 60 | [Exercício 08: API de peças](aula-60/README.md) |
| 61 | [DTO: o que entra e o que sai](aula-61/README.md) |
| 62 | [Validar o que chega](aula-62/README.md) |
| 63 | [Códigos de erro que ajudam](aula-63/README.md) |
| 64 | [Estados da ordem: a regra dentro da classe](aula-64/README.md) |
| 65 | [Serviços e injeção de dependência](aula-65/README.md) |
| 66 | [Testes de unidade com xUnit](aula-66/README.md) |
| 67 | [Testes da API com banco de verdade](aula-67/README.md) |
| 68 | [Exercício 09: API da ordem de serviço](aula-68/README.md) |

<a id="modulo-6"></a>

### Módulo 6: Base da web

| Aula | Assunto |
|---|---|
| 69 | [HTML: a estrutura da página](aula-69/README.md) |
| 70 | [CSS: organizar a tela](aula-70/README.md) |
| 71 | [JavaScript para quem já sabe C#](aula-71/README.md) |
| 72 | [Listas e objetos em JavaScript](aula-72/README.md) |
| 73 | [Esperar a resposta: async e fetch](aula-73/README.md) |
| 74 | [TypeScript: tipos também na tela](aula-74/README.md) |
| 75 | [Exercício 10: Página de clientes sem framework](aula-75/README.md) |

<a id="modulo-7"></a>

### Módulo 7: React

| Aula | Assunto |
|---|---|
| 76 | [Criar o projeto React com Vite](aula-76/README.md) |
| 77 | [Componentes: dividir a tela](aula-77/README.md) |
| 78 | [Props: passar dados](aula-78/README.md) |
| 79 | [Estado: a tela que muda](aula-79/README.md) |
| 80 | [Eventos: reagir ao usuário](aula-80/README.md) |
| 81 | [Mostrar listas e condições](aula-81/README.md) |
| 82 | [Exercício 11: Quadro de ordens](aula-82/README.md) |
| 83 | [Buscar dados da API e liberar o CORS](aula-83/README.md) |
| 84 | [Carregando, erro e lista vazia](aula-84/README.md) |
| 85 | [Rotas: várias telas](aula-85/README.md) |
| 86 | [Telas de veículos e ordens](aula-86/README.md) |
| 87 | [Formulário de cadastro](aula-87/README.md) |
| 88 | [Erros da API no formulário](aula-88/README.md) |
| 89 | [Componentes reaproveitáveis: botão, campo e aviso](aula-89/README.md) |
| 90 | [Componentes reaproveitáveis: tabela](aula-90/README.md) |
| 91 | [Criar o próprio hook](aula-91/README.md) |
| 92 | [Testar uma tela](aula-92/README.md) |
| 93 | [Exercício 12: Tela de peças](aula-93/README.md) |

<a id="modulo-8"></a>

### Módulo 8: Programar com IA

| Aula | Assunto |
|---|---|
| 94 | [Claude Code: instalar e entender o custo](aula-94/README.md) |
| 95 | [Permissões: o que a IA pode fazer](aula-95/README.md) |
| 96 | [Entender um projeto com ajuda da IA](aula-96/README.md) |
| 97 | [CLAUDE.md: o contexto do projeto](aula-97/README.md) |
| 98 | [Planejar antes de mudar](aula-98/README.md) |
| 99 | [Revisar cada mudança](aula-99/README.md) |
| 100 | [Quando a IA erra](aula-100/README.md) |
| 101 | [Skills: repetir o que deu certo](aula-101/README.md) |
| 102 | [Exercício 13: Revisão de uma proposta da IA](aula-102/README.md) |

<a id="modulo-9"></a>

### Módulo 9: Sistema final com IA

| Aula | Assunto |
|---|---|
| 103 | [Do pedido ao requisito](aula-103/README.md) |
| 104 | [Modelo de dados do sistema](aula-104/README.md) |
| 105 | [Orçamento: itens na API](aula-105/README.md) |
| 106 | [Orçamento: desconto e total na API](aula-106/README.md) |
| 107 | [Nova ordem: tela](aula-107/README.md) |
| 108 | [Orçamento: tela](aula-108/README.md) |
| 109 | [Aprovação: API](aula-109/README.md) |
| 110 | [Aprovação: tela](aula-110/README.md) |
| 111 | [Estoque: API](aula-111/README.md) |
| 112 | [Estoque: tela](aula-112/README.md) |
| 113 | [Login: usuários e senha protegida](aula-113/README.md) |
| 114 | [Login: sessão na API](aula-114/README.md) |
| 115 | [Login: tela de entrada](aula-115/README.md) |
| 116 | [Login: exigir em todas as rotas](aula-116/README.md) |
| 117 | [Perfis: atendente e gerente](aula-117/README.md) |
| 118 | [Painel: API](aula-118/README.md) |
| 119 | [Painel: tela](aula-119/README.md) |
| 120 | [A consulta lenta](aula-120/README.md) |
| 121 | [Testes automáticos no GitHub Actions](aula-121/README.md) |
| 122 | [Publicar com Docker](aula-122/README.md) |
| 123 | [Entrega final e próximos passos](aula-123/README.md) |

<a id="modulo-10"></a>

### Módulo 10 (extra): Evoluir o sistema com o Claude Code no VS Code

| Aula | Assunto |
|---|---|
| 124 | [Claude Code no VS Code: instalar e começar no modo certo](aula-124/README.md) |
| 125 | [Pedir pelo editor: arquivo, linhas e erro](aula-125/README.md) |
| 126 | [Planejar e revisar no editor](aula-126/README.md) |
| 127 | [Usuários: API](aula-127/README.md) |
| 128 | [Usuários: tela](aula-128/README.md) |
| 129 | [Histórico do estoque: API](aula-129/README.md) |
| 130 | [Histórico do estoque: tela](aula-130/README.md) |
| 131 | [Agenda: API](aula-131/README.md) |
| 132 | [Agenda: a chegada do carro](aula-132/README.md) |
| 133 | [Agenda: tela](aula-133/README.md) |
| 134 | [Fotos do veículo: API](aula-134/README.md) |
| 135 | [Fotos do veículo: tela](aula-135/README.md) |
| 136 | [Exercício 14: Trocar a minha senha](aula-136/README.md) |

## Exercícios

Cada pasta tem o enunciado e os casos de teste. Quase todas trazem também o ponto de partida, na pasta `inicial`.

| Nº | Exercício | Aula |
|---|---|---|
| 01 | [Desconto do balcão](exercicios/01-desconto-do-balcao/README.md) | 14 |
| 02 | [Tabela de parcelas](exercicios/02-tabela-de-parcelas/README.md) | 17 |
| 03 | [Orçamento no terminal](exercicios/03-orcamento-no-terminal/README.md) | 23 |
| 04 | [Ordem de serviço com estados](exercicios/04-ordem-com-estados/README.md) | 34 |
| 05 | [Relatório da oficina no terminal](exercicios/05-relatorio-da-oficina/README.md) | 37 |
| 06 | [Consultas do balcão](exercicios/06-consultas-do-balcao/README.md) | 45 |
| 07 | [Relatório da oficina em SQL](exercicios/07-relatorio-em-sql/README.md) | 51 |
| 08 | [API de peças](exercicios/08-api-de-pecas/README.md) | 60 |
| 09 | [API da ordem de serviço](exercicios/09-api-da-ordem/README.md) | 68 |
| 10 | [Página de clientes sem framework](exercicios/10-pagina-sem-framework/README.md) | 75 |
| 11 | [Quadro de ordens](exercicios/11-quadro-de-ordens/README.md) | 82 |
| 12 | [Tela de peças](exercicios/12-tela-de-pecas/README.md) | 93 |
| 13 | [Revisão de uma proposta da IA](exercicios/13-revisao-de-proposta/README.md) | 102 |
| 14 | [Trocar a minha senha](exercicios/14-trocar-a-minha-senha/README.md) | 136 |

As resoluções comentadas estão no curso da Udemy. Tente antes: os casos de teste dizem se você acertou.

**Atenção:** o sistema continua em cima dos exercícios. O ponto de partida do exercício 13 e o código a partir da aula 98 já contêm o que os exercícios 08, 09 e 12 pedem. Faça os exercícios na ordem, antes de abrir essas pastas.

## Senhas e dados

Nenhuma senha de verdade está neste repositório: as dos testes são inventadas. O arquivo `.env.exemplo` mostra os nomes que você preenche no seu `.env`, que nunca vai para o Git.

A oficina, os clientes, os telefones e as placas são fictícios.

## Licença

- **Código:** [licença MIT](LICENSE). Pode usar, mudar e pôr no seu projeto, inclusive comercial, mantendo o aviso da licença.
- **Textos, enunciados e imagens:** [direitos reservados](LICENCA-TEXTOS.md), com uso livre para o seu estudo. Para publicar em outro curso, livro ou site, peça autorização.

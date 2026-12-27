# Full Stack com C#, SQL Server, React e IA

Material de apoio do curso do canal **Professor Prochnow** no YouTube: o código de cada aula, os enunciados e os casos de teste dos exercícios.

[Assistir às aulas](https://www.youtube.com/playlist?list=PLGDs9M0erl9o)

## Como usar

1. Assista à aula e digite o código junto, sem copiar e colar.
2. Se travar, compare com a pasta da aula.
3. Faça os exercícios e confira o resultado com os casos de teste.

Para baixar tudo de uma vez, clique em **Code** e em **Download ZIP**. Com o Git instalado:

```bash
git clone https://github.com/MarcosProchnow/curso-fullstack-csharp.git
```

## Ferramentas

- .NET 10 e VS Code com a extensão C# Dev Kit (aulas 2 e 3).
- SQL Server 2025 e `sqlcmd` 1.11 ou mais novo, a partir do módulo 4.
- Node.js 26 (LTS), a partir da aula 71.

Para executar o código de uma aula em C#, entre na pasta do projeto, onde está o arquivo `.csproj`, e digite `dotnet run`.

Nos módulos 5 e 6, o projeto é um só e cresce a cada aula. A pasta da aula traz os arquivos que ela criou ou mudou, no mesmo caminho em que ficam na sua pasta `oficina`.

## Aulas

### Módulo 1: Ambiente e primeiro programa

| Aula | Assunto |
|---|---|
| 1 | [O sistema que você vai construir](aula-01/README.md) |
| 2 | [Instalar o .NET e o VS Code no Windows](aula-02/README.md) |
| 3 | [Instalar o .NET e o VS Code no Mac e no Linux](aula-03/README.md) |
| 4 | [Primeiro programa em C#](aula-04/README.md) |
| 5 | [Depurar passo a passo](aula-05/README.md) |
| 6 | [Salvar o projeto no Git e no GitHub](aula-06/README.md) |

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

### Módulo 4: SQL Server

| Aula | Assunto |
|---|---|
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

## Exercícios

Cada pasta tem o enunciado, o ponto de partida (`inicial`) e os casos de teste (`testes`).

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

As soluções não estão aqui, de propósito: tente resolver e use os casos de teste para saber se acertou.

A oficina, os clientes, os telefones e as placas são fictícios. Os vídeos saem aos poucos, às quartas e sextas, e este repositório cresce com o curso.

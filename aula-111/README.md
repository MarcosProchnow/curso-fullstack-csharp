# Aula 111: Estoque: API

Baixe o estoque na aprovação: todas as peças ou nenhuma, sem que duas ordens levem a mesma.

**Antes de trocar o código, conclua ou cancele as ordens aprovadas.** Elas não baixaram o estoque, e um cancelamento devolveria peças que nunca saíram.

**A linha que decide:** a condição p.Estoque >= item.Quantidade fica dentro do UPDATE.

**Um defeito foi colocado de propósito** nesta aula, para mostrar o teste que percebe. Desfaça com git restore, como no vídeo.

No Windows, use os comandos da aula 67 no lugar do ./testar.sh.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [api/Dominio/Erros.cs](api/Dominio/Erros.cs)
- [api/Regras/GerenciadorDeOrdens.cs](api/Regras/GerenciadorDeOrdens.cs)
- [api/Rotas/OrdensRotas.cs](api/Rotas/OrdensRotas.cs)
- [api/Rotas/PecasRotas.cs](api/Rotas/PecasRotas.cs)
- [api/Rotas/TratadorDeErros.cs](api/Rotas/TratadorDeErros.cs)
- [testes/ApiDeTeste.cs](testes/ApiDeTeste.cs)
- [testes/CadastrosTestes.cs](testes/CadastrosTestes.cs)
- [testes/OrdensTestes.cs](testes/OrdensTestes.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

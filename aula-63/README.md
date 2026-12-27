# Aula 63: Códigos de erro que ajudam

Dê nome aos erros e responda 400, 404 ou 409 a partir de um lugar só. Entram os veículos e os serviços.

## Comandos desta aula

```bash
curl http://localhost:5080/api/clientes/999
dotnet ef migrations add VeiculosEServicos --project api
dotnet ef database update --project api
curl -i --json "@pedidos/uno.json" http://localhost:5080/api/veiculos
```

## No Windows

- no PowerShell, escreva curl.exe no lugar de curl

## Antes de copiar

O `api/Rotas/PecasRotas.cs` é a resposta do [exercício 08](../exercicios/08-api-de-pecas/README.md) e não está aqui. No seu, troque as respostas de erro pelas exceções, como em `VeiculosRotas.cs`.

**Atenção ao `api/Dados/Banco.cs`:** a configuração da peça também foi retirada. Se copiar o arquivo, ponha a sua de volta antes de criar a migração, senão ela apaga o índice único do código.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dominio/Cadastros.cs](api/Dominio/Cadastros.cs)
- [api/Dominio/Erros.cs](api/Dominio/Erros.cs)
- [api/Dominio/Placa.cs](api/Dominio/Placa.cs)
- [api/Dominio/Relogio.cs](api/Dominio/Relogio.cs)
- [api/Program.cs](api/Program.cs)
- [api/Rotas/ClientesRotas.cs](api/Rotas/ClientesRotas.cs)
- [api/Rotas/ServicosRotas.cs](api/Rotas/ServicosRotas.cs)
- [api/Rotas/TratadorDeErros.cs](api/Rotas/TratadorDeErros.cs)
- [api/Rotas/Validacao.cs](api/Rotas/Validacao.cs)
- [api/Rotas/VeiculosRotas.cs](api/Rotas/VeiculosRotas.cs)
- [pedidos/uno.json](pedidos/uno.json)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

# Aula 113: Login: usuários e senha protegida

Crie os usuários com a senha protegida e instale o sistema sem nenhuma senha no código.

## A migração você gera, na raiz do projeto, com a API desligada

```
dotnet ef migrations add Usuarios --project api --output-dir Dados/Migracoes
dotnet ef database update --project api
```

**Guardar as senhas, no Mac e no Linux:** depois do read, digite a senha. Ela não aparece.

```
read -rs SENHA
dotnet user-secrets set SenhaGerente "$SENHA" --project api > /dev/null
read -rs SENHA
dotnet user-secrets set SenhaAtendente "$SENHA" --project api > /dev/null
```

## No Windows, no PowerShell 7

```
$SENHA = Read-Host -MaskInput
dotnet user-secrets set SenhaGerente "$SENHA" --project api | Out-Null
$SENHA = Read-Host -MaskInput
dotnet user-secrets set SenhaAtendente "$SENHA" --project api | Out-Null
```

## Instalar

```
dotnet run --project api -- instalar
```

Use 12 caracteres ou mais, uma senha diferente para cada usuário e nenhuma que você já use em outro lugar.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [.env.exemplo](.env.exemplo)
- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dados/Instalacao.cs](api/Dados/Instalacao.cs)
- [api/Dominio/Cadastros.cs](api/Dominio/Cadastros.cs)
- [api/Program.cs](api/Program.cs)
- [api/Regras/Acesso.cs](api/Regras/Acesso.cs)
- [testes/AcessoTestes.cs](testes/AcessoTestes.cs)
- [testes/ApiDeTeste.cs](testes/ApiDeTeste.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

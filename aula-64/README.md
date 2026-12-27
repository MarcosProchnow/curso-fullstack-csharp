# Aula 64: Estados da ordem: a regra dentro da classe

Tranque o estado da ordem de serviço dentro da classe e recuse mudança fora de hora.

## Comandos desta aula

```bash
curl http://localhost:5080/api/ensaio
dotnet ef migrations add Ordens --project api
dotnet ef database update --project api
```

A rota /api/ensaio existe só durante a aula. No fim, ela é apagada.

## No Windows

- no PowerShell, escreva curl.exe no lugar de curl

## Antes de copiar

**Atenção ao `api/Dados/Banco.cs`:** a configuração da peça foi retirada, porque faz parte da resposta do [exercício 08](../exercicios/08-api-de-pecas/README.md). Se copiar o arquivo, ponha a sua de volta antes de criar a migração, senão ela apaga o índice único do código.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Dominio/Ordem.cs](api/Dominio/Ordem.cs)
- [api/Program.cs](api/Program.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

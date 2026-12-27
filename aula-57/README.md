# Aula 57: Filtrar e paginar sem abrir brecha

Busque por nome e entregue a lista em páginas, sem abrir brecha para SQL injection.

## Comandos desta aula

```bash
curl "http://localhost:5080/api/clientes?busca=ana"
curl -G --data-urlencode "busca=' OR 1=1 --" http://localhost:5080/api/clientes
curl "http://localhost:5080/api/clientes?tamanho=2&pagina=2"
dotnet ef migrations add BuscaDeClientes --project api
dotnet ef database update --project api
```

## No Windows

- no PowerShell, escreva curl.exe no lugar de curl

A busca com o texto colado no SQL, do começo da aula, existe só para mostrar o perigo. Não use em nenhum projeto.

## Arquivos da aula

- [api/Dados/Banco.cs](api/Dados/Banco.cs)
- [api/Rotas/ClientesRotas.cs](api/Rotas/ClientesRotas.cs)
- [api/Rotas/Pagina.cs](api/Rotas/Pagina.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

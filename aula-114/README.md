# Aula 114: Login: sessão na API

Crie a sessão com um cookie protegido, responda sempre a mesma frase para o login errado e bloqueie quem insiste.

## Entrar pelo terminal, sem mostrar a senha

```
read -rs SENHA
curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5080/api/sessao -c ../sessao.txt --json "{\"login\":\"gerente\",\"senha\":\"$SENHA\"}"
```

O arquivo sessao.txt vale como a sua entrada no sistema. Apague ao terminar.

No Windows, faça este teste pela tela, na próxima aula.

## Arquivos da aula

- [api/Program.cs](api/Program.cs)
- [api/Regras/Acesso.cs](api/Regras/Acesso.cs)
- [api/Rotas/SessaoRotas.cs](api/Rotas/SessaoRotas.cs)
- [testes/AcessoTestes.cs](testes/AcessoTestes.cs)
- [testes/ApiDeTeste.cs](testes/ApiDeTeste.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

# Aula 121: Testes automáticos no GitHub Actions

Faça o GitHub testar cada mudança em um computador vazio, com senhas sorteadas a cada execução.

**Enviar para o seu GitHub:** crie um repositório vazio na sua conta e troque ENDERECO pelo endereço dele.

```
git check-ignore .env
git remote add origin ENDERECO
git push -u origin main
```

O check-ignore precisa repetir o nome .env. Se não aparecer nada, não envie: a senha iria junto.

O fluxo vermelho só avisa. Para impedir a mudança, crie uma regra para a branch main, nas configurações do repositório. Confira os limites do seu plano na página do GitHub.

**Um defeito foi colocado de propósito** nesta aula, para mostrar o teste que percebe. Desfaça com git restore, como no vídeo.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [.github/workflows/testes.yml](.github/workflows/testes.yml)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

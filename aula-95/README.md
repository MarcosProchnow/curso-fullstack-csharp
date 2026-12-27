# Aula 95: Permissões: o que a IA pode fazer

Escolha quando a IA pergunta e escreva as regras do projeto: o que é livre, o que precisa de resposta e o que é proibido.

## Começar no modo manual

```
claude --permission-mode manual
```

**Para o projeto sempre abrir no manual pelo terminal**, acrescente dentro de permissions:

```
"defaultMode": "default"
```

**Por que cada comando aparece duas vezes?** No Windows, o Claude Code pode usar o PowerShell, e a regra escrita para o Bash não vale para ele.

**Cuidado com o asterisco no fim:** Bash(git diff *) parece só leitura, mas git diff com a opção --output grava um arquivo. Prefira o comando inteiro.

A regra não é um cofre: senha de verdade fica fora da pasta do projeto.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

A ferramenta muda rápido. Este texto foi conferido em 25/12/2026. Na dúvida, vale a página oficial: https://code.claude.com/docs

## Arquivos da aula

- [.claude/settings.json](.claude/settings.json)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

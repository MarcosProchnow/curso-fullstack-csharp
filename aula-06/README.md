# Aula 6: Salvar o projeto no Git e no GitHub

Guarde versões do código com o Git e envie uma cópia para o GitHub.

## Instalar o Git

```bash
Windows: winget install --id Git.Git -e --source winget
Ubuntu: sudo apt install git
Mac: digite git --version e aceite a instalação
```

## Uma vez só

- git config --global user.name "Seu Nome"
- git config --global user.email "SEU-EMAIL-DO-GITHUB"
- git init -b main
- dotnet new gitignore
- git remote add origin https://github.com/SEU-USUARIO/curso-csharp.git
- git push -u origin main (depois do primeiro commit)

## A cada mudança

```bash
git add .
git commit -m "O que mudou"
git push
```

## Páginas oficiais

- https://git-scm.com/downloads
- https://github.com/signup
- https://github.com/settings/emails

## Para se aprofundar, o curso gratuito de Git e GitHub do canal

- https://www.youtube.com/playlist?list=PLT45dMSb2C_I

## Arquivos da aula

- [.gitignore](.gitignore)
- [conta/Program.cs](conta/Program.cs)
- [ola/Program.cs](ola/Program.cs)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

# Aula 39: SQL Server em Docker no Mac e no Linux

Suba o SQL Server em um contêiner, no Mac ou no Linux, e faça a primeira consulta.

## Comandos desta aula

```bash
docker compose version
echo "SENHA_BANCO=Aa$(openssl rand -hex 16)" > .env
echo ".env" > .gitignore
docker compose up -d --wait
source .env
SQLCMDPASSWORD=$SENHA_BANCO sqlcmd config add-user --name oficina --username sa --password-encryption none
sqlcmd config add-endpoint --name oficina --address localhost --port 14330
sqlcmd config add-context --name oficina --endpoint oficina --user oficina
sqlcmd --ascii -i primeira.sql
docker compose stop
```

## Instalar o sqlcmd no Mac

```bash
brew install sqlcmd
```

## Instalar o sqlcmd no Linux

```bash
curl -LO https://github.com/microsoft/go-sqlcmd/releases/download/v1.11.0/sqlcmd-linux-amd64.tar.bz2
sudo tar -xjf sqlcmd-linux-amd64.tar.bz2 -C /usr/local/bin sqlcmd
sqlcmd --version
```

## Páginas oficiais

- https://docs.docker.com/get-started/get-docker/
- https://learn.microsoft.com/pt-br/sql/tools/sqlcmd/sqlcmd-download-install

Cuidado: docker compose down -v apaga os dados do banco.

## Arquivos da aula

- [compose.yaml](compose.yaml)
- [primeira.sql](primeira.sql)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

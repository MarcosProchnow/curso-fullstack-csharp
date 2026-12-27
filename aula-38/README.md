# Aula 38: Instalar o SQL Server no Windows

Instale o SQL Server e o sqlcmd no Windows e faça a primeira consulta.

## Comandos desta aula

```bash
Get-Service MSSQLSERVER
sqlcmd --version
mkdir oficina
sqlcmd --ascii -i primeira.sql
```

## Páginas oficiais

- SQL Server 2025, edição Standard Developer: https://www.microsoft.com/pt-br/sql-server/sql-server-downloads
- sqlcmd 1.11 ou mais novo, arquivo que termina em amd64.msi: https://github.com/microsoft/go-sqlcmd/releases
- A instalação falhou no fim? Correção do tamanho de setor do disco: https://learn.microsoft.com/pt-br/troubleshoot/sql/database-engine/database-file-operations/troubleshoot-os-4kb-disk-sector-size

O sqlcmd do winget ainda pode ser uma versão anterior à 1.11, sem a opção --ascii.

Usa Mac ou Linux? Vá para a aula 39.

## Atenção

Os comandos no Windows e as telas do instalador ainda não foram testados neste curso. As consultas foram executadas em um SQL Server 2025, no Mac. Se uma tela estiver diferente, siga o que o instalador mostrar.

## Arquivos da aula

- [primeira.sql](primeira.sql)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

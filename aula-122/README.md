# Aula 122: Publicar com Docker

Suba banco, API e tela com um comando, em uma cópia limpa, e prove que os dados sobrevivem.

Abra http://localhost:8080 e entre como gerente ou atendente.

**Cuidado:** docker compose down guarda os dados. Com -v no fim, apaga o banco.

**No Windows:** funciona com o Docker Desktop. Se o seu SQL Server instalado estiver ligado, não há conflito: o do Docker usa a porta 14330.

O sistema só abre no seu computador, de propósito. Para a internet, faltam HTTPS, cópia de segurança e atualizações.

## Arquivos da aula

- [.dockerignore](.dockerignore)
- [.env.exemplo](.env.exemplo)
- [api/Dados/Exemplos.cs](api/Dados/Exemplos.cs)
- [api/Dados/Instalacao.cs](api/Dados/Instalacao.cs)
- [api/Dockerfile](api/Dockerfile)
- [api/Program.cs](api/Program.cs)
- [compose.yaml](compose.yaml)
- [oficina-web/.dockerignore](oficina-web/.dockerignore)
- [oficina-web/Dockerfile](oficina-web/Dockerfile)
- [oficina-web/nginx.conf](oficina-web/nginx.conf)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o

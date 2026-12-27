# Oficina Modelo

API em C# com .NET 10, banco SQL Server e telas em React com TypeScript. A oficina é fictícia, e os dados são inventados.

## Comandos

- Testes da API: `./testar.sh`
- Testes das telas: `npm test`, em `oficina-web`
- Antes de dizer que terminou uma tela: `npm run lint` e `npm run build`, em `oficina-web`

## Regras

- Dinheiro é `decimal`, e a conta é feita na API. A tela só mostra.
- Regra de negócio fica em `api/Dominio`. A rota recebe e responde.
- Permissão é conferida na API. Esconder o botão não basta.
- Datas são guardadas com fuso. O dia é sempre o de Brasília, por `Relogio`.
- Mudou uma classe do banco: crie uma migração nova. Não altere as que já existem.
- Mudou o contrato da API: atualize `oficina-web/src/tipos.ts`.
- Toda regra nova tem um teste que falha sem ela.
- Senha não vai para o código, para o Git nem para a conversa.

## Como trabalhar

- Apresente um plano antes de mudar mais de um arquivo.
- Mude só o que foi pedido. Encontrou outro problema? Conte, sem corrigir.
- As regras do sistema estão em `docs/requisitos.md`. Se faltar uma resposta lá, pergunte.
- Não instale pacote novo sem perguntar.

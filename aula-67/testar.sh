#!/bin/bash
# Executa os testes da API em um banco separado, criado e apagado no SQL Server do compose.
set -euo pipefail
cd "$(dirname "$0")"
if [ -z "${OFICINA_TESTES_SQL:-}" ]; then
  [ -f .env ] || { echo "Copie .env.exemplo para .env e preencha as senhas."; exit 1; }
  docker compose up -d --wait banco
  export OFICINA_TESTES_SQL="Server=127.0.0.1,14330;User Id=sa;Password=$(sed -n 's/^SENHA_BANCO=//p' .env);TrustServerCertificate=true"
fi
dotnet test --project testes "$@"

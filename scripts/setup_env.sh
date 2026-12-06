#!/usr/bin/env bash
# Creates the .env file with a random SQL Server password (only if .env does not exist yet).
set -euo pipefail
cd "$(dirname "$0")/.."

if [ -f .env ]; then
  echo ".env already exists - nothing to do."
  exit 0
fi

PASSWORD="Aa1$(openssl rand -hex 12)"
printf 'MSSQL_SA_PASSWORD=%s\n' "$PASSWORD" > .env
chmod 600 .env
echo ".env created (random password, not shown on purpose)."

#!/usr/bin/env bash
# Automated support tooling for incidents: one command that collects the first facts an on-call
# engineer needs (is the app alive? is the database reachable? what do the logs say?) and
# prints a likely cause that points to the runbook.
#
#   ./scripts/triage.sh                              # app started with "dotnet run" (port 5080, container sqlserver2)
#   APP_URL=http://localhost:5081 DB_CONTAINER=trainingapp-db-1 ./scripts/triage.sh   # docker compose stack
APP_URL="${APP_URL:-http://localhost:5080}"
DB_CONTAINER="${DB_CONTAINER:-sqlserver2}"

code() { curl -s -o /dev/null -m 5 -w "%{http_code}" "$1" 2>/dev/null || true; }

echo "=== TRIAGE  $(date -u '+%Y-%m-%d %H:%M:%S') UTC ==="
LIVE=$(code "$APP_URL/health/live");   [ -z "$LIVE" ] && LIVE=000
READY=$(code "$APP_URL/health/ready"); [ -z "$READY" ] && READY=000
echo "App liveness  (/health/live)  : HTTP $LIVE"
echo "App readiness (/health/ready) : HTTP $READY"
echo
echo "--- SLIs from /metrics ---"
curl -s -m 5 "$APP_URL/metrics" 2>/dev/null || echo "(no answer)"
echo; echo
echo "--- Containers ---"
sudo docker ps -a --format 'table {{.Names}}\t{{.Status}}\t{{.Ports}}' 2>/dev/null || echo "(docker not available)"
echo
echo "--- Last 15 log lines of $DB_CONTAINER ---"
sudo docker logs "$DB_CONTAINER" --tail 15 2>&1 || echo "(container not found)"
echo
echo "=== LIKELY CAUSE ==="
DB_STATE=$(sudo docker inspect -f '{{.State.Running}}' "$DB_CONTAINER" 2>/dev/null || echo "missing")
if [ "$LIVE" != "200" ]; then
  echo "The app does not answer. -> docs/RUNBOOK.md, procedure R-02 (app is down)."
elif [ "$READY" = "503" ] && [ "$DB_STATE" != "true" ]; then
  echo "The database container is not running. -> docs/RUNBOOK.md, procedure R-01 (database down)."
elif [ "$READY" = "503" ]; then
  echo "The database container runs but the app cannot connect. -> check password/connection string, runbook R-03."
else
  echo "App and database both look healthy. Check /metrics above for SLO problems (runbook R-04)."
fi

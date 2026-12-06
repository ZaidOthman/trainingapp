#!/usr/bin/env bash
# Patch management check: lists vulnerable and outdated NuGet packages and the Docker base images in
# use, and writes a dated report to docs/patch-log/. Run it at least once a week (and before a release).
cd "$(dirname "$0")/.."
STAMP=$(date -u '+%Y-%m-%d')
OUT="docs/patch-log/patch_report_$STAMP.md"

{
  echo "# Patch report - $STAMP"
  echo
  for project in TrainingApp/TrainingApp.csproj TrainingApp.Tests/TrainingApp.Tests.csproj; do
    echo "## $project"
    echo "### Vulnerable packages (direct and indirect)"
    echo '```'
    dotnet list "$project" package --vulnerable --include-transitive 2>&1
    echo '```'
    echo "### Outdated packages"
    echo '```'
    dotnet list "$project" package --outdated 2>&1
    echo '```'
    echo
  done
  echo "## Base images used"
  echo '```'
  grep -h "^FROM" Dockerfile docker-compose.yml 2>/dev/null
  grep -h "image:" docker-compose.yml 2>/dev/null
  echo '```'
  echo
  echo "## Decision (write it yourself)"
  echo "| Finding | Action (patch now / schedule / accept) | Date done |"
  echo "|---------|----------------------------------------|-----------|"
  echo "| [fill in] | [fill in] | [fill in] |"
} | tee "$OUT"
echo
echo "Report saved to $OUT"

#!/usr/bin/env bash
# Collects measurable technical-debt signals so the register in docs/TECH_DEBT_REGISTER.md is based on facts.
cd "$(dirname "$0")/.."
STAMP=$(date -u '+%Y%m%d')
OUT="docs/evidence/tech_debt_signals_$STAMP.md"

{
  echo "# Technical debt signals - $STAMP"
  echo
  echo "## Outdated NuGet packages"
  echo '```'
  dotnet list TrainingApp/TrainingApp.csproj package --outdated 2>&1
  dotnet list TrainingApp.Tests/TrainingApp.Tests.csproj package --outdated 2>&1
  echo '```'
  echo
  echo "## Vulnerable NuGet packages"
  echo '```'
  dotnet list TrainingApp/TrainingApp.csproj package --vulnerable --include-transitive 2>&1
  echo '```'
  echo
  echo "## Code markers (TODO / FIXME / HACK) in the app"
  echo '```'
  grep -rn --include='*.cs' --include='*.cshtml' -E 'TODO|FIXME|HACK' TrainingApp --exclude-dir=bin --exclude-dir=obj --exclude-dir=Migrations || echo "(none)"
  echo '```'
  echo
  echo "## Inline style attributes in views (they force 'unsafe-inline' in the CSP)"
  echo '```'
  grep -rn 'style="' TrainingApp/Views | wc -l
  echo '```'
  echo
  echo "## 8 largest source files (lines) - big files are refactoring candidates"
  echo '```'
  find TrainingApp -name '*.cs' -not -path '*/bin/*' -not -path '*/obj/*' -not -path '*/Migrations/*' -exec wc -l {} + | sort -rn | head -9
  echo '```'
  echo
  echo "## Test count"
  echo '```'
  grep -rhc '\[Fact\]' TrainingApp.Tests --include='*.cs' | paste -sd+ | bc
  echo '```'
} | tee "$OUT"
echo
echo "Saved to $OUT"

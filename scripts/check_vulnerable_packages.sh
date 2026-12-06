#!/usr/bin/env bash
# Quality gate: fail when any NuGet package (including indirect ones) has a known vulnerability.
# Needs internet access (it asks the NuGet vulnerability database).
cd "$(dirname "$0")/.."
status=0
for project in TrainingApp/TrainingApp.csproj TrainingApp.Tests/TrainingApp.Tests.csproj; do
  echo "== $project =="
  output=$(dotnet list "$project" package --vulnerable --include-transitive 2>&1) || true
  echo "$output"
  if echo "$output" | grep -q "has the following vulnerable packages"; then
    status=1
  fi
done

if [ "$status" -ne 0 ]; then
  echo "FAIL: vulnerable packages found. Update them (see docs/SECURITY_AND_PATCHING.md)."
  exit 1
fi
echo "PASS: no known-vulnerable packages."

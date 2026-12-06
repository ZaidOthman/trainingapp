#!/usr/bin/env python3
"""Policy validation for the deployment files (Dockerfile + docker-compose.yml).
Each rule prints PASS or FAIL. The script exits with 1 if any rule fails.
Usage: python3 scripts/policy_check.py"""
import re
import sys

results = []


def rule(name, ok, detail=""):
    results.append(ok)
    print(f"{'PASS' if ok else 'FAIL'}  {name}" + (f"   -> {detail}" if detail and not ok else ""))


docker = open("Dockerfile", encoding="utf-8").read()
compose = open("docker-compose.yml", encoding="utf-8").read()

# ---------- Dockerfile rules ----------
users = re.findall(r"^\s*USER\s+(\S+)", docker, re.M | re.I)
rule("DF-1 final image runs as a non-root user", bool(users) and users[-1].lower() not in ("root", "0"),
     f"last USER is {users[-1] if users else 'missing'}")

froms = re.findall(r"^\s*FROM\s+(\S+)", docker, re.M | re.I)
bad = [f for f in froms if ":" not in f or f.endswith(":latest")]
rule("DF-2 every base image has an explicit tag (never :latest)", not bad, ", ".join(bad))

rule("DF-3 the image defines a HEALTHCHECK", re.search(r"^\s*HEALTHCHECK\s", docker, re.M | re.I) is not None)

secrets = re.findall(r"^\s*(?:ENV|ARG)\s+\S*(?:PASSWORD|SECRET|TOKEN|KEY)\S*\s*=?\s*\S+", docker, re.M | re.I)
rule("DF-4 no password, secret or token is written in the Dockerfile", not secrets, "; ".join(secrets))

rule("DF-5 multi-stage build (build tools are not in the final image)", len(froms) >= 2)

# ---------- docker-compose rules ----------
pw_lines = [l.strip() for l in compose.splitlines()
            if "PASSWORD" in l.upper() and not l.strip().startswith("#")]
hardcoded = [l for l in pw_lines if "$" not in l]
rule("DC-1 passwords come from the .env file, never written in the compose file", not hardcoded, "; ".join(hardcoded))

rule("DC-2 the database port 1433 is not published to the host", not re.search(r'["\']?\d*:?1433:1433', compose))

# cut out the "app:" service block (2-space indentation)
match = re.search(r"^  app:\n((?:    .*\n|\n)+)", compose, re.M)
app_block = match.group(1) if match else ""
rule("DC-3 the app container drops all Linux capabilities", "cap_drop" in app_block and "ALL" in app_block)
rule("DC-4 the app container uses no-new-privileges", "no-new-privileges:true" in app_block)
rule("DC-5 the app container has a memory limit", "mem_limit" in app_block)
rule("DC-6 the app container has a CPU limit", re.search(r"^\s+cpus:", app_block, re.M) is not None)
rule("DC-7 the app container restarts automatically", "restart:" in app_block)

failed = results.count(False)
print(f"\n{len(results) - failed} of {len(results)} rules passed.")
sys.exit(1 if failed else 0)

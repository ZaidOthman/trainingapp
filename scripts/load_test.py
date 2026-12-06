#!/usr/bin/env python3
"""Simple load test + SLO check (standard library only, no installation needed).

Example:
  python3 scripts/load_test.py --url http://localhost:5080/Account/Login --requests 200 --concurrency 10

It sends many requests, measures the SLIs (availability and latency percentiles), compares them with
the SLO targets and exits with 1 when an SLO is broken. With --out it also writes a markdown report."""
import argparse
import json
import statistics
import sys
import time
import urllib.error
import urllib.request
from concurrent.futures import ThreadPoolExecutor
from datetime import datetime, timezone

parser = argparse.ArgumentParser()
parser.add_argument("--url", required=True)
parser.add_argument("--requests", type=int, default=200)
parser.add_argument("--concurrency", type=int, default=10)
parser.add_argument("--slo-availability", type=float, default=99.5, help="minimum percent of non-5xx answers")
parser.add_argument("--slo-p95-ms", type=float, default=500.0, help="maximum p95 latency in ms")
parser.add_argument("--out", help="write a markdown report to this file")
args = parser.parse_args()


def one_request(_):
    started = time.perf_counter()
    try:
        with urllib.request.urlopen(args.url, timeout=10) as response:
            status = response.status
    except urllib.error.HTTPError as error:
        status = error.code
    except Exception:
        status = 599  # connection problem / timeout counts as a failure
    return status, (time.perf_counter() - started) * 1000


wall_start = time.perf_counter()
with ThreadPoolExecutor(max_workers=args.concurrency) as pool:
    results = list(pool.map(one_request, range(args.requests)))
wall = time.perf_counter() - wall_start

latencies = sorted(ms for _, ms in results)
failures = sum(1 for status, _ in results if status >= 500)
availability = (len(results) - failures) / len(results) * 100


def percentile(p):
    return latencies[max(int(-(-p * len(latencies) // 100)) - 1, 0)]


p50, p95, p99 = percentile(50), percentile(95), percentile(99)
rps = len(results) / wall

availability_ok = availability >= args.slo_availability
latency_ok = p95 <= args.slo_p95_ms

lines = [
    f"Load test  : {args.url}",
    f"When (UTC) : {datetime.now(timezone.utc):%Y-%m-%d %H:%M:%S}",
    f"Requests   : {len(results)}  (concurrency {args.concurrency})",
    f"Duration   : {wall:.2f} s   ({rps:.1f} requests/second)",
    f"Latency ms : mean {statistics.mean(latencies):.1f} | p50 {p50:.1f} | p95 {p95:.1f} | p99 {p99:.1f} | max {latencies[-1]:.1f}",
    f"Failures   : {failures} (HTTP 5xx or no answer)",
    f"SLI availability : {availability:.2f}%   target >= {args.slo_availability}%   -> {'MET' if availability_ok else 'BROKEN'}",
    f"SLI p95 latency  : {p95:.1f} ms   target <= {args.slo_p95_ms:.0f} ms   -> {'MET' if latency_ok else 'BROKEN'}",
]
print("\n".join(lines))

# Show what the server itself measured (works when the URL belongs to this app).
try:
    base = args.url.split("/", 3)
    with urllib.request.urlopen(f"{base[0]}//{base[2]}/metrics", timeout=5) as response:
        print("Server /metrics :", json.dumps(json.loads(response.read())))
except Exception:
    pass

if args.out:
    with open(args.out, "w", encoding="utf-8") as handle:
        handle.write("# Load test report\n\n```\n" + "\n".join(lines) + "\n```\n")
    print(f"Report written to {args.out}")

sys.exit(0 if availability_ok and latency_ok else 1)

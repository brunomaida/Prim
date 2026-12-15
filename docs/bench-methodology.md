---
title: "Prim — Benchmark Methodology"
type: bench-methodology
solution: Prim
created: 2026-12-15
---

# Prim — Benchmark Methodology

Stub, filled when the first BenchmarkDotNet suite lands (S1.3). Budgets and the drift gate are set in the [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.5 and mirrored in `CLAUDE.md`. Results: [bench history](reports/bench-history/bench-history.md).

## Setup
| Parameter | Value |
|---|---|
| Tool | BenchmarkDotNet (`benchmarks/Prim.Benchmarks`) |
| Runtime | `net9.0` and `net10.0`, Release; one baseline per (env, TFM) |
| Diagnosers | `[MemoryDiagnoser]` on every benchmark (0 B/op) |
| Gate | drift PASS ≤ 5 %, WARN ≤ 15 %, FAIL above; never across TFMs |

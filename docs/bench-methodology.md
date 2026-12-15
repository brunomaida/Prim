---
title: "Prim — Benchmark Methodology"
type: bench-methodology
solution: Prim
created: 2026-12-15
---

# Prim — Benchmark Methodology

Gate method for the BenchmarkDotNet suites (first suite: `HfClockBench`, S1.3). Budgets and the drift gate are set in the [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.5 and mirrored in `CLAUDE.md`. Results: [bench history](reports/bench-history/bench-history.md).

## Setup
| Parameter | Value |
|---|---|
| Tool | BenchmarkDotNet (`benchmarks/Prim.Benchmarks`) |
| Runtime | `net9.0` and `net10.0`, Release; one baseline per (env, TFM) |
| Diagnosers | `[MemoryDiagnoser]` on every benchmark (0 B/op) |
| Gate | drift PASS ≤ 5 %, WARN ≤ 15 %, FAIL above; never across TFMs |

## Clock gate method (HfClockBench)
| Rule | Value |
|---|---|
| Harness | BDN 0.15.8, out-of-process, High performance power plan |
| Host | quiet: no other benchmark or test process running; TFMs run sequentially |
| Job | 3 launches x 30 iterations (`--launchCount 3 --iterationCount 30`) |
| Statistic | mean per method |
| Budget evaluation | `UtcNanos` − `NowTicks` is computed on the means of the 3x30 run |
| Uncertainty | launch-level 95 % CI: each launch mean is one sample |
| Control row | an identical-code row (`Stopwatch.GetTimestamp` vs `NowTicks`) accompanies every clock bench |

### Why launch-level CI
- The pooled per-iteration Welch interval is overconfident. On identical code (`NowTicks` vs raw `Stopwatch`) it excludes 0 with opposite signs on the two TFMs.
- Launch means are the independent samples; iterations inside one launch share process state (JIT tiering, code placement, frequency).

### Verdicts
- **PASS**: the mean passes the budget and the launch-level CI lies inside it.
- **PASS-with-noise**: the mean passes but the CI straddles the budget. Not a clean PASS; record it as such.
- **FAIL**: the mean exceeds the budget.

### Single-launch runs
- Single `DefaultJob` runs flap. HfClock history for the `UtcNanos` gap: 1.24 / 2.28 / 1.61 / 2.04 ns. A single launch cannot decide a sub-3 ns budget.
- Baselines in [bench history](reports/bench-history/bench-history.md) are 3x30. The 5 % drift gate (~0.7 ns at 14 ns) is as large as the launch-to-launch drift.
- A WARN on a clock row after a `DefaultJob` re-run must be re-measured with 3x30 before it counts.

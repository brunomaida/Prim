---
title: "Prim — Benchmark Methodology"
type: bench-methodology
solution: Prim
created: 2026-12-15
---

# Prim — Benchmark Methodology

Gate method for these suites: `HfClockBench` (S1.3), the ring suites `SpscRingBench`, `SpscSmallBatchBench` (S4.4), `MpscRingBench` plus the R7 disasm probes (S1.5), `SeqLockBench` and `FixedStringBench` (S2.2), and the clock [Endurance test](#clock-endurance) (S2.6, xUnit, not BenchmarkDotNet). Record only, no budget: `UnidBench` and `FixedPointBench` (S2.3), `MpscRingContendedBench` (S2.5), `SpinWaiterBench` (S2.6). Budgets and the drift gate are set in the [framework design](../../docs/superpowers/specs/2026-12-15-libs-framework-v1-design.md) § 5.5 and mirrored in `CLAUDE.md`. Results: [bench history](reports/bench-history/bench-history.md).

Since 2026-12-17 the ring suites `SpscRingBench` and `MpscRingBench`, and `SpscSmallBatchBench` since 2026-12-30, are not in the drift gate: their only gate is the in-run Prim/Relay ratio, checked by hand. Sub-2 ns rows moved more than 15 % between runs of identical hot code, frozen Relay rows included. The spec § 5.5 records this exception.

## Setup
| Parameter | Value |
|---|---|
| Tool | BenchmarkDotNet (`benchmarks/Prim.Benchmarks`) |
| Runtime | `net9.0` and `net10.0`, Release; one baseline per (env, TFM) |
| Run | one run per TFM, never both in one process: `dotnet run -c Release -f net9.0 --project benchmarks/Prim.Benchmarks -- --filter '<type>*'`, then the same with `-f net10.0` |
| Diagnosers | `[MemoryDiagnoser]` on every benchmark (0 B/op) |
| Gate | gated ids (Machine block): drift PASS ≤ 5 %, WARN ≤ 15 %, FAIL above. Ring suites: Relay ratio (below), no drift gate. Never across TFMs |

## Clock gate method (HfClockBench)
| Rule | Value |
|---|---|
| Harness | BDN 0.15.8, out-of-process, High performance power plan |
| Host | quiet: no other benchmark or test process running; TFMs run sequentially |
| Job | 3 launches x 30 iterations (`--launchCount 3 --iterationCount 30`); the 0.2 gate run uses 10 launches (`--launchCount 10`, [S2.6 evidence](reports/2026-12-17-s2-6-gate-evidence.md)) |
| Statistic | mean per method |
| Budget evaluation | `UtcNanos` − `NowTicks` is computed on the means of the gate run (3x30, or 10x30 for 0.2) |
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

## Relay baseline method (ring suites)
| Rule | Value |
|---|---|
| Baseline | frozen copy of Relay `v1.2.0` in `benchmarks/Prim.Benchmarks/Baselines/` (`RelaySpscRingBuffer`, `RelayMpscRingBuffer`); edits only namespace, type names and `NativeBuffer.*` to `NativeMemory.*` |
| Comparison | in-run: each category holds a Relay method (`Baseline = true`) and a Prim method with the same body, so ratio = Prim mean / Relay mean from one process, one JIT state |
| Job | `DefaultJob`, `[MemoryDiagnoser]`, one run per TFM; payload `Entry64`, `Capacity` 64 / 1024 / 65536 (L1 / L2 / L3 spill); `SpscSmallBatchBench` 1024 only |
| Sub-ns ops | `TryConsume_Empty`, `TryPublish_Full`, `SpscRing` `RoundTrip` and `MpscRing` `RoundTrip_NoContention` loop x1024 with `OperationsPerInvoke` on both sides |
| Gate | `net9.0` only: ratio ≤ 1.05 PASS, ≤ 1.15 WARN, above FAIL (same 5 / 15 % tiers). This is the only timing gate of the ring suites, checked by hand. `net10.0` is recorded, never compared with `net9.0` |
| Record only | Prim-only rows without a Relay baseline (`MpscRing` `RoundTrip_Batch32`: Relay v1.2.0 has no MPSC batch publish). `MpscRingContendedBench` (2 and 4 producers, one consumer, ns per item, 400 000 items per invocation) |
| Noise | A `SpscRing` `RoundTrip` or `MpscRing` `RoundTrip_NoContention` row that still swings above 1.05 between two full runs, with asm identical to Relay except displacements, is WARN-only: it is recorded and never blocks `pack` |

The Noise rule applies to `MpscRing` rows again: Prim zeroes the consumed payload, as Relay does (restored 2026-12-17, [A/B](reports/2026-12-17-s2-6-gate-evidence.md#payload-zeroing-ab)). Its conditions are unchanged, so the asm condition must still be shown per row: Prim's stride and slot addressing differ from Relay's in source.

## SeqLock and FixedString method
| Rule | Value |
|---|---|
| Loop | `PlainRead`, `PrimRead`, `WaveRead` and every `FixedStringBench` row loop x1024 with `OperationsPerInvoke`; `SeqLockBench.WriteRound` is one write per invoke, record only |
| Job | `--launchCount 3 --iterationCount 30` for budget rows, one run per TFM |
| Uncertainty | launch-level 95 % CI, as for the clock |
| Verdicts | PASS, PASS-with-noise, FAIL, as in the clock [Verdicts](#verdicts) |
| Budget: `SeqLock` read | `SeqLockBench.PrimRead` mean ≤ 2 ns x64 (uncontended) |
| Budget: `FixedString16.Length` | `FixedStringBench.Length16` mean ≤ 3 ns for every `Chars` (0, 8, 16) |
| Fence probe | `PrimSeqLockReadDisasm`: the R7 grep (below) must print `0`, per TFM |
| Positive control | `WaveSeqLockReadDisasm`: the same grep must print `2` or more (a full fence in both `BeginRead` and `TryEndRead`); fewer voids the proof |
| Looped read | the `SeqLockBench.PrimRead` listing must also grep `0`, and both data loads must sit between the two `_sequence` loads, per TFM |

R7 grep:

```bash
grep -cE 'lock or +dword|mfence' <asm file>
```

The disasm probes are not a timing source; time the read with the looped `PrimRead`. Results, listings and load order: [S2.2 report](reports/2026-12-16-s2-2-seqlock-reader-disasm.md).

## Clock Endurance
`HfClock_UtcNanos_NeverDecreases_LongRun` (`tests/Prim.Tests/Time/HfClockEnduranceTests.cs`, `Category=Endurance`) reads `HfClock.UtcNanos` from up to 4 threads while the resync thread publishes.

| Rule | Value |
|---|---|
| Run | manual, one TFM at a time: `dotnet test Prim.sln -c Release -f net9.0 --filter "Category=Endurance" --logger "console;verbosity=detailed"`, then the same with `-f net10.0` |
| Duration | `PRIM_ENDURANCE_MINUTES`, default 60 |
| Policy | the sealed policy must be `Periodic`; the interval is its `IntervalMs` |
| Fails on | any decrease of `UtcNanos`; a version delta below duration / interval (each publish adds 2, so the floor is half the expected publishes); a flat run above interval + 100 ms |
| Record only | maximum deviation from `DateTime.UtcNow` |
| Re-run | on the 1.0.0 candidate |

First run: [S2.6 evidence](reports/2026-12-17-s2-6-gate-evidence.md#endurance).

## Disassembly proof (R7)
Batch-publish fence removal needs `DisassemblyDiagnoser` proof. Probes: `PrimSpscBatchDisasm` and `RelaySpscBatchDisasm`, one method each (`PublishBatch32`), `[DisassemblyDiagnoser(maxDepth: 2, printSource: true)]`.
1. Run each probe once per TFM; BenchmarkDotNet writes the x64 assembly to `BenchmarkDotNet.Artifacts/results/*-asm.md`.
2. Count full fences: `grep -cE 'lock or +dword|mfence' <file>`. This pattern only recognises those two forms; it would not catch `xchg` or another lock-prefixed fence. For a wider check, also run `grep -cE 'lock +[a-z]+|mfence|xchg +.*\[' <file>`. The recorded counts come from the first pattern only.
3. Positive control: the Relay probe keeps `Thread.MemoryBarrier()` and must print `1` (`lock or dword ptr [rsp],0`). A control that prints `0` voids the proof, because the pattern or the dump is wrong. The control proves the `lock or` form only, not the `xchg` or generic `lock` forms.
4. Gate: Prim probe prints `0` on both TFMs. Proof and listings: [S1.5 R7 report](reports/2026-12-15-s1-5-trypublishbatch-disasm.md).

Scope: x64 only. ARM64 is not disassembled and relies on the `Volatile.Write` release / `Volatile.Read` acquire contract.

## Gate summary
| Gate | Rule | Fails when |
|---|---|---|
| Clock budget | gate-run means (3x30, or 10x30 for 0.2), launch-level CI (above) | mean exceeds the budget |
| Ring parity | in-run ratio vs Relay `v1.2.0`, `net9.0`, by hand; only timing gate of the ring suites | ratio > 1.15 (> 1.05 is WARN) |
| Allocation | `[MemoryDiagnoser]`; `gate` covers gated ids only; ungated rows, ring rows included, are checked by hand (Machine block) | any hot row above 0 B/op |
| R7 | disasm grep, positive control first | Prim probe shows a full fence, or the control shows fewer fences than its rule requires (Relay 1, Wave 2) |
| Drift | CLI: against the previous ingested run of the same (env, bench id), gated ids only (no ring row); re-checked by hand against the baseline at `pack`, ring rows excluded from both | above 15 % (WARN above 5 %); a FAIL blocks `pack` |

## Machine block
`bench-history-cli.py gate --repo .` reads the block below. It checks drift and new allocations only, both on gated ids only. A new allocation is a row that was at 0 B/op in the previous run and is above 0 in the latest. It does not evaluate the clock budget or the ring parity ratio; read those from the run reports.

Before `pack`, check allocations on the ungated Prim rows by hand in each run report: `UnidBench`, `FixedPointBench`, `FixedStringBench` `Length32` and `Equals16`, `SeqLockBench.WriteRound`, `SpscRingBench` and `SpscSmallBatchBench` `Prim_*`, `MpscRingBench` `Prim_*` and `PrimOnly_*`, `MpscRingContendedBench` and `SpinWaiterBench`.

| Knob | Value | Meaning |
|---|---|---|
| `gateMaxRegression` | 0.15 | drift FAIL: above 15 % fails `gate` |
| `regressionPct` | 0.05 | drift WARN: above 5 % is listed in `open_regressions`, `gate` still passes |
| `noiseSigma` | 0 | the drift gate above states no noise band, so none is applied |
| `gateBenchIds` | list | budgeted Prim rows outside the ring suites |

| Gated | Not gated |
|---|---|
| `HfClockBench` `NowTicks`, `UtcNanos` | `StopwatchGetTimestamp` (control) |
| `SeqLockBench.PrimRead` | `PlainRead`, `WaveRead`, `WriteRound` |
| `FixedStringBench.Length16` | `Length32`, `Equals16`, `UnidBench`, `FixedPointBench`, `SpinWaiterBench` |
| none | Ring suites, every row: `SpscRingBench`, `SpscSmallBatchBench`, `MpscRingBench` (`Prim_*`, `Relay_*`, `PrimOnly_*`), `MpscRingContendedBench`, `PrimMpscRoundTripDisasm`, `PrimSpscBatchDisasm`, `RelaySpscBatchDisasm` |
| none | `PrimSeqLockReadDisasm`, `WaveSeqLockReadDisasm` |

- A new budgeted row outside the ring suites is not gated until its id is added to `gateBenchIds`.
- The CLI compares each row with the previous ingested run of the same (env, bench id), not with the run marked baseline.
- A changed bench body under an unchanged id gives a meaningless delta until a second run of the new body is ingested.

<!-- bench-methodology:begin -->
```json
{
  "schemaVersion": 1,
  "version": 1,
  "defaults": {
    "regressionPct": 0.05,
    "noiseSigma": 0,
    "noiseFloorNs": 0,
    "gateMaxRegression": 0.15,
    "gated": true,
    "gateBenchIds": [
      "Prim.Benchmarks.Time.HfClockBench.NowTicks",
      "Prim.Benchmarks.Time.HfClockBench.UtcNanos",
      "Prim.Benchmarks.Sync.SeqLockBench.PrimRead",
      "Prim.Benchmarks.Text.FixedStringBench.Length16(*"
    ]
  }
}
```
<!-- bench-methodology:end -->

<!-- doc-links:auto -->
## Related

- [Bench history](reports/bench-history/bench-history.md)

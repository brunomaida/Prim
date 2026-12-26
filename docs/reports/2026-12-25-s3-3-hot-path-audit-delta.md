---
type: report
status: approved
solution: Prim
---

# Hot-Path Audit — Prim S3.3 (ring size, Unid stall)

_2026-12-25 · mode: delta · range: `4b23f14..9a4b224` · baseline: BDN 0.15.8 `UnidBench` at `4b23f14`, shared cloud VM (4 vCPU), A B B A order, measured at `441235d`; the commits after it change only the cold restart path_

Scope: `src/Prim/Buffers/SpscRing.cs`, `src/Prim/Identity/UnidGenerator.cs`, `src/Prim/Identity/Unid.cs` (documentation only). Hot-path proof comes from the [0.2 cost map](2026-12-18-s2-7-resource-cost-map-delta.md). Numbers are in the [changelog fragment](../../changelog.d/archived/0.2.1/fix-261225-0-s3-3-ring-size-unid-stall.md); this VM is not a baseline environment. Corrected on 2026-12-26 (S3.5).

## Hot-path justification
| file:line | symbol | frequency | evidence |
|---|---|---|---|
| Identity/UnidGenerator.cs:29 | `UnidGenerator.Next` | scenario 1e5/s, HOT@1e5 | cost map §1 |
| Identity/UnidGenerator.cs:44 | `NextInNewEpoch` | about once per 65,536 counter values, plus one per call in flight: cold | derived (`EpochShift` = 16) |
| Buffers/SpscRing.cs:70 | `ByteLength` | constructor, `PreFaultAndLock`, `Dispose`: cold | code: three call sites |

## Findings
| # | dim | sev | file:line | finding | evidence | cost | fix / status |
|---|---|---|---|---|---|---|---|
| 1 | F21 | info | Identity/UnidGenerator.cs:31 | one added acquire load per id; the line is written once per epoch, so it stays shared in every core's L1 | derived | 5 cyc (RCM L1 4 + `Volatile` 1) | clean |
| 2 | B6 | info | Identity/UnidGenerator.cs:19 | `_epoch` is a `PaddedLong`, away from `_counter`; the first version (`40f102c`) also read `_counter` before the clock, in a loop inside `Next`, and its mean rose by 18 % to 91 % (both changes together) | measured (table 3) | — | clean |
| 3 | A2 | info | Identity/UnidGenerator.cs:36 | one shift, compare and branch per id; taken about once per 65,536 counter values, plus once per call in flight | derived | 2 cyc (RCM ALU: shift 1, compare with predicted branch 1) | clean |
| 4 | H27 | info | Identity/UnidGenerator.cs:29 | `NewId_ManualClock` on `net10.0` rises 23 % at p50 (6.4 to 7.9 ns); `NewId_SystemClock` moves +4 % (`net9.0`) and -6 % (`net10.0`) | measured (table 1) | +1.5 ns with `ManualClock` | accepted by the owner, 2026-12-25; record-only suite |
| 5 | C9 | info | Identity/UnidGenerator.cs:29 | no allocation: every `UnidBench` row reads 0 B/op | measured (table 1, `MemoryDiagnoser`) | 0 B/op | clean |
| 6 | B5 | info | Buffers/SpscRing.cs:70 | the object loses one 8 B field; publish and consume paths do not change | measured (`LayoutTests`, 552 B) | multiply in cold members only | clean |
| 7 | H24 | info | Identity/UnidGenerator.cs:36 | both fixes have a regression test that fails at `4b23f14` | measured | — | clean |
| 8 | H26 | info | Identity/UnidGenerator.cs:46 | `UnidTests` Stress passes on x64, both TFMs; ARM64 was checked by reading only | measured (x64), derived (ARM64) | — | ARM64 evidence stays open past 1.0.0 ([Libs S1.8 report](../../../docs/superpowers/reports/2026-12-25-s1-8-foundation-gate.md), Follow-ups) |
| 9 | F21 | info | Identity/UnidGenerator.cs:46 | a call restarts while every clock read spans an epoch crossing; there is no bound on the count, and the stack does not grow | measured (`NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth`) | one clock read per restart | documented on `Unid.NewId` |
| 10 | E19 | info | Identity/UnidGenerator.cs:43 | `NoInlining` keeps the restart loop out of `Next`; the inlining outcome is the same at `4b23f14` and `9a4b224`: Tier1 `NewId` inlines `Next` on `net10.0` and calls it on `net9.0`, where a hot calling loop (OSR) inlines both | measured (`DOTNET_JitDisasm`, x64, runtimes 9.0.4 and 10.0.16, 2026-12-26; output not archived) | 0 cyc (`net10.0`); direct call 3 cyc (RCM) in `net9.0` Tier1 `NewId`, as before | clean |

## Measurement data
Shared cloud VM (4 vCPU), order A B B A, 2026-12-25 UTC. Runtimes: .NET 9.0.23 and, for `UnidBench` on `net10.0`, 10.0.16; BenchmarkDotNet 0.15.8 (`UnidBench`) and 0.13.12 (Relay). The raw BenchmarkDotNet JSON is not archived in this repository.

**Table 1.** `UnidBench`, 21:47 to 21:52, A = `4b23f14`, B = `441235d`. Each cell is mean / p50 / p95 / sd in ns. Every row reads 0 B/op.

| Row | A1 | B1 | B2 | A2 |
|---|---|---|---|---|
| `NewId_SystemClock`, `net9.0` | 35.774 / 35.876 / 37.036 / 0.852 | 37.659 / 36.671 / 42.050 / 2.653 | 37.167 / 36.869 / 39.326 / 1.329 | 34.696 / 34.753 / 35.182 / 0.306 |
| `NewId_SystemClock`, `net10.0` | 38.150 / 38.494 / 39.353 / 0.991 | 36.485 / 35.008 / 44.170 / 3.562 | 35.684 / 35.737 / 36.494 / 0.662 | 36.632 / 36.525 / 37.529 / 0.585 |
| `NewId_ManualClock`, `net9.0` | 7.973 / 7.925 / 8.181 / 0.114 | 7.996 / 7.836 / 8.583 / 0.370 | 7.690 / 7.670 / 7.972 / 0.170 | 8.525 / 7.916 / 11.131 / 1.199 |
| `NewId_ManualClock`, `net10.0` | 6.948 / 6.872 / 8.054 / 0.751 | 8.061 / 8.052 / 8.378 / 0.215 | 7.842 / 7.827 / 8.121 / 0.173 | 6.037 / 6.000 / 6.272 / 0.163 |

**Table 2.** Relay `QueuePipeThroughputBenchmarks`, `net9.0`, B/op. A = Relay ring, B = Prim 0.2.0 ring, C = Prim ring with the size fix (one run, 21:25, before `441235d`; `SpscRing.cs` has not changed since `95a1bf4`).

| Row | A1 | A2 | B1 | B2 | C1 |
|---|---|---|---|---|---|
| `Push_Single`, 100,000 items | 17334 | 17334 | 17340 | 17340 | 17332 |
| `Push_Batch32`, 100,000 items | 17332 | 17332 | 17340 | 17340 | 17332 |
| `Push_Single`, 1,000,000 items | 17340 | 17340 | 17348 | 17348 | 17340 |
| `Push_Batch32`, 1,000,000 items | 17334 | 17334 | 17342 | 17342 | 17334 |

**Table 3.** `UnidBench`, 21:13 to 21:20, A = `4b23f14`, B = the first version `40f102c`. Mean in ns; the change compares the averages of the two runs.

| Row | A1 | A2 | B1 | B2 | Change |
|---|---|---|---|---|---|
| `NewId_SystemClock`, `net9.0` | 36.129 | 37.134 | 44.65 | 45.37 | +23 % |
| `NewId_SystemClock`, `net10.0` | 37.622 | 37.967 | 43.85 | 45.53 | +18 % |
| `NewId_ManualClock`, `net9.0` | 7.958 | 8.478 | 11.70 | 11.07 | +39 % |
| `NewId_ManualClock`, `net10.0` | 6.339 | 5.965 | 12.37 | 11.10 | +91 % |

## Skipped groups
- D Language Runtime: no new type, closure, exception or generic path.
- G System Boundary: no new syscall or P/Invoke.

## Verdict
PASS — block 0 · warn 0 · info 10

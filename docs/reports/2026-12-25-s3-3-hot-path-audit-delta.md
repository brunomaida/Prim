---
type: report
status: approved
solution: Prim
---

# Hot-Path Audit — Prim S3.3 (ring size, Unid stall)

_2026-12-25 · mode: delta · range: `4b23f14..9a4b224` · baseline: BDN 0.15.8 `UnidBench` at `4b23f14`, shared cloud VM (4 vCPU), A B B A order, measured at `441235d`; the commits after it change only the cold restart path_

Scope: `src/Prim/Buffers/SpscRing.cs`, `src/Prim/Identity/UnidGenerator.cs`, `src/Prim/Identity/Unid.cs` (documentation only). Hot-path proof comes from the [0.2 cost map](2026-12-18-s2-7-resource-cost-map-delta.md). Numbers are in the [changelog fragment](../../changelog.d/fix-261225-0-s3-3-ring-size-unid-stall.md); this VM is not a baseline environment.

## Hot-path justification
| file:line | symbol | frequency | evidence |
|---|---|---|---|
| Identity/UnidGenerator.cs:29 | `UnidGenerator.Next` | scenario 1e5/s, HOT@1e5 | cost map §1 |
| Identity/UnidGenerator.cs:44 | `NextInNewEpoch` | about once per 65,536 ids, plus one per call in flight: cold | derived (`EpochShift` = 16) |
| Buffers/SpscRing.cs:70 | `ByteLength` | constructor, `PreFaultAndLock`, `Dispose`: cold | code: three call sites |

## Findings
| # | dim | sev | file:line | finding | evidence | cost | fix / status |
|---|---|---|---|---|---|---|---|
| 1 | F21 | info | Identity/UnidGenerator.cs:31 | one added acquire load per id; the line is written once per epoch, so it stays shared in every core's L1 | derived | 4 cyc (RCM L1) | clean |
| 2 | B6 | info | Identity/UnidGenerator.cs:19 | `_epoch` is a `PaddedLong`, away from `_counter`; a first version reread `_counter` after the increment and cost +20 % or more | measured (`UnidBench`) | — | clean |
| 3 | A2 | info | Identity/UnidGenerator.cs:36 | one compare and branch per id, taken once per epoch per thread | derived | 1 cyc (RCM ALU) | clean |
| 4 | H27 | info | Identity/UnidGenerator.cs:29 | `NewId_ManualClock` on `net10.0` rises 23 % at p50 (6.4 to 7.9 ns); `NewId_SystemClock` moves +4 % (`net9.0`) and -6 % (`net10.0`) | measured (`UnidBench`) | +1.5 ns with `ManualClock` | accepted by the owner, 2026-12-25; record-only suite |
| 5 | C9 | info | Identity/UnidGenerator.cs:29 | no allocation: every `UnidBench` row reads 0 B/op | measured (`MemoryDiagnoser`) | 0 B/op | clean |
| 6 | B5 | info | Buffers/SpscRing.cs:70 | the object loses one 8 B field; publish and consume paths do not change | measured (`LayoutTests`, 552 B) | multiply in cold members only | clean |
| 7 | H24 | info | Identity/UnidGenerator.cs:36 | both fixes have a regression test that fails at `4b23f14` | measured | — | clean |
| 8 | H26 | info | Identity/UnidGenerator.cs:46 | `UnidTests` Stress passes on x64, both TFMs; ARM64 was checked by reading only | measured (x64), derived (ARM64) | — | ARM64 run stays with Libs S1.8 |
| 9 | F21 | info | Identity/UnidGenerator.cs:46 | a call restarts while every clock read spans an epoch crossing; there is no bound on the count, and the stack does not grow | measured (`NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth`) | one clock read per restart | documented on `Unid.NewId` |

## Skipped groups
- D Language Runtime, E Compiler & JIT: no new type, closure, exception or generic path; `Next` keeps its shape.
- G System Boundary: no new syscall or P/Invoke.

## Verdict
PASS — block 0 · warn 0 · info 9

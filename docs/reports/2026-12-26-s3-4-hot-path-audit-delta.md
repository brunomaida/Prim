---
type: report
status: approved
solution: Prim
---

# Hot-Path Audit — Prim 0.2.1 (delta vs 0.2.0)

_2026-12-26 · mode: delta + static · range: `v0.2.0..a7b4430` · baseline: ring parity from [S2.6](2026-12-17-s2-6-gate-evidence.md#ring-parity) (`b9e277e`, i7-12700, 0.2.0 ring code); `UnidBench` from [S3.3](2026-12-25-s3-3-hot-path-audit-delta.md#measurement-data) (shared cloud VM, not a baseline environment)_

**Date:** 2026-12-26

**Scope:** `src/Prim/Buffers/SpscRing.cs`, `src/Prim/Identity/UnidGenerator.cs`, `src/Prim/Identity/Unid.cs`

These are the only files under `src/Prim` that changed since 0.2.0 (+48 / −13; `Unid.cs` in XML docs only). Every other file keeps the coverage of the [0.2 audit](2026-12-18-s2-7-hot-path-audit-delta.md) and the [0.2 cost map](2026-12-18-s2-7-resource-cost-map-delta.md). The range was audited again from the code; the [S3.3 audit](2026-12-25-s3-3-hot-path-audit-delta.md) supplies measurements only. RCM = `resource-cost-mapping/references/cost-model-x64.md` §1.

**Listings.** No benchmark ran for this audit. "Listing" means Tier1 output of `DOTNET_JitDisasm` for `v0.2.0` and `a7b4430`: x64 Linux container, runtimes 9.0.23 and 10.0.16, `T = Entry64`. The same probe reads the object size from `GC.GetAllocatedBytesForCurrentThread`. It takes no timings, and its output is not archived.

## Hot-path justification
| file:line | symbol | frequency | evidence |
|---|---|---|---|
| Identity/UnidGenerator.cs:29 | `UnidGenerator.Next`, through `Unid.NewId` (Identity/Unid.cs:47) | scenario 1e5/s, HOT@1e5 | [0.2.1 cost map](2026-12-26-s3-4-resource-cost-map-delta.md) section 1 |
| Identity/UnidGenerator.cs:44 | `NextInNewEpoch` | once per 65,536 counter values, plus once per call in flight: COLD@1e5 | derived (`EpochShift` = 16, line 16) |
| Buffers/SpscRing.cs:77 | `TryPublish`, `TryConsume` (L93), batch pair (L112, L170) | scenario 1e5/s, HOT@1e5 | [0.2 cost map](2026-12-18-s2-7-resource-cost-map-delta.md) section 1; source unchanged, field offsets moved |
| Buffers/SpscRing.cs:70 | `ByteLength` | constructor (L64), `PreFaultAndLock` (L73), `Dispose` (L220): cold | code: three call sites |

## Findings
| # | dim | sev | file:line | finding | evidence | cost | fix / status |
|---|---|---|---|---|---|---|---|
| 1 | H27 | warn | Buffers/SpscRing.cs:77 | ring parity against Relay, the only timing gate of the ring suites ([methodology](../bench-methodology.md#gate-summary)), last ran on the 560 B object of 0.2.0; the 552 B object that ships has no ratio | measured (S2.6 `b9e277e`: the last run); row 2 limits the risk | not measured | open: run `SpscRingBench` on `net9.0` on the i7-12700 host; the owner decides if that is before or after the 0.2.1 pack |
| 2 | A1 | info | Buffers/SpscRing.cs:77 | `TryPublish`, `TryConsume` and `TryConsumeBatch` have the same instructions and code size as in 0.2.0; only field displacements differ. `TryPublishBatch` on `net9.0` has two block layouts (334 and 336 B) on both sides, and the same instructions with `DOTNET_TieredPGO=0` | measured (listing, both TFMs) | 0 cyc | clean |
| 3 | B6 | info | Buffers/SpscRing.cs:17 | object 560 → 552 B, the size of the Relay ring. `_basePtr`, `_mask` and `Capacity` end 72 B before `_head.Value`, as before, so no read-only field shares a line with a written index | measured (allocation probe, both TFMs; listing offsets 0x14 and 0x60); guard `LayoutTests.cs:42` | — | clean |
| 4 | A1 | info | Buffers/SpscRing.cs:220 | `Dispose` and `PreFaultAndLock` now multiply instead of loading a field. `Capacity` has no setter and `Dispose` does not reset it, so the freed size equals the allocated size | derived | 7 cyc, cold only (RCM L1 4 + 3×ALU; the multiply counts as one ALU, since the model has no multiply row) | clean |
| 5 | F21 | info | Identity/UnidGenerator.cs:36 | the 0.2.0 duplicate (a call stalled between clock and counter for one wrap) is closed. An id is returned only if its epoch was already published before its clock read, so two ids with equal low 22 bits have at least 4,194,304 − 65,535 = 4,128,769 increments between their clock reads | derived; regression test `UnidTests.cs:70` (run in S3.3) | — | clean |
| 6 | F21 | info | Identity/Unid.cs:40 | the documented limit of 4,000,000 calls per 1 ms leaves 128,769 counter values for the ones that restarts discard. Exceeding it needs more than 2,000 calls in flight at each of 64 epoch crossings | derived | — | clean |
| 7 | F21 | info | Identity/Unid.cs:40 | `SystemClock` itself can break the documented condition: after a backward UTC step it holds the value flat for up to one resync interval (Time/UtcAnchor.cs:113-115; 500 ms, Time/ResyncPolicy.cs:19), and a larger step chains holds (Time/HfClock.cs:30-31). One 500 ms hold passes the limit at 8e6 ids/s | derived | — | same in 0.2.0; candidate: name the hold in the `NewId` remarks |
| 8 | F21 | info | Identity/UnidGenerator.cs:49 | the CAS only raises `_epoch`, and only to a value the counter has reached, so the epoch never runs ahead of the counter. A repeated restart needs another epoch crossing, so other calls make progress; one call has no bound (Unid.cs:41-42 documents it) | derived | 25 cyc per CAS, 200 ± contended (RCM `Interlocked`) | clean |
| 9 | A1 | info | Identity/UnidGenerator.cs:31 | fast path: one acquire load, one shift, one compare with a predicted branch. The load uses a constant address, with no extra indirection | derived; listing (both TFMs) | 7 cyc (RCM L1 4 + `Volatile` 1 + 2×ALU) | clean |
| 10 | A1 | info | Identity/UnidGenerator.cs:36 | `epoch` and `clock` must now survive the clock read, which adds register saves or spills on the fast path; the S3.3 audit did not count them | measured (listing); cycles derived | `ManualClock` 10 cyc, both TFMs (2×Store + 2×L1); `SystemClock` 5 (`net9.0`), 9 (`net10.0`) | inherent to the fix, which needs both values after the read; recorded for the owner |
| 11 | H27 | info | Identity/UnidGenerator.cs:29 | p50 from S3.3: `ManualClock` −2 % (`net9.0`) and +23 % (`net10.0`, 6.4 to 7.9 ns); `SystemClock` +4 % and −6 % | measured on a shared cloud VM (`441235d`; later commits change the cold path and docs only) | +1.5 ns, `ManualClock` on `net10.0` | accepted by the owner, 2026-12-25; record-only suite |
| 12 | E19 | info | Identity/UnidGenerator.cs:43 | `NoInlining` keeps the restart loop out of `Next`; `Next` reaches it by a tail jump, or by a call where `NewId` inlines `Next` (`net10.0`) | measured (listing) | 104 cyc per restart, 1 in 65,536 values (cost map) | clean |
| 13 | B6 | info | Identity/UnidGenerator.cs:19 | `_epoch` is a `PaddedLong`: its value has padding on both sides, so the line is written once per epoch and stays shared between cores | derived; `LayoutTests.cs:17` checks the type | — | clean |
| 14 | B6 | info | Identity/UnidGenerator.cs:18 | `_counter` is not padded. In 12 of 12 probe runs it sat 40 B or more from the `UtcAnchor` statics that every clock read loads, on another 64 B line, but only by placement; on `net10.0` both were in one 128 B block | measured (listing addresses, two initialization orders) | — | same in 0.2.0; candidate: `PaddedLong _counter` |
| 15 | C9 | info | Identity/UnidGenerator.cs:29 | no allocation on either path | measured (S3.3 table 1, 0 B/op); code | 0 B/op | clean |
| 16 | H26 | info | Identity/UnidGenerator.cs:46 | the four-thread stress test (`UnidTests.cs:124`) mints 4,000,000 ids: it crosses at least 61 epochs but covers less than one 22-bit period, so no low-22-bit value can repeat inside it. A full period is tested on one thread only (`UnidTests.cs:70`). ARM64 was read, not run | derived; tests not run for this audit | — | ARM64 stays open, as in [S3.3](2026-12-25-s3-3-hot-path-audit-delta.md) row 8 |

## Skipped groups
- D Language Runtime: no new closure, delegate, exception path or string; `PaddedLong` is an existing struct.
- G System Boundary: no new syscall or P/Invoke; the clock read is the one of 0.2.0.
- Dimensions skipped inside groups: A2 (one predicted branch, row 9), A3, A4, B5, B7, B8 (no loop over data), C10 to C12, E20, F22, H24 (rows 3 and 5 name the unit tests), H25.

## Verdict
PASS — block 0 · warn 1 · info 15

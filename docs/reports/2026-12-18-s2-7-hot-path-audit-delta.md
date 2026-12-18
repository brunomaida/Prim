---
type: report
status: approved
solution: Prim
---

# Hot-Path Audit — Prim 0.2 (delta vs 0.1)

_2026-12-18 · mode: delta + static · range: `ae0a97b..784367f` · baseline: BDN 0.15.8, [S2.6 gate evidence](2026-12-17-s2-6-gate-evidence.md) (env `596650fb` = net9.0.19, `611b0e15` = net10.0.13, i7-12700), [S2.5 ring report](2026-12-16-s2-5-ring-residuals.md), [S2.2 SeqLock report](2026-12-16-s2-2-seqlock-reader-disasm.md)_

**Date:** 2026-12-18

**Range:** `ae0a97b..784367f` (`git diff ae0a97b..HEAD -- src/Prim`: 13 files, +850 / −34; no `.cs` file changes on the S2.7 branch)

**Scope:** `src/Prim/Time`, `src/Prim/Threading`, `src/Prim/Buffers`, `src/Prim/Sync`, `src/Prim/Text`, `src/Prim/Identity`, `src/Prim/Numerics`

The delta base is [the 0.1 audit](archive/2026-12-15-s1-6-hot-path-audit.md) (PASS, block 0 · warn 3 · info 40). Cost rows cite `resource-cost-mapping/references/cost-model-x64.md` §1 (RCM). Hot-path proof and tiers come from the cost map of the same date, [2026-12-18-s2-7-resource-cost-map-delta.md](2026-12-18-s2-7-resource-cost-map-delta.md) and its node set `2026-12-18-resource-cost-map-prim.json`. No benchmark ran for this audit. Every measured cell names the SHA it comes from; every other figure is a static estimate.

## Hot-path justification
| file:line | symbol | frequency | evidence |
|---|---|---|---|
| Buffers/SpscRing.cs:169 | `SpscRing` batch publish/consume (also L111); single ops L76, L92 | scenario 1e5/s, HOT@1e5 | cost map §1; spec budget row (parity with Relay) |
| Buffers/MpscRing.cs:97 | `MpscRing` publish/consume, single and batch (L133, L165, L190) | scenario 1e5/s, HOT@1e5 (0.1: batch ULTRA-HOT@1e5) | cost map §1, §9; spec budget row |
| Sync/SeqLock.cs:40 | `SeqLock` read; write L23, L32 | scenario 1e5/s, WARM@1e5 read, HOT@1e5 write | cost map §1; spec budget row (read ≤ 2 ns) |
| Text/FixedString16.cs:31 | `FixedString16/32` `Length`, `AsSpan`, `Equals`, `Write`, `GetHashCode` | scenario 1e5/s, HOT@1e5 | cost map §1; spec budget row (`Length` ≤ 3 ns) |
| Identity/Unid.cs:45 | `Unid.NewId`, `TryParse`, `UnidJsonConverter.Write` | scenario 1e5/s, HOT@1e5; `UnidJsonConverter.Read` cold (`// [cold-path]`, UnidJsonConverter.cs:20) | cost map §1 |
| Numerics/FixedPoint.cs:75 | `FixedPoint.Multiply`, `Divide`, `DivRem128` (L131) | scenario 1e5/s, HOT@1e5 | cost map §1 |
| Threading/CpuTopology.cs:13 | `CpuTopology` type init | once per process: cold | cost map §7 |
| Time/UtcAnchor.cs:59 | `VersionForTests` (test accessor) | tests only: cold | `internal`, no library caller |

## Findings
| # | dim | sev | file:line | finding | evidence | cost | fix / status |
|---|---|---|---|---|---|---|---|
| 1 | A1 | info | Buffers/SpscRing.cs:184 | 0.1 warn `field-reload-in-loop` (`TryPublishBatch`; also `TryConsumeBatch` L123): the per-element loop is gone; `basePtr` is a local and the copy is at most two contiguous `CopyTo` segments | derived (code); supporting: `PrimSpscBatchDisasm` 54.00 → 38.65 ns net9, 36.48 → 38.25 ns net10 (`1ae2fbf`) | model 924 → 435 cyc publish, 923 → 434 consume (RCM L1 4, ALU 1, Store 1) | **resolved** `020253f` |
| 2 | A4 | info | Buffers/SpscRing.cs:188 | 0.1 warn `bounds-check-net9` (`TryPublishBatch`; also `TryConsumeBatch` L127): no per-element index remains; one length check per `Span` ctor and per `CopyTo` | derived (code); S2.5 listing shows the `Memmove` call and its `cmp r8,800` size split | 0.1: 64 cyc per Batch32 round trip; now 6 checks per batch | **resolved** `020253f` |
| 3 | E20 | info | Buffers/MpscRing.cs:116 | 0.1 warn `slot-address-recompute` (`TryPublish`; also `TryConsume` L168): one slot base per call; `Stride` (L66) is a JIT constant per `T` | measured (S2.5 `PrimMpscRoundTripDisasm` `1ae2fbf`, net9 + net10: no `_stride` load, no `imul`, `shl 7`, one address per side) | 89 → 66 cyc publish, 97 → 39 consume (RCM) | **resolved** `f825555`; zeroing restore `ecec32e` reuses `slot` |
| 4 | E20 | info | Buffers/MpscRing.cs:154 | 0.1 warn `slot-address-recompute` (`TryPublishBatch`; also `TryConsumeBatch` L199): `basePtr`/`mask` hoisted (L150-151, L193-194), one slot base per slot | derived (no batch listing); measured support at cap 64 only: `PrimOnly_RoundTrip_Batch32` net9 82.47 → 54.05 ns (−34.5%); cap 1024 −7.3%, cap 65536 +2.1% (`03c19b5`). The larger caps are memory-bound (assumed: 128 KiB and 8 MiB rings exceed L1 and L2) | 1710 → 663 cyc publish, 3113 → 850 consume (RCM) | **resolved** `f825555` |
| 5 | F21 | info | Buffers/MpscRing.cs:177 | payload zeroing on consume kept (also L202); slot base reused | measured (S2.6 A/B, pinned net9: no difference at 64/1024, zeroing faster at 65536) | 2 cyc/slot for `Entry64` (RCM Store 1 ×2) | owner decision 2026-12-17, `ecec32e` |
| 6 | A4 | info | Buffers/MpscRing.cs:155 | `items[i]` in a loop bounded by `k`, not `items.Length`: the JIT cannot drop the check. Present in 0.1 | derived (no batch listing) | 1 cyc/slot, 32 per Batch32 (RCM ALU) | optional: `items = items[..k]`, loop to `items.Length` |
| 7 | A1 | info | Buffers/SpscRing.cs:189 | second `CopyTo` runs unconditionally, length 0 without wrap (also L128) | measured (S2.5 listing) | call 3 + 6 checks per batch (RCM); no A/B | deferred by S2.5; every measured Batch32 row pays it |
| 8 | F21 | info | Buffers/SpscRing.cs:188 | a batch above 2048 B goes to native memmove; its non-temporal stores must be followed by `sfence` before the tail release (L191) | measured on Windows x64 `coreclr.dll` only (S2.5 byte scan); Linux, ARM64 assumed | — | carried to Libs S1.8 |
| 9 | D17 | info | Buffers/SpscRing.cs:198 | `ThrowDisposed` is `NoInlining` + `DoesNotReturn`; the guard (L126, L187) is 1 branch per batch. A disposed ring with items now throws on an empty `TryConsumeBatch` (documented L210) | derived | 1 cyc per batch (RCM ALU) | clean |
| 10 | F21 | info | Sync/SeqLock.cs:57 | read path has no full fence on x64; net10 `ReadBarrier` emits no instruction; net9 x64 relies on RyuJIT load order (L62), documented | measured (S2.2 disasm `227dfe1`: 0 fences, data loads between the two sequence loads, both TFMs) | `SeqLock` 6 cyc (RCM); 0.440 ns net9 (`227dfe1`) | clean; ARM64 carried to Libs S1.8 |
| 11 | F21 | info | Sync/SeqLock.cs:34 | `EndWrite` issues `MemoryBarrier` before the release `Volatile.Write`, which already orders prior stores; documented "each with a full fence" (README) | derived | 25 cyc per write (RCM `Interlocked`, `lock or`); `WriteRound` 12.606 ns net9 (`63cbf6a`) | keep; writer path has no budget |
| 12 | B6 | info | Sync/SeqLock.cs:19 | `_sequence` alone at offset 64 of a 128 B block | measured (A8 `LayoutTests.A8_SeqLock_Is128Bytes`: size 128, offset 64) | — | clean |
| 13 | A3 | info | Text/FixedString16.cs:37 | `Length`/`AsSpan` use vectorized `IndexOf` (also FixedString32.cs:37) | measured (`Length16` max 1.601 ns net9, 1.789 ns net10, `227dfe1`; budget 3 ns) | 15 / 21 cyc (RCM) | clean |
| 14 | D13 | info | Text/FixedString32.cs:101 | 64 B struct passed by value to `==`, `!=` and `Equals(FixedString32)` (L82) | assumed (inlining not proven) | 10 cyc per copy when not inlined (RCM 2×L1 + 2×Store) | optional: `in` parameters on the operators |
| 15 | D16 | info | Text/FixedString16.cs:78 | `ToString` allocates (also FixedString32.cs:78, Unid.cs:105) | derived | `Alloc Gen0` 20 + 56 / 88 B (RCM) | sanctioned by `// [cold-path]` |
| 16 | A1 | warn | Numerics/FixedPoint.cs:134 | the fast path needs `high == 0 && low >= 0 && divisor > 0`: every negative product (PnL, short quantity, price delta), every product ≥ 2^63 and every `divisor <= 0` take the `Int128` path | derived (path selection); measured only for |product| ≥ 2^64 (`FixedPointBench` wide operands, `363da0a`): net9 `Multiply` 38.27 ns (StdDev 1.21), `Divide` 55.33 ns (StdDev 10.47) vs fast 2.35 / 2.22 ns; net10 7.42 / 8.18 ns. Negative-operand and `divisor <= 0` cost is unmeasured | net9 16× (`Multiply`) and 25× (`Divide`) the fast path, for |product| ≥ 2^64 only | 0.3 candidate: signed fast path when `high == (low >> 63)` with half-away-from-zero rounding, plus negative-operand and negative-divisor bench rows; no code change in S2.7 (Wave body-for-body port) |
| 17 | A1 | info | Numerics/FixedPoint.cs:136 | fast path divides by a runtime divisor (`idiv`); the JIT folds it to mul-shift only when an inlined call site passes a constant | derived | 20 cyc (RCM `Integer divide`) | clean |
| 18 | D17 | info | Numerics/FixedPoint.cs:157 | `ThrowOutOfRange` has no `NoInlining`/`DoesNotReturn`; a throw-only method is not inlined, so `ScaleOf` stays small | assumed | `Alloc Gen0` 20 + message, invalid input only | optional: add both attributes |
| 19 | F21 | info | Identity/UnidGenerator.cs:26 | `Interlocked.Increment` on one static counter: every `NewId` on every thread writes the same line | derived | 25 cyc uncontended, 200 ± contended (RCM `Interlocked`); `NewId_ManualClock` 6.84 ns single-thread net9 (`363da0a`) | by design: process-wide counter (Unid.cs:13) |
| 20 | E20 | info | Identity/UnidGenerator.cs:15 | explicit static ctor: `UnidGenerator` is not beforefieldinit; tier-0 code and callers JIT'd before init keep a class-init check | assumed | — | none (same pattern as `UtcAnchor`, 0.1 row 3) |
| 21 | E19 | info | Identity/UnidGenerator.cs:25 | `IClock.UtcNanos` interface call, 2 impls | derived | GDV 4 vs vtable 8 cyc (RCM) | clean (injected clock is the tier contract) |
| 22 | C9 | info | Identity/UnidJsonConverter.cs:20 | `Read` allocates the 16-char string; the line carries `// [cold-path]`, so `Read` is cold (cost map: COLD). Unid.cs:9 says "zero-allocation JSON serialization": true for `Write` (`stackalloc` only, UnidJsonConverter.cs:39), ambiguous for deserialization | derived | `Alloc Gen0` 20 + 56 B per read (RCM) | marker present; 0.3: say "zero-allocation JSON write" or parse from a span (Task 4 note: no `.cs` change in S2.7) |
| 23 | D16 | info | Identity/UnidJsonConverter.cs:46 | `Write` hands UTF-16 chars to `Utf8JsonWriter`, which transcodes to UTF-8 | assumed | blind (BCL) | optional: hex into `stackalloc byte[16]`, `WriteStringValue(ReadOnlySpan<byte>)` |
| 24 | A2 | info | Identity/Unid.cs:140 | `HexNibble` range switch per char in `TryParse` (L92): mixed digit/letter input mispredicts | derived | 15 cyc per mispredict (RCM) | none (JSON read path) |
| 25 | G23 | info | Identity/Unid.cs:62 | `FromGuidHash` calls `SHA256.HashData`; `stackalloc` only | derived | blind (OS crypto) | none (migration only) |
| 26 | G23 | info | Threading/CpuTopology.cs:34 | P/Invoke once in type init, `catch (Exception)` fail-soft (L41); `LogicalCount` reads a static readonly | derived; Linux hosted run `49858199175` (S2.6) | `P/Invoke (marshaling)` 50 cyc once (RCM) | clean |
| 27 | B6 | info | Buffers/MpscRing.cs:16 | remarks now state that slots are 64-aligned only for a 64-multiple stride; behaviour unchanged (0.1 row 29) | derived | — | clean (doc fix) |
| 28 | C9 | info | Identity/Unid.cs:45 | new hot members allocate nothing: `MemoryDiagnoser` rows for `SeqLock`, `FixedString`, `Unid.NewId`, `FixedPoint` read 0 B/op. The allocating members (`UnidJsonConverter.Read`, `ToString`) are cold by their `// [cold-path]` markers (rows 15, 22) | measured (S2.2 `227dfe1`, S2.3 `363da0a`) | 0 B/op | clean |
| 29 | H27 | info | Buffers/SpscRing.cs:76 | 0.2 gate PASS on both TFMs; net9 `SpscRing` `RoundTrip` 64 is WARN-only (1.275; asm equal to Relay except displacements); net10 `UtcNanos` PASS-with-noise | measured (S2.6) | 1.842 ns net9 (`b9e277e`) | owner decisions in S2.6; recorded, not re-raised |
| 30 | H27 | info | Buffers/MpscRing.cs:190 | net10 `PrimOnly_RoundTrip_Batch32` cap 65536: 134.68 (0.1, `61fc658`) → 155.63 ns (0.2, `4a0d257`), +15.6%; net9 +2.1%. The 0.1 net10 row set is the base flagged by [0.1 audit](archive/2026-12-15-s1-6-hot-path-audit.md) row 39 ("re-run before keeping it as the net10 baseline") and never re-run. Uncontrolled: one unpinned launch per side, StdDev 10.48 vs 2.80 ns; other net10 runs in the same cycle read 142.13 (`1ae2fbf` (no zeroing)) and 139.48 ns (`b9e277e` (no zeroing)). Consume zeroing is present at both ends (ae0a97b and HEAD) | measured, uncontrolled | 155.63 ns net10 | record only (net10); owner decides |
| 31 | H27 | info | Text/FixedString32.cs:82 | no bench row for `FixedString32.Equals`, `GetHashCode`, `Unid.TryParse`, `UnidJsonConverter`; none has a budget | derived | — | add rows when a consumer sets a budget |
| 32 | H26 | info | Sync/SeqLock.cs:40 | `SeqLock` stress 2/2 (S2.2) and `Category=Stress` 5/5 (S2.6) per TFM ran on an x64 TSO host | measured | — | ARM64 run carried to Libs S1.8 |
| 33 | H24 | info | Identity/Unid.cs:45 | unit suites exist per new area: `tests/Prim.Tests/{Sync,Text,Identity,Numerics,Threading}`; commit gate 252/252 per TFM (S2.6) | measured | — | clean |

## Skipped groups
- No group skipped; the diff touches A-H. Dimensions skipped inside groups:
  - B7, B8: no hash table and no pointer chasing in the diff.
  - C10, C11, C12: no hot allocation, no boxing on a hot path, no pools.
  - D14, D15: no closure, delegate or `async` in the diff.
  - D18: `Unid` is a `readonly struct`; `FixedString` readers are `readonly` members, so no defensive copies.
  - F22: no affinity change (`ThreadAffinity` unchanged).
  - H25: no cross-component pipeline in the diff.
- `Time` and `Threading` other than `CpuTopology` and the `UtcAnchor` test accessor are unchanged since 0.1; their 0.1 rows 1-19 stand.

## Verdict
PASS — block 0 · warn 1 · info 32

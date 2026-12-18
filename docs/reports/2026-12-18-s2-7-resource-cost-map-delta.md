---
type: report
status: approved
solution: Prim
---

# Resource Cost Map — Prim 0.2 (delta vs 0.1)

_generated 2026-12-18 · model x64-zen4 v1 · static estimate, not benchmark_

**Date:** 2026-12-18

**Range:** `ae0a97b..784367f` (`v0.1.0` to the S2.7 release-prep head; no `.cs` file under `src/Prim` changes on the S2.7 branch)

**Scope:** `src/Prim/Time`, `src/Prim/Threading`, `src/Prim/Buffers`, `src/Prim/Sync`, `src/Prim/Text`, `src/Prim/Identity`, `src/Prim/Numerics`

Delta mode against [the 0.1 map](archive/2026-12-15-s1-6-resource-cost-map.md) and its node set `archive/2026-12-15-resource-cost-map-prim.json`. The model id is unchanged (`x64-zen4 v1`), so the delta is valid. Every `cycles/call`, `weight` and `static ns` value is a static estimate. Only cells marked with a SHA are measured; they come from [the S2.6 gate evidence](2026-12-17-s2-6-gate-evidence.md), [the S2.5 ring report](2026-12-16-s2-5-ring-residuals.md) and [the S2.2 SeqLock report](2026-12-16-s2-2-seqlock-reader-disasm.md). No benchmark ran for this report. Basis rules are the 0.1 rules: each load (plain or `Volatile.Read`) = `L1` 4, each `Volatile.*` adds 1, `movsxd`/`and`/`shl`/`add`/`cmp+branch` = `ALU` 1, each store = `Store` 1, one 64 B `Entry64` copy = 2×L1 + 2×Store = 10. Ring rows use `T = Entry64`, batch 32.

## 0. Header
- scope: `src/Prim/Time`, `src/Prim/Threading`, `src/Prim/Buffers`, `src/Prim/Sync`, `src/Prim/Text`, `src/Prim/Identity`, `src/Prim/Numerics`
- entry points: 156 public API entries per `PublicAPI.Shipped.txt` (0.1: 89) (hinted: 0, unknown: 154, literal: 2 — resync `1/500 ms` ResyncPolicy.cs:19, `SpinWaiter` yield `1/256` SpinWaiter.cs:40)
- nodes analyzed: 98 (0.1: 58; 2 removed, 42 added; sibling `2026-12-18-resource-cost-map-prim.json` holds the full set and is the 0.3 delta base)
- json: `schema_version` 2. Changes from 1: `scope` is an array of the seven directories (1: one path string); `bytes` may be `null` for blind exception paths; new header keys `range`, `delta_base`, `schema_changes`
- blind subgraphs: QPC body, `Thread.SpinWait(n)`, `DateTime.UtcNow`, `NativeMemory.AlignedAlloc`, native memmove above 2048 B, `Int128` divide body, `SHA256.HashData`, `Utf8JsonWriter.WriteStringValue`, MPSC batch codegen, ARM64 codegen (section 8)
- rates: hinted 0 · literal 2 · scenario 1e3/1e5/1e6, tier @1e5
- calibration: [S2.6 gate evidence](2026-12-17-s2-6-gate-evidence.md) (BDN 0.15.8; rings `b9e277e` SPSC, `03c19b5` net9 / `4a0d257` net10 MPSC with zeroing; clock `f7115fa` net9 / `b9e277e` net10; `Unid`, `FixedPoint` `363da0a`), [S2.2](2026-12-16-s2-2-seqlock-reader-disasm.md) (`227dfe1`, `WriteRound` `63cbf6a`), [S2.5](2026-12-16-s2-5-ring-residuals.md) (`1ae2fbf` disasm and probes) · env `596650fb` = net9.0.19, `611b0e15` = net10.0.13, i7-12700 · 4.9 GHz (max turbo, assumed, same as 0.1)
- budget: 4.9e9 cycles/s per core · ULTRA-HOT share limit 30%

## 1. Per-Entry Cost Table (library mode)
| entry | file:line | cycles/call | bytes/call | basis | w@1e3 | w@1e5 | w@1e6 | tier | drivers |
|---|---|---|---|---|---|---|---|---|---|
| `MpscRing.TryConsumeBatch` (n=32) | Buffers/MpscRing.cs:190 | 850 | 0 | 5 + hoist 9 + 32×(addr 4 + V-read 5 + ALU 1 + copy 10 + zero 2 + flag 2 + loop 2) + 4 | 8.5e5 | 8.5e7 | 8.5e8 | HOT@1e5 | payload copy + zero, MpscRing.cs:201-202 |
| `MpscRing.TryPublishBatch` (k=32) | Buffers/MpscRing.cs:133 | 663 | 0 | 46 (incl. CAS 25) + hoist 9 + 32×(addr 4 + copy 10 + bounds 1 + flag 2 + loop 2) | 6.6e5 | 6.6e7 | 6.6e8 | HOT@1e5 | payload copy MpscRing.cs:155 |
| `SpscRing.TryPublishBatch` (n=32) | Buffers/SpscRing.cs:169 | 435 | 0 | 24 + 5×ALU + 2×(3×ALU + call 3 + 3×ALU) + Memmove 32×(copy 10 + loop 2) + 4 | 4.4e5 | 4.4e7 | 4.4e8 | HOT@1e5 | `Memmove` SpscRing.cs:188 |
| `SpscRing.TryConsumeBatch` (n=32) | Buffers/SpscRing.cs:111 | 434 | 0 | 23 + 5×ALU + 18 + Memmove 384 + 4 | 4.3e5 | 4.3e7 | 4.3e8 | HOT@1e5 | `Memmove` SpscRing.cs:127 |
| `UnidJsonConverter.Read` | Identity/UnidJsonConverter.cs:14 | 270 + blind | 56 | virtual 7 + `GetString` Gen0 20 + `TryParse` 243 + transcoding blind | — | — | — | COLD | `GetString` UnidJsonConverter.cs:20 |
| `Unid.TryParse` / `Parse` | Identity/Unid.cs:86 | 243 ± | 0 | 3 + 16×(L1 4 + bounds 1 + HexNibble 5 + ALU 3 + loop 2) | 2.4e5 | 2.4e7 | 2.4e8 | HOT@1e5 | `HexNibble` switch Unid.cs:140 |
| `FixedString32.GetHashCode` | Text/FixedString32.cs:93 | 160 | 0 | AsSpan 22 + `AddBytes` 16×(L1 4 + 4×ALU) + 10×ALU | 1.6e5 | 1.6e7 | 1.6e8 | HOT@1e5 | `HashCode.AddBytes` |
| `UnidJsonConverter.Write` | Identity/UnidJsonConverter.cs:36 | 135 + blind | 0 | virtual 7 + 16×(4×ALU + Store 1 + bounds 1 + loop 2) + `WriteStringValue` blind | 1.4e5 | 1.4e7 | 1.4e8 | HOT@1e5 | hex loop UnidJsonConverter.cs:41 |
| `FixedString16.GetHashCode` | Text/FixedString16.cs:93 | 90 | 0 | AsSpan 16 + 8×(L1 4 + 4×ALU) + 10×ALU | 9.0e4 | 9.0e6 | 9.0e7 | HOT@1e5 | `HashCode.AddBytes` |
| `Unid.NewId` (`SystemClock`) | Identity/Unid.cs:45 | 70 ± | 0 | call 3 + null 1 + GDV 4 + `UtcNanos` 31 + div-by-const 4 + `Interlocked` 25 + 2×ALU | 7.0e4 | 7.0e6 | 7.0e7 | HOT@1e5 | shared counter UnidGenerator.cs:26 |
| `MpscRing.TryPublish` (uncontended) | Buffers/MpscRing.cs:97 | 66 ± | 0 | 2×V-read 10 + L1 4 + `Interlocked` 25 + addr 12 + copy 10 + flag 2 + 3×ALU | 6.6e4 | 6.6e6 | 6.6e7 | HOT@1e5 | CAS MpscRing.cs:114 |
| `Unid.NewId` (`ManualClock`) | Identity/Unid.cs:45 | 44 ± | 0 | call 3 + null 1 + GDV 4 + V-read 5 + 4 + `Interlocked` 25 + 2 | 4.4e4 | 4.4e6 | 4.4e7 | HOT@1e5 | shared counter UnidGenerator.cs:26 |
| `SpscRing.TryConsume` (refresh) | Buffers/SpscRing.cs:92 | 40 | 0 | 6×L1 + V-read 5 + 6×ALU + 4×Store + Volatile 1 | 4.0e4 | 4.0e6 | 4.0e7 | HOT@1e5 | slot copy SpscRing.cs:100 |
| `MpscRing.TryConsume` | Buffers/MpscRing.cs:165 | 39 | 0 | L1 4 + addr 12 + V-read 5 + ALU 1 + copy 10 + zero 2 + 2×V-write 4 + ALU 1 | 3.9e4 | 3.9e6 | 3.9e7 | HOT@1e5 | payload copy MpscRing.cs:176 |
| `SpscRing.TryPublish` | Buffers/SpscRing.cs:76 | 38 | 0 | 7×L1 + 6×ALU + 3×Store + Volatile 1 | 3.8e4 | 3.8e6 | 3.8e7 | HOT@1e5 | slot copy SpscRing.cs:85 |
| `IClock.UtcNanos` → `SystemClock` | Time/SystemClock.cs:26 | 35 | 0 | GDV 4 + `HfClock.UtcNanos` 31 | 3.5e4 | 3.5e6 | 3.5e7 | HOT@1e5 | QPC |
| `SeqLock.BeginWrite` / `EndWrite` | Sync/SeqLock.cs:23 | 32 each | 0 | L1 4 + ALU 1 + V-write 2 + `MemoryBarrier` (`Interlocked` row) 25 | 3.2e4 | 3.2e6 | 3.2e7 | HOT@1e5 | `lock or` SeqLock.cs:27, :34 |
| `HfClock.UtcNanos` | Time/HfClock.cs:37 | 31 | 0 | `SeqLock` 6 + `RDTSC` 20 + 5×ALU | 3.1e4 | 3.1e6 | 3.1e7 | HOT@1e5 | QPC |
| `FixedPoint.Multiply` / `Divide` (fast) | Numerics/FixedPoint.cs:75 | 31 | 0 | BigMul 3 + guard 3 + `Integer divide` 20 + round 5 | 3.1e4 | 3.1e6 | 3.1e7 | HOT@1e5 | `idiv` FixedPoint.cs:136 |
| `FixedPoint.DivRem128` (`Int128`) | Numerics/FixedPoint.cs:143 | 30 + blind | 0 | BigMul 3 + guard 3 + 2×call 6 + 2×Abs 8 + 10×ALU + `Int128` divide blind | 3.0e4 | 3.0e6 | 3.0e7 | HOT@1e5 | `Int128` divide FixedPoint.cs:144-145 |
| `FixedString32.Write` / `16.Write` | Text/FixedString32.cs:62 | 24 / 19 | 0 | call 3 + 3×ALU + Memmove 3 + copy 10/5 + Clear 3 + Store 1 + ALU 1 | 2.4e4 | 2.4e6 | 2.4e7 | HOT@1e5 | copy |
| `FixedString32.Equals` / `16.Equals` | Text/FixedString32.cs:82 | 22 / 12 | 0 | 4×L1 + 6×ALU / 2×L1 + 4×ALU (unrolled, assumed) | 2.2e4 | 2.2e6 | 2.2e7 | HOT@1e5 | vector compare |
| `FixedString32.Length` / `16.Length` | Text/FixedString32.cs:31 | 21 / 15 | 0 | call 3 + 2×L1/1×L1 + 7/5×ALU + 3×ALU | 2.1e4 | 2.1e6 | 2.1e7 | HOT@1e5 | `IndexOf` |
| `HfClock.NowTicks` | Time/HfClock.cs:25 | 20 | 0 | `RDTSC` 20 | 2.0e4 | 2.0e6 | 2.0e7 | HOT@1e5 | QPC |
| `MpscRing.IsEmpty` | Buffers/MpscRing.cs:62 | 22 | 0 | L1 4 + addr 12 + V-read 5 + ALU 1 | 2.2e4 | 2.2e6 | 2.2e7 | HOT@1e5 | slot base |
| `FixedPoint.ScaleOf` | Numerics/FixedPoint.cs:57 | 10 | 0 | L1 4 + 2×ALU + L1 4 | 1.0e4 | 1.0e6 | 1.0e7 | HOT@1e5 | `_powerOf10` |
| `SeqLock.BeginRead` + `TryEndRead` | Sync/SeqLock.cs:40 | 6 | 0 | `SeqLock` 6 | 6.0e3 | 6.0e5 | 6.0e6 | WARM@1e5 | — |
| `CpuTopology.LogicalCount` | Threading/CpuTopology.cs:19 | 4 | 0 | L1 4 (tier-1 constant, assumed) | 4.0e3 | 4.0e5 | 4.0e6 | WARM@1e5 | — |
| `Unid` `==` / `CompareTo` / `GetHashCode` | Identity/Unid.cs:116 | 1 / 4 / 2 | 0 | ALU | 1.0e3 | 1.0e5 | 1.0e6 | WARM@1e5 | — |
| `SpinWaiter.Wait` | Threading/SpinWaiter.cs:31 | 8 + blind | 0 | L1 4 + ALU 1 + call 3 + `SpinWait` blind | idle-bound | idle-bound | idle-bound | IDLE | unchanged |
| `UtcAnchor.Resync` (thread) | Time/UtcAnchor.cs:119 | 443 + blind | 0 | unchanged from 0.1 (lines +3) | 8.9e2 (literal 2/s) | — | — | RARE | unchanged |
| `CpuTopology` type init | Threading/CpuTopology.cs:34 | 50 + blind | 0 | `P/Invoke (marshaling)` 50 + kernel blind | — | — | — | COLD | once per process |
| `FixedString*.ToString`, `Unid.ToString` | Text/FixedString16.cs:78 | 36 / 42 / 20 | 56 / 88 / 56 | `Alloc Gen0` 20 + AsSpan + copy blind | — | — | — | COLD | `// [cold-path]` marker |

## 2. Top 20 Offenders (by weight)
| # | Tier | weight/s | cycles/call | basis | measured (Δ%) | calls/s | bytes/call | symbol | file:line | dispatch |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | HOT@1e5 | 8.5e7 | 850 | section 1 | with #2: 1513 cyc vs 54.05 ns net9 cap 64 `03c19b5` (+471%) | scenario | 0 | `MpscRing.TryConsumeBatch` | Buffers/MpscRing.cs:190 | inlined |
| 2 | HOT@1e5 | 6.6e7 | 663 | section 1 | see #1 | scenario | 0 | `MpscRing.TryPublishBatch` | Buffers/MpscRing.cs:133 | inlined |
| 3 | HOT@1e5 | 4.4e7 | 435 | section 1 | with #4: 869 cyc vs 41.18 ns net9 cap 1024 `b9e277e` (+331%) | scenario | 0 | `SpscRing.TryPublishBatch` | Buffers/SpscRing.cs:169 | inlined + `Memmove` call |
| 4 | HOT@1e5 | 4.3e7 | 434 | section 1 | see #3 | scenario | 0 | `SpscRing.TryConsumeBatch` | Buffers/SpscRing.cs:111 | inlined + `Memmove` call |
| 5 | HOT@1e5 | 2.5e7 | 246 | call 3 + `TryParse` 243 | — | scenario | 0 | `Unid.Parse` | Identity/Unid.cs:73 | direct |
| 6 | HOT@1e5 | 2.4e7 | 243 ± | section 1 | — | scenario | 0 | `Unid.TryParse` | Identity/Unid.cs:86 | direct |
| 7 | HOT@1e5 | 1.6e7 | 160 | section 1 | — | scenario | 0 | `FixedString32.GetHashCode` | Text/FixedString32.cs:93 | direct |
| 8 | HOT@1e5 | 1.4e7 | 135 | section 1 | — | scenario | 0 | `UnidJsonConverter.Write` | Identity/UnidJsonConverter.cs:36 | virtual |
| 9 | HOT@1e5 | 9.0e6 | 90 | section 1 | — | scenario | 0 | `FixedString16.GetHashCode` | Text/FixedString16.cs:93 | direct |
| 10 | HOT@1e5 | 7.0e6 | 70 ± | section 1 | 24.54 ns net9 `363da0a` (−42%) · 24.00 ns net10 (−40%) | scenario | 0 | `Unid.NewId` (`SystemClock`) | Identity/Unid.cs:45 | interface, 2 impls |
| 11 | HOT@1e5 | 6.6e6 | 66 ± | section 1 | with #14: 105 cyc vs 7.720 ns net9 cap 64 `03c19b5` (+178%) | scenario | 0 | `MpscRing.TryPublish` | Buffers/MpscRing.cs:97 | inlined (disasm) |
| 12 | HOT@1e5 | 4.4e6 | 44 ± | section 1 | 6.84 ns net9 `363da0a` (+31%) · 7.18 ns net10 (+25%) | scenario | 0 | `Unid.NewId` (`ManualClock`) | Identity/Unid.cs:45 | interface, 2 impls |
| 13 | HOT@1e5 | 4.0e6 | 40 | section 1 | with #15: 78 cyc vs 1.632 ns net9 cap 1024 `b9e277e` (+875%) | scenario | 0 | `SpscRing.TryConsume` | Buffers/SpscRing.cs:92 | inlined |
| 14 | HOT@1e5 | 3.9e6 | 39 | section 1 | see #11 | scenario | 0 | `MpscRing.TryConsume` | Buffers/MpscRing.cs:165 | inlined (disasm) |
| 15 | HOT@1e5 | 3.8e6 | 38 | section 1 | see #13 | scenario | 0 | `SpscRing.TryPublish` | Buffers/SpscRing.cs:76 | inlined |
| 16 | HOT@1e5 | 3.5e6 | 35 | GDV 4 + 31 | — | scenario | 0 | `IClock.UtcNanos` (`SystemClock`) | Time/IClock.cs:13 | interface, 2 impls |
| 17 | HOT@1e5 | 3.3e6 | 33 | 6×L1 + 5×ALU + 3×Store + Volatile 1 | — | scenario | 0 | `SpscRing.TryConsume` (fast) | Buffers/SpscRing.cs:94 | inlined |
| 18 | HOT@1e5 | 3.2e6 | 32 | section 1 | with #19 + 2×Store: 66 cyc vs `WriteRound` 12.606 ns net9 `63cbf6a` (+7%) | scenario | 0 | `SeqLock.BeginWrite` | Sync/SeqLock.cs:23 | inlined |
| 19 | HOT@1e5 | 3.2e6 | 32 | section 1 | see #18 | scenario | 0 | `SeqLock.EndWrite` | Sync/SeqLock.cs:32 | inlined |
| 20 | HOT@1e5 | 3.1e6 | 31 | `SeqLock` 6 + `RDTSC` 20 + 5×ALU | 13.337 ns net9 `f7115fa` (−53%) · 14.020 ns net10 `b9e277e` (−55%) | scenario | 0 | `HfClock.UtcNanos` | Time/HfClock.cs:37 | inlined |

### 2a. Estimate vs measurement
`static_ns = cycles / 4.9`. `Δ% = (static_ns − measured_ns) / measured_ns`. Gate TFM is net9 (`596650fb`); net10 (`611b0e15`) is record only. Ring `RoundTrip` / `NoContention` rows now loop ×1024 (S2.5 `48019ed`), so their 0.1 Δ% is not comparable.

| bench (BDN mean) | file:line | static cycles | static ns | net9 measured | Δ% net9 | net10 measured | Δ% net10 | direction |
|---|---|---|---|---|---|---|---|---|
| `HfClockBench.NowTicks` | Time/HfClock.cs:25 | 20 | 4.08 | 11.681 `f7115fa` | −65% | 12.035 `b9e277e` | −66% | under (QPC ≠ `RDTSC` row) |
| `HfClockBench.UtcNanos` | Time/HfClock.cs:37 | 31 | 6.33 | 13.337 `f7115fa` | −53% | 14.020 `b9e277e` | −55% | under (QPC row) |
| `UtcNanos − NowTicks` | Time/UtcAnchor.cs:67 | 11 | 2.24 | 1.656 | +36% | 1.986 | +13% | over (net9) |
| `SpscRingBench.Prim_RoundTrip` cap 64/1024/65536 | Buffers/SpscRing.cs:76 | 78 | 15.92 | 1.842 / 1.632 / 1.835 `b9e277e` | +764% / +875% / +767% | — | — | over |
| `SpscRingBench.Prim_TryConsume_Empty` | Buffers/SpscRing.cs:95 | 16 | 3.27 | 0.354 / 0.371 / 0.346 | +822% / +780% / +844% | — | — | over |
| `SpscRingBench.Prim_TryPublish_Full` | Buffers/SpscRing.cs:80 | 21 | 4.29 | 0.407 / 0.427 / 0.408 | +953% / +904% / +950% | — | — | over |
| `SpscRingBench.Prim_RoundTrip_Batch32` | Buffers/SpscRing.cs:169 | 869 | 177.35 | 31.61 / 41.18 / 63.01 `b9e277e` | +461% / +331% / +181% | — | — | over |
| `PrimSpscBatchDisasm.PublishBatch32` cap 1024 | Buffers/SpscRing.cs:169 | 869 | 177.35 | 38.65 `1ae2fbf` | +359% | 38.25 | +364% | over |
| `MpscRingBench.Prim_RoundTrip_NoContention` | Buffers/MpscRing.cs:97 | 105 | 21.43 | 7.720 / 7.834 / 8.316 `03c19b5` | +178% / +174% / +158% | — | — | over |
| `MpscRingBench.Prim_TryConsume_Empty` | Buffers/MpscRing.cs:170 | 22 | 4.49 | 0.364 / 0.359 / 0.362 | +1133% / +1151% / +1140% | — | — | over |
| `MpscRingBench.Prim_TryPublish_Full` | Buffers/MpscRing.cs:105 | 24 | 4.90 | 0.398 / 0.406 / 0.411 | +1131% / +1106% / +1092% | — | — | over |
| `MpscRingBench.PrimOnly_RoundTrip_Batch32` | Buffers/MpscRing.cs:133 | 1513 | 308.78 | 54.05 / 96.19 / 133.76 `03c19b5` | +471% / +221% / +131% | 56.36 / 92.39 / 155.63 `4a0d257` | +448% / +234% / +98% | over |
| `SeqLockBench.PrimRead` | Sync/SeqLock.cs:40 | 6 | 1.22 | 0.440 `227dfe1` | +178% | 0.453 | +170% | over |
| `SeqLockBench.WriteRound` | Sync/SeqLock.cs:23 | 66 | 13.47 | 12.606 `63cbf6a` | +7% | 12.739 | +6% | match (`lock or` dominates) |
| `FixedStringBench.Length16` (max of Chars 0/8/16) | Text/FixedString16.cs:31 | 15 | 3.06 | 1.601 `227dfe1` | +91% | 1.789 | +71% | over |
| `FixedStringBench.Length32` (max) | Text/FixedString32.cs:31 | 21 | 4.29 | 1.931 `227dfe1` | +122% | 2.015 | +113% | over |
| `FixedStringBench.Equals16` (max) | Text/FixedString16.cs:82 | 12 | 2.45 | 0.969 `227dfe1` | +153% | 1.011 | +142% | over |
| `UnidBench.NewId_SystemClock` | Identity/Unid.cs:45 | 70 | 14.29 | 24.54 `363da0a` | −42% | 24.00 | −40% | under (QPC row) |
| `UnidBench.NewId_ManualClock` | Identity/Unid.cs:45 | 44 | 8.98 | 6.84 `363da0a` | +31% | 7.18 | +25% | over |
| `FixedPointBench.Multiply_FastPath` | Numerics/FixedPoint.cs:75 | 31 | 6.33 | 2.35 `363da0a` | +169% | 2.74 | +131% | over |
| `FixedPointBench.Divide_FastPath` | Numerics/FixedPoint.cs:91 | 31 | 6.33 | 2.22 `363da0a` | +185% | 2.53 | +150% | over |
| `FixedPointBench.Multiply_Int128Path` | Numerics/FixedPoint.cs:143 | 30 + blind | 6.12 | 38.27 `363da0a` | −84% | 7.42 | −17% | under (`Int128` divide blind) |
| `FixedPointBench.Divide_Int128Path` | Numerics/FixedPoint.cs:143 | 30 + blind | 6.12 | 55.33 `363da0a` | −89% | 8.18 | −25% | under (`Int128` divide blind) |

| cause | rows | file:line |
|---|---|---|
| `RDTSC` row 20 cyc models raw `rdtsc`; QPC measures 11.68-12.04 ns = 57-59 cyc @4.9 GHz. Every `UtcNanos` and `Unid.NewId(SystemClock)` row inherits the gap. | NowTicks, UtcNanos, NewId | Time/HfClock.cs:25 |
| Latency sum vs throughput: BDN loops one thread (×1024 for `OperationsPerInvoke` rows); independent loads, `idiv` and copies overlap; lines stay in L1. | ring, `SeqLock` read, `FixedString`, `FixedPoint` fast | Buffers/SpscRing.cs:76 |
| `lock or` serializes the pipeline: `WriteRound` lands within 7% of the static sum, the only row inside 25%. | `WriteRound` | Sync/SeqLock.cs:27 |
| `Int128` division is a BCL call whose body the model does not cover; net9 uses a software path (38.27 / 55.33 ns), net10 is 5.2× / 6.8× faster on the same code. | `Int128` path | Numerics/FixedPoint.cs:144 |
| MPSC Batch32 cap 65536 net10 (`4a0d257`): StdDev 10.48 ns in that run; the 0.1 net10 row set is a flagged base (section 9). Record only. | MPSC Batch32 | Buffers/MpscRing.cs:190 |

## 3. Hot Tree (by thread)
```
SPSC producer · SpscRing.TryPublishBatch (32)                SpscRing.cs:169    435   scenario  0  HOT@1e5
├─ setup + free range                                        SpscRing.cs:173    24    scenario  0  HOT@1e5
├─ idx, first, basePtr null check                            SpscRing.cs:184    5     scenario  0  HOT@1e5
├─ segment 1: Span ctor + CopyTo (Memmove, vmovdqu ≤2048 B)  SpscRing.cs:188    393   scenario  0  HOT@1e5
├─ segment 2: CopyTo, length 0 when no wrap (call kept)      SpscRing.cs:189    9     scenario  0  HOT@1e5
└─ Volatile.Write(_tail) once                                SpscRing.cs:191    4     scenario  0  HOT@1e5
SPSC consumer · SpscRing.TryConsumeBatch (32)                SpscRing.cs:111    434   scenario  0  HOT@1e5
└─ same two-segment shape                                    SpscRing.cs:127    402   scenario  0  HOT@1e5
SPSC single · SpscRing.TryPublish / TryConsume               SpscRing.cs:76/92  38/40 scenario  0  HOT@1e5
MPSC producers (N threads) · MpscRing.TryPublish             MpscRing.cs:97     66 ±  scenario  0  HOT@1e5
├─ Volatile.Read _claimedTail + _headCache                   MpscRing.cs:101    14    scenario  0  HOT@1e5
├─ Interlocked.CompareExchange (retry 200 ± contended)       MpscRing.cs:114    26    scenario  0  HOT@1e5
├─ slot = _basePtr + (claimed & _mask) << 7 (disasm)         MpscRing.cs:116    12    scenario  0  HOT@1e5
├─ payload copy                                              MpscRing.cs:117    10    scenario  0  HOT@1e5
└─ Volatile.Write(flag) = 1                                  MpscRing.cs:118    2     scenario  0  HOT@1e5
MPSC producers · MpscRing.TryPublishBatch (32)               MpscRing.cs:133    663   scenario  0  HOT@1e5
├─ claim + CAS                                               MpscRing.cs:138    46    scenario  0  HOT@1e5
├─ hoist basePtr, mask                                       MpscRing.cs:150    9     scenario  0  HOT@1e5
└─ loop ×32: addr 4 + copy 10 + bounds 1 + flag 2 + loop 2   MpscRing.cs:154    608   scenario  0  HOT@1e5
MPSC consumer · MpscRing.TryConsume                          MpscRing.cs:165    39    scenario  0  HOT@1e5
├─ slot base once                                            MpscRing.cs:168    16    scenario  0  HOT@1e5
├─ Volatile.Read(flag)                                       MpscRing.cs:170    6     scenario  0  HOT@1e5
├─ item copy + InitBlockUnaligned (zeroing kept)             MpscRing.cs:176    12    scenario  0  HOT@1e5
└─ flag release 0 + head release                             MpscRing.cs:178    5     scenario  0  HOT@1e5
MPSC consumer · MpscRing.TryConsumeBatch (32)                MpscRing.cs:190    850   scenario  0  HOT@1e5
└─ loop ×32: addr 4 + flag 6 + copy 10 + zero 2 + flag 2 + 2 MpscRing.cs:199    832   scenario  0  HOT@1e5
Clock reader · HfClock.UtcNanos                              HfClock.cs:37      31    scenario  0  HOT@1e5
├─ UtcAnchor.ReadUtcNanos seqlock                            UtcAnchor.cs:71    6     scenario  0  HOT@1e5
└─ Thread.SpinWait(1) retry (publish in flight)              UtcAnchor.cs:78    blind ≤2 windows/s 0 RARE
SeqLock reader · BeginRead + data + TryEndRead               SeqLock.cs:40      6     scenario  0  WARM@1e5
├─ TryEndRead barrier: none on x64 (net10 ReadBarrier)       SeqLock.cs:60      0     scenario  0  RARE@1e5
└─ Thread.SpinWait(4) while odd                              SeqLock.cs:45      blind write windows 0 RARE
SeqLock writer · BeginWrite + stores + EndWrite              SeqLock.cs:23      64+   scenario  0  HOT@1e5
├─ odd release + MemoryBarrier (lock or)                     SeqLock.cs:26      27    scenario  0  HOT@1e5
└─ MemoryBarrier (lock or) + even release                    SeqLock.cs:34      27    scenario  0  HOT@1e5
Id caller · Unid.NewId → UnidGenerator.Next                  Unid.cs:45         70 ±  scenario  0  HOT@1e5
├─ IClock.UtcNanos (GDV) / 1_000_000 (mul-shift)             UnidGenerator.cs:25 39   scenario  0  HOT@1e5
└─ Interlocked.Increment process-wide counter                UnidGenerator.cs:26 26 ± scenario  0  HOT@1e5
Price math · FixedPoint.Multiply / Divide                    FixedPoint.cs:75   31    scenario  0  HOT@1e5
├─ fast: high == 0 && low >= 0 && divisor > 0 → idiv         FixedPoint.cs:134  28    scenario  0  HOT@1e5
└─ else Int128 / and % (negative or wide products)           FixedPoint.cs:143  30+blind scenario 0 HOT@1e5
Resync thread "Prim.HfClock.Resync" · unchanged              UtcAnchor.cs:41    443   2/s       0  RARE
Waiter · SpinWaiter.Wait · unchanged                         SpinWaiter.cs:31   8+blind idle 0   IDLE
```

## 4. Allocation Map (top 10 by bytes/s)
| # | bytes/s | bytes/call | calls/s | symbol | file:line | kind |
|---|---|---|---|---|---|---|
| 1 | cold | 56 | cold-path | `UnidJsonConverter.Read` (`GetString`, 16-char string) | Identity/UnidJsonConverter.cs:20 | Gen0, `// [cold-path]` marker |
| 2 | 0 | 0 | scenario | every other hot entry of section 1 | Buffers/MpscRing.cs:97 | none (BDN `Alloc B/op` 0 on every ring, clock, `SeqLock`, `FixedString`, `Unid.NewId`, `FixedPoint` row) |
| 3 | cold | 56 / 88 / 56 | display | `FixedString16/32.ToString`, `Unid.ToString` | Text/FixedString16.cs:78 | Gen0, `// [cold-path]` marker |
| 4 | cold | exception + message | invalid input | `Unid.Parse` throw, `FixedPoint.ThrowOutOfRange`, `UnidJsonConverter.Read` throws | Identity/Unid.cs:76 | Gen0 |
| 5 | cold | exception | use after Dispose | `SpscRing.ThrowDisposed` (`NoInlining`, `DoesNotReturn`) | Buffers/SpscRing.cs:198 | Gen0 |
| 6 | cold | 560 + cap×sizeof(T) | per ring | `SpscRing` ctor, unchanged | Buffers/SpscRing.cs:58 | Gen0 + native |
| 7 | cold | 432 + cap×stride | per ring | `MpscRing` ctor; `_stride` field removed, size assumed unchanged | Buffers/MpscRing.cs:75 | Gen0 + native |
| 8 | once | `long[18]` 168 | 1 | `FixedPoint._powerOf10` static | Numerics/FixedPoint.cs:31 | Gen0 |
| 9 | 0 | 0 | scenario | `UnidJsonConverter.Write`, `Unid.FromGuidHash` use `stackalloc` | Identity/UnidJsonConverter.cs:39 | stack |

## 5. Anti-Pattern Offenders (ULTRA-HOT violations)
No node reaches ULTRA-HOT@1e5 (0.1: 2, the MPSC batch pair). Scenario-rated trees: every node checked regardless of tier.

| Severity | Rule | symbol | file:line | evidence |
|---|---|---|---|---|
| warn | negative-operands-take-int128-path | `FixedPoint.DivRem128` | Numerics/FixedPoint.cs:134 | the fast path needs `high == 0 && low >= 0 && divisor > 0`: any negative product (`high == -1`), any product ≥ 2^63 and any `divisor <= 0` take the `Int128` path. Measured only for |product| ≥ 2^64 (`FixedPointBench` wide operands, `363da0a`): net9 `Multiply` 38.27 ns (StdDev 1.21), `Divide` 55.33 ns (StdDev 10.47) vs fast 2.35 / 2.22 ns. Negative-operand and `divisor <= 0` cost is unmeasured |
| info | interface-2-impls | `Unid.NewId` → `IClock.UtcNanos` | Time/IClock.cs:13 | `SystemClock` + `ManualClock`; GDV 4 vs vtable 8 |
| info | process-wide-atomic-counter | `UnidGenerator.Next` | Identity/UnidGenerator.cs:26 | one `lock xadd` line shared by every caller thread: `Interlocked` contended 200 ± |
| info | explicit-cctor-not-beforefieldinit | `UnidGenerator` | Identity/UnidGenerator.cs:15 | class-init check in tier-0 code and callers JIT'd before init |
| info | struct-≥64B-by-value | `FixedString32` `==`, `!=`, `Equals(FixedString32)` | Text/FixedString32.cs:101 | 64 B argument copy 10 cyc when not inlined (assumed) |
| info | alloc (cold-path marker) | `UnidJsonConverter.Read`, `FixedString*.ToString`, `Unid.ToString` | Identity/UnidJsonConverter.cs:20 | sanctioned by `// [cold-path]` |
| info | double-display-only | `FixedPoint.ToDouble` / `FromDouble` | Numerics/FixedPoint.cs:102 | documented display-only; price math stays `long` |
| info | full-fence-before-release | `SeqLock.EndWrite` | Sync/SeqLock.cs:34 | `MemoryBarrier` 25 cyc before a release store; documented ("each with a full fence") |
| info | payload-zeroing-kept | `MpscRing.TryConsume` / `TryConsumeBatch` | Buffers/MpscRing.cs:177 | owner decision 2026-12-17, `ecec32e`; now 2×Store per slot (slot base reused) |
| info | bounds-check-in-loop | `MpscRing.TryPublishBatch` `items[i]` | Buffers/MpscRing.cs:155 | loop bound `k`, not `items.Length`: 1 cyc/slot, 32 per batch (derived, no batch disasm); present in 0.1 too |
| info | empty-second-copy | `SpscRing` batch second `CopyTo` | Buffers/SpscRing.cs:189 | unconditional `Memmove` call, length 0 without wrap; S2.5 deferred, no A/B |
| info | native-memmove-sfence-windows-only | `SpscRing` batch copies > 2048 B | Buffers/SpscRing.cs:188 | `sfence` after NT stores checked on Windows x64 `coreclr.dll` only; Linux, ARM64 carried to Libs S1.8 |
| info | Thread.Sleep, DateTime.UtcNow, lock, syscall-batched | resync thread, `PolicyGate`, `SpinWaiter` | Time/UtcAnchor.cs:134 | unchanged from 0.1 (lines +3 in `UtcAnchor`) |
| none | LINQ / boxing / async / delegate / reflection / `foreach IEnumerable` | all 0.2 hot entries | Buffers/MpscRing.cs:97 | none found |

## 6. Cache-Line Report
| symbol | sizeof | issue | file:line |
|---|---|---|---|
| `SeqLock` | 128 | none: `_sequence` at offset 64, alone in a 128 B block (A8) | Sync/SeqLock.cs:19 |
| `FixedString16` | 32 | none: half a line; 0 B/op | Text/FixedString16.cs:19 |
| `FixedString32` | 64 | one line only if the container aligns it; by-value copy 64 B (section 5) | Text/FixedString32.cs:19 |
| `Unid` | 8 | none | Identity/Unid.cs:18 |
| `UnidGenerator._counter` | 8 static | shared write line for every `NewId` caller; statics block neighbours not padded | Identity/UnidGenerator.cs:13 |
| `MpscRing` slot, `T = Entry64` | stride 128 | flag line + payload line, unchanged; doc now states the 64-multiple-stride condition | Buffers/MpscRing.cs:16 |
| `MpscRing` object | 432 (assumed) | `_stride` removed; S2.5 listing offsets `_basePtr` +8, `_mask` +18, `Capacity` +1C, `_head.Value` +168 | Buffers/MpscRing.cs:25 |
| `MpscRing._headCache` | 128 | multi-writer, non-monotonic store on every refresh; unchanged from 0.1 | Buffers/MpscRing.cs:30 |
| `SpscRing`, `PaddedLong`, `UtcAnchor` statics | — | unchanged from 0.1 | Buffers/SpscRing.cs:21 |

## 7. Syscalls & Kernel Boundaries
| symbol | file:line | kind | calls/s | cycles |
|---|---|---|---|---|
| `Stopwatch.GetTimestamp` (QPC) | Time/HfClock.cs:25 | user-mode timer read (assumed) | scenario | 20 model / 57-59 measured |
| `GetActiveProcessorCount` / `sysconf` | Threading/CpuTopology.cs:34 | P/Invoke + kernel | once per process | 50 + kernel blind |
| native memmove (> 2048 B batch copy) | Buffers/SpscRing.cs:188 | CRT call, no kernel transition | per large batch | blind |
| `SHA256.HashData` | Identity/Unid.cs:62 | BCrypt (Windows) / OpenSSL (Linux) | migration only | blind |
| `Thread.Yield`, `Thread.Sleep`, `DateTime.UtcNow`, affinity, `VirtualLock`, `AlignedAlloc` | Threading/SpinWaiter.cs:41 | unchanged from 0.1 | — | — |

## 8. Blind Subgraphs
| symbol | file:line | reason | hint-key |
|---|---|---|---|
| `Stopwatch.GetTimestamp` | Time/HfClock.cs:25 | BCL → QPC; calibrated by BDN (section 2a) | use measured 11.681 ns |
| `Thread.SpinWait(n)` | Sync/SeqLock.cs:45 | runtime-normalized `pause` count (also SpinWaiter.cs:35, UtcAnchor.cs:78) | `loops[].iterations` |
| `Buffer._Memmove` native path | Buffers/SpscRing.cs:188 | taken above 0x800 B; NT stores + `sfence` verified on Windows x64 only (S2.5) | — |
| `Int128` `/` and `%` | Numerics/FixedPoint.cs:144 | BCL body; net9 software path vs net10 hardware path | use measured 38.27 / 55.33 ns net9 |
| `SHA256.HashData` | Identity/Unid.cs:62 | OS crypto provider | — |
| `Utf8JsonWriter.WriteStringValue`, `Utf8JsonReader.GetString` | Identity/UnidJsonConverter.cs:46 | UTF-16/UTF-8 transcoding and escaping | — |
| `MpscRing` batch codegen | Buffers/MpscRing.cs:154 | S2.5 disasm covers `TryPublish` + `TryConsume` only | — |
| `FixedString` `IndexOf` / `SequenceEqual` codegen | Text/FixedString16.cs:37 | vector path and unrolling assumed; no listing | — |
| ARM64 codegen of rings and `SeqLock` | Buffers/SpscRing.cs:86 | x64 evidence only; carried to Libs S1.8 | — |

## 9. Delta vs `archive/2026-12-15-resource-cost-map-prim.json`
Static regression rule: `weight` +20% or more, new syscall, or new allocation in ULTRA-HOT. None applies.

| change | symbol | file:line | weight before → after | verdict |
|---|---|---|---|---|
| improvement (`slot-address-recompute` resolved) | `MpscRing.TryConsumeBatch` | Buffers/MpscRing.cs:190 | 3.1e8 → 8.5e7 (−72.7%), ULTRA-HOT → HOT | ok |
| improvement (`slot-address-recompute` resolved) | `MpscRing.TryPublishBatch` | Buffers/MpscRing.cs:133 | 1.7e8 → 6.6e7 (−61.2%), ULTRA-HOT → HOT | ok |
| improvement (`field-reload-in-loop`, `bounds-check-net9` resolved) | `SpscRing.TryPublishBatch` | Buffers/SpscRing.cs:169 | 9.2e7 → 4.4e7 (−52.9%) | ok |
| improvement (same) | `SpscRing.TryConsumeBatch` | Buffers/SpscRing.cs:111 | 9.2e7 → 4.3e7 (−53.0%) | ok |
| improvement (`slot-address-recompute` resolved) | `MpscRing.TryConsume` | Buffers/MpscRing.cs:165 | 9.7e6 → 3.9e6 (−59.8%) | ok |
| improvement (same) | `MpscRing.TryPublish` | Buffers/MpscRing.cs:97 | 8.9e6 → 6.6e6 (−25.8%) | ok |
| improvement | `MpscRing.IsEmpty`, `TryConsume` (empty) | Buffers/MpscRing.cs:62 | 2.7e6 → 2.2e6 (−18.5%) | ok |
| improvement | `MpscRing` `InitBlockUnaligned` ×2 | Buffers/MpscRing.cs:177 | 2.0e6 / 2.1e6 → 2.0e5 (−90%) | ok; zeroing kept by owner |
| removed | `MpscRing.PublishedAt`, `MpscRing.ValueAt` | Buffers/MpscRing.cs:116 | 1.7e6 / 1.8e6 → inlined slot base 1.2e6 + `Stride` 0 | ok |
| new code, HOT@1e5 | `SeqLock`, `FixedString16/32`, `Unid`, `UnidGenerator`, `UnidJsonConverter`, `FixedPoint` | Sync/SeqLock.cs:23 | — → section 1 | ok; 1 warn (section 5) |
| new code, COLD | `CpuTopology` type init | Threading/CpuTopology.cs:34 | — → once | ok |
| new allocation (not ULTRA-HOT) | `UnidJsonConverter.Read` | Identity/UnidJsonConverter.cs:20 | — → 56 B/call, COLD (`// [cold-path]` on `GetString`) | ok |
| moved lines only | `SpscRing` single ops, `UtcAnchor` (+3), `MpscRing` counters | Time/UtcAnchor.cs:71 | unchanged | ok |
| unchanged | `HfClock`, `SystemClock`, `ManualClock`, `SpinWaiter`, `ThreadAffinity`, `NativeBuffer`, `PolicyGate` | Time/HfClock.cs:25 | unchanged | ok |

Measured, same bench body in 0.1 and 0.2 (BDN means; static model not involved):

| row | file:line | 0.1 net9 | 0.2 net9 | Δ net9 | 0.1 net10 | 0.2 net10 | Δ net10 | verdict |
|---|---|---|---|---|---|---|---|---|
| `SpscRing` `RoundTrip_Batch32` cap 64/1024/65536 | Buffers/SpscRing.cs:169 | 38.84 / 49.85 / 65.38 | 31.61 / 41.18 / 63.01 `b9e277e` | −18.6% / −17.4% / −3.6% | 35.17 / 39.15 / 57.66 `61fc658` | 28.30 / 38.00 / 57.94 `b9e277e` | −19.5% / −2.9% / +0.5% | ok |
| `PrimSpscBatchDisasm.PublishBatch32` cap 1024 | Buffers/SpscRing.cs:169 | 54.00 | 38.65 `1ae2fbf` | −28.4% | 36.48 | 38.25 | +4.9% | ok |
| `MpscRing` `PrimOnly_RoundTrip_Batch32` cap 64/1024/65536 | Buffers/MpscRing.cs:133 | 82.47 / 103.72 / 131.04 | 54.05 / 96.19 / 133.76 `03c19b5` | −34.5% / −7.3% / +2.1% | 173.39 / 112.21 / 134.68 `61fc658` (flagged base: 0.1 audit row 39, "re-run before keeping it as the net10 baseline"; never re-run) | 56.36 / 92.39 / 155.63 `4a0d257` | −67.5% / −17.7% / +15.6% | net9 ok. net10 base flagged, comparison uncontrolled: one unpinned launch per side, no in-run control, StdDev at 65536 10.48 ns (0.2) vs 2.80 ns (0.1). Other net10 runs at 65536 in the same cycle: 142.13 ns `1ae2fbf`, 139.48 ns `b9e277e` (both Option A, no zeroing). Record only |
| `HfClock.NowTicks` / `UtcNanos` | Time/HfClock.cs:25 | 12.164 / 13.721 | 11.681 / 13.337 `f7115fa` | −4.0% / −2.8% | 12.32 / 14.07 | 12.035 / 14.020 `b9e277e` | −2.3% / −0.4% | ok |

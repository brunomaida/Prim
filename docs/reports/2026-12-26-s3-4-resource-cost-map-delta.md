---
type: report
status: approved
solution: Prim
---

# Resource Cost Map — Prim 0.2.1 (delta vs 0.2.0)

_generated 2026-12-26 · model x64-zen4 v1 · static estimate, not benchmark_

**Date:** 2026-12-26

**Scope:** `src/Prim/Buffers/SpscRing.cs`, `src/Prim/Identity/UnidGenerator.cs`, `src/Prim/Identity/Unid.cs`

Range `v0.2.0..a7b4430`. This map holds only the nodes whose code, cost or bytes changed since 0.2.0. All other nodes and files keep the values of the [0.2 map](2026-12-18-s2-7-resource-cost-map-delta.md) and its [node set](2026-12-18-resource-cost-map-prim.json). The model id and the basis rules are the ones of that map, so the delta is valid. Lines moved at unchanged cost: `SpscRing.cs` −1 for `Count`, `IsFull`, `IsEmpty` and +1 from `TryPublish` (L77) down, `Unid.cs` +2 from `NewId` (L47) down, the `UnidGenerator` static constructor +6 (L21). No benchmark ran for this map. "Listing" is the Tier1 disassembly described in the [0.2.1 audit](2026-12-26-s3-4-hot-path-audit-delta.md).

## 0. Header
- scope: `src/Prim/Buffers/SpscRing.cs`, `src/Prim/Identity/UnidGenerator.cs`, `src/Prim/Identity/Unid.cs` (XML docs only)
- entry points: 4 changed public entries (hinted: 0, unknown: 4); no public API was added or removed
- nodes analyzed: 10 (sibling [2026-12-26-s3-4-resource-cost-map-delta.json](2026-12-26-s3-4-resource-cost-map-delta.json), changed nodes only); no node reaches ULTRA-HOT@1e5, and section 5 covers every changed node. The `UnidGenerator` offenders of the 0.2 map (shared atomic counter, two `IClock` implementations, static constructor) stand
- blind subgraphs: QPC body, injected `IClock` bodies, `NativeMemory` calls, ARM64 codegen (listings are x64 only)
- rates: hinted 0 · literal 0 · scenario 1e3/1e5/1e6, tier @1e5 · regression rule: `weight` +20% or more, new syscall, or new allocation in ULTRA-HOT
- calibration: none on the i7-12700 host for 0.2.1 code. The [S3.3 timings](2026-12-25-s3-3-hot-path-audit-delta.md#measurement-data) come from a shared cloud VM of unknown clock rate, so they give no Δ%
- budget: 4.9e9 cycles/s per core (i7-12700 max turbo, assumed, as in 0.2) · ULTRA-HOT share limit 30%

## 1. Per-Entry Cost Table (library mode)
| entry | file:line | cycles/call | bytes/call | basis | w@1e3 | w@1e5 | w@1e6 | tier | drivers |
|---|---|---|---|---|---|---|---|---|---|
| `Unid.NewId` (`SystemClock`) | Identity/Unid.cs:47 | 77 ± | 0 | call 3 + null 1 + epoch V-read 5 + GDV 4 + `UtcNanos` 31 + div-by-const 4 + `Interlocked` 25 + epoch check 2×ALU + 2×ALU | 7.7e4 | 7.7e6 | 7.7e7 | HOT@1e5 | clock read UnidGenerator.cs:32, counter UnidGenerator.cs:33 |
| `Unid.NewId` (`ManualClock`) | Identity/Unid.cs:47 | 51 ± | 0 | call 3 + null 1 + epoch V-read 5 + GDV 4 + V-read 5 + div-by-const 4 + `Interlocked` 25 + epoch check 2×ALU + 2×ALU | 5.1e4 | 5.1e6 | 5.1e7 | HOT@1e5 | counter UnidGenerator.cs:33 |
| `SpscRing` ctor | Buffers/SpscRing.cs:57 | 80 + blind | 552 | `NativeMemory.Alloc` 60 + `Alloc Gen0` 20 + `Clear` blind | — | — | — | COLD | native allocation SpscRing.cs:64 |
| `SpscRing.Dispose` (`PreFaultAndLock`, L73: 64 + blind, in the JSON) | Buffers/SpscRing.cs:216 | 79 | 0 | L1 4 + ALU 1 + Store 1 + L1 4 + `ByteLength` 7 + `FreeAligned` 60 + 2×Store | — | — | — | COLD | native free SpscRing.cs:220 |

## 2. Top 20 Offenders (by weight)
| # | Tier | weight/s | cycles/call | basis | measured (Δ%) | calls/s | bytes/call | symbol | file:line | dispatch |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | HOT@1e5 | 7.7e6 | 77 ± | section 1 | p50 36.8 ns `net9.0`, 35.4 ns `net10.0`, cloud VM `441235d` (no Δ%) | scenario | 0 | `Unid.NewId` (`SystemClock`) | Identity/Unid.cs:47 | interface, 2 impls |
| 2 | HOT@1e5 | 5.1e6 | 51 ± | section 1 | p50 7.8 ns `net9.0`, 7.9 ns `net10.0`, cloud VM `441235d` (no Δ%) | scenario | 0 | `Unid.NewId` (`ManualClock`) | Identity/Unid.cs:47 | interface, 2 impls |

## 3. Hot Tree (by thread)
```
Id caller · Unid.NewId → UnidGenerator.Next                Unid.cs:47           77 ±   scenario         0  HOT@1e5
├─ Volatile.Read(_epoch), one constant address (listing)   UnidGenerator.cs:31  5      scenario         0  WARM@1e5
├─ IClock.UtcNanos (GDV) / 1_000_000                       UnidGenerator.cs:32  39     scenario         0  HOT@1e5
├─ Interlocked.Increment(_counter), mask at L39            UnidGenerator.cs:33  26 ±   scenario         0  HOT@1e5
├─ counter >> 16 != epoch                                  UnidGenerator.cs:36  2      scenario         0  WARM@1e5
└─ NextInNewEpoch (one turn, SystemClock, no contention)   UnidGenerator.cs:44  104 ±  scenario/65,536  0  COLD@1e5
```

## 4. Allocation Map (top 10 by bytes/s)
One changed row, cold: `SpscRing` ctor (Buffers/SpscRing.cs:57), 552 B Gen0 + cap×sizeof(T) native per ring; 0.2.0 took 560 B. `Unid.NewId` stays at 0 B.

## 5. Anti-Pattern Offenders (ULTRA-HOT violations)
| Severity | Rule | symbol | file:line | evidence |
|---|---|---|---|---|
| warn | ring-parity-not-measured | `SpscRing.TryPublish` / `TryConsume` | Buffers/SpscRing.cs:77 | the last Relay ratio is from the 560 B object (S2.6, `b9e277e`); same instructions in the listing; audit row 1 |
| info | register-saves-outside-basis | `UnidGenerator.Next` | Identity/UnidGenerator.cs:36 | listing: `ManualClock` +2×Store + 2×L1 = 10 cyc; `SystemClock` +5 (`net9.0`), +9 (`net10.0`); audit row 10 |

## 6. Cache-Line Report
| symbol | sizeof | issue | file:line |
|---|---|---|---|
| `UnidGenerator._counter` | 8 static | not padded: apart from the `UtcAnchor` statics by placement only (audit row 14). `_epoch` (L19) is padded to 128 B | Identity/UnidGenerator.cs:18 |
| `SpscRing` object | 552 (0.2.0: 560) | none: read-only fields end 72 B before `_head.Value`, the four indexes stay 128 B apart | Buffers/SpscRing.cs:17 |

## 7. Syscalls & Kernel Boundaries
None added or removed. The rows of the [0.2 map](2026-12-18-s2-7-resource-cost-map-delta.md) section 7 stand.

## 8. Blind Subgraphs
| symbol | file:line | reason | hint-key |
|---|---|---|---|
| injected `IClock.UtcNanos` | Identity/UnidGenerator.cs:56 | a custom clock sets the restart rate: a restart needs an epoch crossing during its read | `entries[].calls_per_sec` |

## 9. Delta vs `2026-12-18-resource-cost-map-prim.json`
| change | symbol | file:line | weight before → after | verdict |
|---|---|---|---|---|
| fix cost | `Unid.NewId` (`SystemClock`) | Identity/Unid.cs:47 | 7.0e6 → 7.7e6 (+10%) | ok; with register saves counted on both sides 106 → 118 cyc `net9.0` (+11%), 101 → 117 cyc `net10.0` (+16%) |
| fix cost | `Unid.NewId` (`ManualClock`) | Identity/Unid.cs:47 | 4.4e6 → 5.1e6 (+16%) | ok on the basis rule; ⚠ with register saves counted on both sides 54 → 71 cyc `net9.0` (+31%), 49 → 66 cyc `net10.0` (+35%). `UnidBench` is record only; the owner accepted its +23% row on `net10.0` on 2026-12-25 |
| new code | `UnidGenerator.NextInNewEpoch` | Identity/UnidGenerator.cs:44 | — → 1.6e2, COLD@1e5 | ok |
| cold members | `SpscRing` ctor, `Dispose`, `PreFaultAndLock` | Buffers/SpscRing.cs:70 | object 560 → 552 B; byte length 4 cyc (field load) → 7 cyc (derived), not in the ctor | ok |

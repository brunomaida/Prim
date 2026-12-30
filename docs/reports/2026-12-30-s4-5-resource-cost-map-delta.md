---
type: report
status: approved
solution: Prim
---

# Resource Cost Map — Prim 0.2.2 (delta vs 0.2.1)

_generated 2026-12-30 · measured rows and instruction counts only; no cycle model was run_

**Date:** 2026-12-30

**Scope:** `src/Prim/Buffers/SpscRing.cs`

Range `v0.2.1..8aaaa8d`. Only the two batch methods changed. All other nodes keep the values of the [0.2.1 map](2026-12-26-s3-4-resource-cost-map-delta.md). The timings are one publish plus one drain of 64 B items on a shared cloud VM, so they are indicative. The audit is [here](2026-12-30-s4-5-hot-path-audit-delta.md).

## 1. Changed entries
| entry | file:line | change | bytes/call |
|---|---|---|---|
| `SpscRing.TryConsumeBatch` | Buffers/SpscRing.cs:114 | up to 8 items: loop, 14 instructions per item on `net9.0`; above 8: one copy call, two only across the ring end (was always two) | 0 |
| `SpscRing.TryPublishBatch` | Buffers/SpscRing.cs:181 | same | 0 |

## 2. Measured round trip, Prim mean
| items | `net9.0` before | `net9.0` after | `net10.0` after |
|---|---|---|---|
| 4 | 16.21 ns | 8.85 ns (8.85 to 12.52 ns over three runs) | 12.77 ns |
| 8 | 22.32 ns | 17.42 ns | 21.62 ns |
| 9 | 23.60 ns | 24.44 ns | 22.32 ns |
| 16 | 35.09 ns | 32.05 ns | 31.27 ns |

There is no `net10.0` run from before the change.

## 3. Allocations, syscalls, cache lines
No change.

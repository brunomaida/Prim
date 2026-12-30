---
type: report
status: approved
solution: Prim
---

# Hot-Path Audit — Prim 0.2.2 (delta vs 0.2.1)

_2026-12-30 · mode: delta + static · range: `v0.2.1..8aaaa8d` · measurements: [S4.4 fragment](../../changelog.d/archived/0.2.2/fix-261230-0-s4-4-spsc-small-batch.md) (shared cloud VM, not a baseline environment)_

**Date:** 2026-12-30

**Scope:** `src/Prim/Buffers/SpscRing.cs`

This is the only file under `src/Prim` that changed since 0.2.1, and only in `TryConsumeBatch` and `TryPublishBatch`. Every other file keeps the coverage of the [0.2.1 audit](2026-12-26-s3-4-hot-path-audit-delta.md) and the [0.2.1 cost map](2026-12-26-s3-4-resource-cost-map-delta.md).

**Listing** means the `PrimSpscBatchDisasm` output (x64 Linux, runtimes 9.0.23 and 10.0.13, `T = Entry64`).

## Hot-path justification
| file:line | symbol | frequency | evidence |
|---|---|---|---|
| Buffers/SpscRing.cs:112 | `TryConsumeBatch` | scenario 1e5/s, HOT@1e5 | [0.2.2 cost map](2026-12-30-s4-5-resource-cost-map-delta.md) section 1 |
| Buffers/SpscRing.cs:179 | `TryPublishBatch` | scenario 1e5/s, HOT@1e5 | same |

## Findings
| # | dim | sev | file:line | finding | evidence | fix / status |
|---|---|---|---|---|---|---|
| 1 | H27 | warn | Buffers/SpscRing.cs:112 | ring parity against Relay on a quiet host has not run on this code; the last quiet-host run is of the 0.2.0 ring | roadmap leaf S4.2 | open: S4.2, before the Relay S29 merge |
| 2 | A1 | info | Buffers/SpscRing.cs:112 | the second span copy ran even when the batch did not cross the end of the ring; it is now behind `first < n` | code; listing | fixed |
| 3 | A1 | info | Buffers/SpscRing.cs:18 | batches of up to 8 items use a loop. With 64 B items it is faster than the spans on `net9.0` at 4, 6 and 8 items, and about equal on `net10.0`. Other item sizes were not measured | measured, cloud VM | accepted; the comment on the constant states the limit |
| 4 | H27 | info | Buffers/SpscRing.cs:112 | on `net10.0` a batch of 6 stays about 12 % slower than Relay | measured, cloud VM; `net10.0` is record only | recorded |
| 5 | B8 | info | Buffers/SpscRing.cs:130 | the loop keeps one bounds check per item on the caller's span; `_mask` is read once, before the loop | listing | accepted: Relay pays the same check |
| 6 | F21 | info | Buffers/SpscRing.cs:139 | both paths copy between the acquire read of the other index and the release write of the own index; R7 probe: 0 full fences, Relay control 1, on both TFMs | listing; stress tests pass on both TFMs | clean |
| 7 | C9 | info | Buffers/SpscRing.cs:112 | no allocation on either path | measured, 0 B/op | clean |
| 8 | F21 | info | Buffers/SpscRing.cs:112 | ARM64 was read, not run or disassembled | derived | stays open, as in 0.2.1 |

## Skipped groups
- D Language Runtime, E Dispatch, G System Boundary: no new closure, delegate, virtual call, syscall or P/Invoke.
- B6: no field was added or moved; the object stays at 552 B (`LayoutTests`).

## Verdict
PASS — block 0 · warn 1 · info 7

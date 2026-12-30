---
adr: none
---

### fix/261230-0-s4-4-spsc-small-batch — 2026-12-30

#### Fixed
- `SpscRing<T>.TryPublishBatch` and `TryConsumeBatch`: small batches were slower than on Relay's ring. The second span copy, for the part after the end of the ring, ran even when it was empty. It is now skipped, and batches of up to 8 items are copied with a loop. No public API or behaviour change.

#### Added
- `SpscSmallBatchBench`: publish plus drain of 1, 4, 8, 9 and 16 items against the frozen Relay ring.

#### Perf
- Measured on a shared cloud VM, so indicative only; Prim/Relay ratio on `net9.0`, before and after: 4 items 1.37 to 0.82, 8 items 1.11 to 0.94, 9 items 1.12 to 1.02, 16 items 1.09 to 0.85. The 1-item rows were too noisy before the change to compare; after it the ratio is 0.32.
- `RoundTrip_Batch32` stays ahead of Relay: 0.64, 0.62 and 0.89 at capacity 64, 1024 and 65536.
- `net10.0`, after: 0.77, 1.08, 1.20, 0.95 and 0.89 for 1, 4, 8, 9 and 16 items. The 8-item row is record only.
- 0 B/op. R7: the `net9.0` probe shows 0 full fences, the Relay control 1. The quiet-host parity run is leaf S4.2.

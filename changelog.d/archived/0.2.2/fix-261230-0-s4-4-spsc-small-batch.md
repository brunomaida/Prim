---
adr: none
---

### fix/261230-0-s4-4-spsc-small-batch — 2026-12-30

#### Fixed
- `SpscRing<T>.TryPublishBatch` and `TryConsumeBatch`: small batches were slower than on Relay's ring. The second span copy, for the part after the end of the ring, ran even when it was empty. It is now skipped, and batches of up to 8 items are copied with a loop. No public API or behaviour change.

#### Added
- `SpscSmallBatchBench`: publish plus drain of 1, 4, 8, 9 and 16 items against the frozen Relay ring.

#### Perf
- Shared cloud VM, so indicative only. `SpscSmallBatchBench` on `net9.0`, Prim mean before and after, then the Prim/Relay ratio of each run: 4 items 16.21 to 8.85 ns (1.37 to 0.67; two more runs after the change gave 0.90 and 1.01), 8 items 22.32 to 17.42 ns (1.11 to 0.86), 9 items 23.60 to 24.44 ns (1.12 to 1.11), 16 items 35.09 to 32.05 ns (1.09 to 0.94). The Relay rows moved by up to 21 % between the two runs, so only the 4-item gain is well above the noise. The 1-item rows are too noisy to compare.
- `net10.0`, record only, one run after the change and none before it: 0.75, 1.03, 1.04, 1.01 and 0.86 for 1, 4, 8, 9 and 16 items.
- Loop limit: two runs each with and without the loop, mean of the Prim rows. `net9.0`: 4 items 14.1 to 11.6 ns, 6 items 16.5 to 14.1 ns, 8 items 20.0 to 16.1 ns. `net10.0`: 13.6 to 12.4 ns, 16.4 to 16.5 ns, 20.2 to 19.0 ns; there 6 items stay about 12 % slower than Relay.
- `RoundTrip_Batch32` on `net9.0` stays ahead of Relay: 0.72, 0.69 and 0.72 at capacity 64, 1024 and 65536.
- 0 B/op. R7: the Prim probe shows 0 full fences and the Relay control 1, on both TFMs. The quiet-host parity run is leaf S4.2.

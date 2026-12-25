---
adr: none
---

### fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25

#### Fixed
- `SpscRing<T>` derives its byte length instead of storing it: the object is 552 B on x64, was 560 B, the size of Relay's ring.
- `Unid.NewId` reads the clock again when other calls cross a 65,536-id epoch while it runs. Before, a call stalled between the clock read and the counter could repeat an id from an earlier counter wrap. The documented limit is now 1 ms per 4,000,000 calls, was 4,194,304.

#### Perf
- Relay pipes on this ring allocate the same bytes as on Relay's own ring in the fast SPSC rows (`net9.0`).
- `Unid.NewId`, `SystemClock`: 35.2 to 37.4 ns on `net9.0` (+6 %), 37.4 to 36.1 ns on `net10.0` (-3 %).
- `Unid.NewId`, `ManualClock`: 8.2 to 7.8 ns on `net9.0` (-5 %), 6.5 to 8.0 ns on `net10.0` (+22 %). Above the 15 % gate; accepted by the owner on 2026-12-25, since `ManualClock` serves tests and replay.
- Shared cloud VM, mean of two runs per side in A B B A order. Not comparable with the baselines in `bench-history`.

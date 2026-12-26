---
adr: none
---

### fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25

#### Fixed
- `SpscRing<T>` derives its byte length instead of storing it: the object is 552 B on x64, as Relay's ring; it was 560 B.
  - Root-cause: NA · Regression-test: Prim.Tests.Buffers.LayoutTests.SpscRing_ObjectSize_MatchesRelayRing
- `Unid.NewId` reads the clock again when the counter crosses a multiple of 65,536 during the call, the call's own increment included. Before, a call stalled between the clock read and the counter could repeat an id. Restarts run in a loop, so they never grow the stack. The documented limit is now 1 ms per 4,000,000 calls, was 4,194,304.
  - Root-cause: NA · Regression-test: Prim.Tests.Identity.UnidTests.NewId_CallStalledForOneCounterWrap_DoesNotRepeatId, NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth

#### Perf
- **measured** — `Unid.NewId`, `SystemClock`, p50 / p95: 35.3 / 36.1 → 36.8 / 40.7 ns on `net9.0` (+4 % p50), 37.5 / 38.4 → 35.4 / 40.3 ns on `net10.0` (-6 %) [BDN: UnidBench 4b23f14]
- **measured** — `Unid.NewId`, `ManualClock`, p50 / p95: 7.9 / 9.7 → 7.8 / 8.3 ns on `net9.0` (-2 %), 6.4 / 7.2 → 7.9 / 8.3 ns on `net10.0` (+23 %) [BDN: UnidBench 4b23f14]. `UnidBench` is record only; the owner accepted this row on 2026-12-25, since `ManualClock` serves tests and replay.
- **measured** — Relay pipes on this ring against Relay's own ring, fast SPSC rows, `net9.0`, one run: same bytes/op in three of four, 2 B less in the fourth (table 2 of `docs/reports/2026-12-25-s3-3-hot-path-audit-delta.md`).
- Timings are from 441235d; the later restart loop changes only the cold path.
- Shared cloud VM, mean of two runs per side in A B B A order; BDN reports no p99. Not comparable with `bench-history`.

---
adr: none
---

### feature/261215-0-s1-3-time-clock — 2026-12-15

#### Added
- `IClock` with `HfClock` (tick source, `UtcNanos` over a seqlock UTC anchor, `ResyncMode` {`Periodic`, `Never`}, `TryConfigure` gate), `ManualClock` and `SystemClock`.

#### Perf
Perf: measured — BDN 0.15.8, i7-12700, QPC 10 MHz, out-of-process, 3 launches x 30 iterations, sha 22c06c4. net9.0: Stopwatch 12.52 ns, NowTicks 12.16 ns (ratio 0.97), UtcNanos 13.72 ns; gap over NowTicks +1.56 ns, launch-level 95% CI [0.92, 2.20]. net10.0: Stopwatch 12.05 ns, NowTicks 12.32 ns (ratio 1.02), UtcNanos 14.07 ns; gap +1.75 ns, CI [1.35, 2.17]. 0 B/op on every row. UtcNanos <= NowTicks + 2 ns passes on the mean on both TFMs; both CIs straddle 2.0 ns, so the result is PASS-with-noise, not resolved at 95%. Earlier single DefaultJob runs gave 1.24, 2.28, 1.61, 2.04 ns. Only the 10 MHz path was measured; first baseline, no regression comparison.

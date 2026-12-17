---
adr: none
---

### feature/261216-0-s2-5-buffers-residuals — 2026-12-16

#### Added
- `MpscRingContendedBench` (2 and 4 producers) and the `PrimMpscRoundTripDisasm` probe.
- Ring residuals report: `docs/reports/2026-12-16-s2-5-ring-residuals.md`.

#### Changed
- `MpscRing.TryConsume` and `TryConsumeBatch` no longer zero the payload. Consumed bytes are not erased: they stay in native memory until overwritten, and `Dispose` does not clear them.
- `MpscRing` computes the slot stride per type and hoists slot addressing in batches.
- `SpscRing` batches copy at most two contiguous segments. On a disposed ring that still holds items, `TryConsumeBatch` with an empty destination now throws `NullReferenceException` (0.1 returned 0).
- Sub-ns ring round-trip rows loop x1024; their 0.1 history is not comparable.

#### Perf
- `MpscRing` `Batch32` before/after at capacity 64 / 1024 / 65536: `net9.0` -41.8 / -5.0 / +9.1 %, `net10.0` -48.4 / -19.4 / -8.9 % (includes the zeroing removal).
- `net9.0` parity with Relay: 19 PASS, 1 WARN (`MpscRing` `NoContention` 65536, ratio 1.12), 1 inconclusive, 0 FAIL. Ring rows 0 B/op.
- `SpscRing` batch probe, Prim vs Relay: -23.5 % `net9.0`, -33.8 % `net10.0`.
- Open: the bench-history drift gate exits 2 with 26 breaches, and it blocks `pack`.

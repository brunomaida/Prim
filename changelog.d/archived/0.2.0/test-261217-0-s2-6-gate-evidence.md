---
adr: none
---

### test/261217-0-s2-6-gate-evidence — 2026-12-17

#### Added
- `HfClock.UtcNanos` endurance test (60 min per TFM, both passed) and `SpinWaiterBench` record-only rows.
- S2.6 gate evidence report: gate passes on `net9.0` and `net10.0` (1 WARN-only ring row; `net10.0` `UtcNanos` PASS-with-noise).

#### Changed
- `MpscRing` `TryConsume` / `TryConsumeBatch` zero the consumed payload again (reverses `mpsc-payload-zeroing` Option A).
- Bench drift gate covers budgeted Prim rows outside the ring suites (15 % fail, 5 % warn, no noise band). Ring suites: in-run Prim/Relay ratio only, by hand.
- Methodology: the noise rule applies to `MpscRing` rows again.

#### Perf
- **estimated** — record-only, uncontrolled: unpinned `Batch32` with zeroing +8 to 12 % in three cells; `net9.0` MPSC probe 7.03 vs 6.64 ns.
- **measured** — hot path changed (`MpscRing` consume). A/B in `docs/reports/2026-12-17-s2-6-gate-evidence.md` § Payload zeroing A/B, `net9.0`, pinned, two runs: capacity 65536 zeroing 8.4 / 8.0 ns vs no zeroing 9.6 / 9.5 ns; 64 and 1024 tie. `MpscRing` re-measured unpinned with zeroing: every `net9.0` parity row passes. `UtcAnchor` also gained one test-only accessor.
- SpinWaiter first run: `BusySpin_Wait` 40.7 / 39.7 ns, `SpinThenYield_Wait` 288 / 295 ns (net9.0 / net10.0).
- `net9.0` `SpscRing` `RoundTrip` 64 (1.275) is WARN under the noise rule: asm equals Relay but for displacements.
- **measured** — `net9.0` clock, quiet host: `UtcNanos` - `NowTicks` 1.656 ns, `NowTicks` / `Stopwatch` 0.995.

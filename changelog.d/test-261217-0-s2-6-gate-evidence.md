---
adr: none
---

### test/261217-0-s2-6-gate-evidence — 2026-12-17

#### Added
- `HfClock.UtcNanos` endurance test (60 min per TFM, both passed) and `SpinWaiterBench` record-only rows.
- S2.6 gate evidence report: the Prim 0.2 gate is FAIL and leaf S2.6 stays open.

#### Changed
- `MpscRing` `TryConsume` / `TryConsumeBatch` zero the consumed payload again (reverses `mpsc-payload-zeroing` Option A).
- Bench drift gate covers budgeted Prim rows outside the ring suites (15 % fail, 5 % warn, no noise band). Ring suites: in-run Prim/Relay ratio only, by hand.
- Methodology: the noise rule applies to `MpscRing` rows again.

#### Perf
- **measured** — hot path changed (`MpscRing` consume). A/B in `docs/reports/2026-12-17-s2-6-gate-evidence.md` § Payload zeroing A/B, `net9.0`, pinned, two runs: capacity 65536 zeroing 8.4 / 8.0 ns vs no zeroing 9.6 / 9.5 ns; 64 and 1024 tie. Full re-measure pending. `UtcAnchor` also gained one test-only accessor.
- SpinWaiter first run: `BusySpin_Wait` 40.7 / 39.7 ns, `SpinThenYield_Wait` 288 / 295 ns (net9.0 / net10.0).
- Open: net9.0 `SpscRing` `RoundTrip` 64 parity 1.275 against Relay; net9.0 clock gates inconclusive.

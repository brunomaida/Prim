---
adr: none
---

### test/261217-0-s2-6-gate-evidence — 2026-12-17

#### Added
- `HfClock.UtcNanos` endurance test (60 min per TFM, both passed) and `SpinWaiterBench` record-only rows.
- S2.6 gate evidence report: the Prim 0.2 gate is FAIL and leaf S2.6 stays open.

#### Changed
- Bench drift gate scoped to budgeted Prim rows (15 % fail, 5 % warn, no noise band).
- Methodology: the noise rule cannot apply to `MpscRing` rows while consumed payloads are not zeroed.

#### Perf
- **estimated** — `UtcAnchor` gained one test-only accessor; no hot-path instruction changed. SpinWaiter first run: `BusySpin_Wait` 40.7 / 39.7 ns, `SpinThenYield_Wait` 288 / 295 ns (net9.0 / net10.0).
- Open: net9.0 `SpscRing` `RoundTrip` 64 parity 1.275 against Relay; drift breaches; net9.0 clock gates inconclusive.

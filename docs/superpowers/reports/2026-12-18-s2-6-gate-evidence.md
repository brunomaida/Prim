# Implementation Report — s2-6-gate-evidence

- **Branch:** `test/261217-0-s2-6-gate-evidence`
- **Range:** `develop..HEAD`
- **Período:** 2026-12-17 10:55 → 2026-12-18 01:29
- **Status:** `final`
- **Gerado em:** 2026-12-18 07:34

## Resumo

`HfClock.UtcNanos` endurance test (60 min per TFM, both passed) and `SpinWaiterBench` record-only rows.

## Mudanças

### Added (22)

- `benchmarks/Prim.Benchmarks/Threading/SpinWaiterBench.cs` (+32/-0, src)
- `changelog.d/test-261217-0-s2-6-gate-evidence.md` (+21/-0, doc)
- `docs/reports/2026-12-17-s2-6-gate-evidence.md` (+555/-0, doc)
- `docs/reports/bench-history/runs/20261217T172207Z-Prim.Benchmarks.Time.HfClockBench-b9e277e-45e025bd.json` (+74/-0, doc)
- `docs/reports/bench-history/runs/20261217T172556Z-Prim.Benchmarks.Threading.SpinWaiterBench-b9e277e-b831e1b1.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261217T175316Z-Prim.Benchmarks.Buffers.MpscRingBench-b9e277e-502ef3a1.json` (+380/-0, doc)
- `docs/reports/bench-history/runs/20261217T180907Z-Prim.Benchmarks.Buffers.SpscRingBench-b9e277e-a0e74aa2.json` (+431/-0, doc)
- `docs/reports/bench-history/runs/20261217T182825Z-Prim.Benchmarks.Time.HfClockBench-b9e277e-6f427b11.json` (+74/-0, doc)
- `docs/reports/bench-history/runs/20261217T183046Z-Prim.Benchmarks.Threading.SpinWaiterBench-b9e277e-f81c0bd2.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261217T184321Z-Prim.Benchmarks.Buffers.MpscRingBench-b9e277e-354952c8.json` (+380/-0, doc)
- `docs/reports/bench-history/runs/20261217T185346Z-Prim.Benchmarks.Buffers.SpscRingBench-b9e277e-76e1555c.json` (+431/-0, doc)
- `docs/reports/bench-history/runs/20261217T203208Z-Prim.Benchmarks.Time.HfClockBench-b9e277e-3311e343.json` (+74/-0, doc)
- `docs/reports/bench-history/runs/20261217T214540Z-Prim.Benchmarks.Buffers.MpscRingBench-03c19b5-934d3f9f.json` (+380/-0, doc)
- `docs/reports/bench-history/runs/20261217T221718Z-Prim.Benchmarks.Buffers.MpscRingBench-4a0d257-a399f299.json` (+380/-0, doc)
- `docs/reports/bench-history/runs/20261217T223651Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-474b0a4-afc74d39.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261217T223716Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-474b0a4-ace06a63.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261217T223809Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-474b0a4-d2fff858.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261217T224134Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-474b0a4-46fad862.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261217T224151Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-474b0a4-678da6c3.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261217T224219Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-474b0a4-c6f1e2cf.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261218T041915Z-Prim.Benchmarks.Time.HfClockBench-f7115fa-dbf70f90.json` (+74/-0, doc)
- `tests/Prim.Tests/Time/HfClockEnduranceTests.cs` (+123/-0, test)

### Changed (11)

- `CLAUDE.md` (+1/-1, doc)
- `changelog.d/feature-261216-0-s2-5-buffers-residuals.md` (+1/-3, doc)
- `docs/_index.md` (+1/-1, doc)
- `docs/bench-methodology.md` (+58/-8, doc)
- `docs/reports/bench-history/bench-history.json` (+4239/-1356, doc)
- `docs/reports/bench-history/bench-history.md` (+254/-35, doc)
- `docs/roadmap.data.json` (+5/-5, doc)
- `docs/roadmap.md` (+1/-1, doc)
- `src/Prim/Buffers/MpscRing.cs` (+4/-2, src)
- `src/Prim/Time/UtcAnchor.cs` (+3/-0, src)
- `tests/Prim.Tests/Buffers/MpscRingTests.cs` (+79/-0, test)

### Changelog fragment

**test/261217-0-s2-6-gate-evidence — 2026-12-17:**
- `HfClock.UtcNanos` endurance test (60 min per TFM, both passed) and `SpinWaiterBench` record-only rows.
- S2.6 gate evidence report: gate passes on `net9.0` and `net10.0` (1 WARN-only ring row; `net10.0` `UtcNanos` PASS-with-noise).
- `MpscRing` `TryConsume` / `TryConsumeBatch` zero the consumed payload again (reverses `mpsc-payload-zeroing` Option A).
- Bench drift gate covers budgeted Prim rows outside the ring suites (15 % fail, 5 % warn, no noise band). Ring suites: in-run Prim/Relay ratio only, by hand.
- Methodology: the noise rule applies to `MpscRing` rows again.
- **estimated** — record-only, uncontrolled: unpinned `Batch32` with zeroing +8 to 12 % in three cells; `net9.0` MPSC probe 7.03 vs 6.64 ns.
- **measured** — hot path changed (`MpscRing` consume). A/B in `docs/reports/2026-12-17-s2-6-gate-evidence.md` § Payload zeroing A/B, `net9.0`, pinned, two runs: capacity 65536 zeroing 8.4 / 8.0 ns vs no zeroing 9.6 / 9.5 ns; 64 and 1024 tie. `MpscRing` re-measured unpinned with zeroing: every `net9.0` parity row passes. `UtcAnchor` also gained one test-only accessor.
- SpinWaiter first run: `BusySpin_Wait` 40.7 / 39.7 ns, `SpinThenYield_Wait` 288 / 295 ns (net9.0 / net10.0).
- `net9.0` `SpscRing` `RoundTrip` 64 (1.275) is WARN under the noise rule: asm equals Relay but for displacements.
- **measured** — `net9.0` clock, quiet host: `UtcNanos` - `NowTicks` 1.656 ns, `NowTicks` / `Stopwatch` 0.995.

## Arquivos tocados

### src (3)

- [`benchmarks/Prim.Benchmarks/Threading/SpinWaiterBench.cs`](../../../benchmarks/Prim.Benchmarks/Threading/SpinWaiterBench.cs) — A (+32/-0)
- [`src/Prim/Buffers/MpscRing.cs`](../../../src/Prim/Buffers/MpscRing.cs) — M (+4/-2)
- [`src/Prim/Time/UtcAnchor.cs`](../../../src/Prim/Time/UtcAnchor.cs) — M (+3/-0)

### test (2)

- [`tests/Prim.Tests/Buffers/MpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/MpscRingTests.cs) — M (+79/-0)
- [`tests/Prim.Tests/Time/HfClockEnduranceTests.cs`](../../../tests/Prim.Tests/Time/HfClockEnduranceTests.cs) — A (+123/-0)

### doc (28)

- [`CLAUDE.md`](../../../CLAUDE.md) — M (+1/-1)
- [`changelog.d/feature-261216-0-s2-5-buffers-residuals.md`](../../../changelog.d/feature-261216-0-s2-5-buffers-residuals.md) — M (+1/-3)
- [`changelog.d/test-261217-0-s2-6-gate-evidence.md`](../../../changelog.d/test-261217-0-s2-6-gate-evidence.md) — A (+21/-0)
- [`docs/_index.md`](../../_index.md) — M (+1/-1)
- [`docs/bench-methodology.md`](../../bench-methodology.md) — M (+58/-8)
- [`docs/reports/2026-12-17-s2-6-gate-evidence.md`](../../reports/2026-12-17-s2-6-gate-evidence.md) — A (+555/-0)
- [`docs/reports/bench-history/bench-history.json`](../../reports/bench-history/bench-history.json) — M (+4239/-1356)
- [`docs/reports/bench-history/bench-history.md`](../../reports/bench-history/bench-history.md) — M (+254/-35)
- [`docs/reports/bench-history/runs/20261217T172207Z-Prim.Benchmarks.Time.HfClockBench-b9e277e-45e025bd.json`](../../reports/bench-history/runs/20261217T172207Z-Prim.Benchmarks.Time.HfClockBench-b9e277e-45e025bd.json) — A (+74/-0)
- [`docs/reports/bench-history/runs/20261217T172556Z-Prim.Benchmarks.Threading.SpinWaiterBench-b9e277e-b831e1b1.json`](../../reports/bench-history/runs/20261217T172556Z-Prim.Benchmarks.Threading.SpinWaiterBench-b9e277e-b831e1b1.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261217T175316Z-Prim.Benchmarks.Buffers.MpscRingBench-b9e277e-502ef3a1.json`](../../reports/bench-history/runs/20261217T175316Z-Prim.Benchmarks.Buffers.MpscRingBench-b9e277e-502ef3a1.json) — A (+380/-0)
- [`docs/reports/bench-history/runs/20261217T180907Z-Prim.Benchmarks.Buffers.SpscRingBench-b9e277e-a0e74aa2.json`](../../reports/bench-history/runs/20261217T180907Z-Prim.Benchmarks.Buffers.SpscRingBench-b9e277e-a0e74aa2.json) — A (+431/-0)
- [`docs/reports/bench-history/runs/20261217T182825Z-Prim.Benchmarks.Time.HfClockBench-b9e277e-6f427b11.json`](../../reports/bench-history/runs/20261217T182825Z-Prim.Benchmarks.Time.HfClockBench-b9e277e-6f427b11.json) — A (+74/-0)
- [`docs/reports/bench-history/runs/20261217T183046Z-Prim.Benchmarks.Threading.SpinWaiterBench-b9e277e-f81c0bd2.json`](../../reports/bench-history/runs/20261217T183046Z-Prim.Benchmarks.Threading.SpinWaiterBench-b9e277e-f81c0bd2.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261217T184321Z-Prim.Benchmarks.Buffers.MpscRingBench-b9e277e-354952c8.json`](../../reports/bench-history/runs/20261217T184321Z-Prim.Benchmarks.Buffers.MpscRingBench-b9e277e-354952c8.json) — A (+380/-0)
- [`docs/reports/bench-history/runs/20261217T185346Z-Prim.Benchmarks.Buffers.SpscRingBench-b9e277e-76e1555c.json`](../../reports/bench-history/runs/20261217T185346Z-Prim.Benchmarks.Buffers.SpscRingBench-b9e277e-76e1555c.json) — A (+431/-0)
- [`docs/reports/bench-history/runs/20261217T203208Z-Prim.Benchmarks.Time.HfClockBench-b9e277e-3311e343.json`](../../reports/bench-history/runs/20261217T203208Z-Prim.Benchmarks.Time.HfClockBench-b9e277e-3311e343.json) — A (+74/-0)
- [`docs/reports/bench-history/runs/20261217T214540Z-Prim.Benchmarks.Buffers.MpscRingBench-03c19b5-934d3f9f.json`](../../reports/bench-history/runs/20261217T214540Z-Prim.Benchmarks.Buffers.MpscRingBench-03c19b5-934d3f9f.json) — A (+380/-0)
- [`docs/reports/bench-history/runs/20261217T221718Z-Prim.Benchmarks.Buffers.MpscRingBench-4a0d257-a399f299.json`](../../reports/bench-history/runs/20261217T221718Z-Prim.Benchmarks.Buffers.MpscRingBench-4a0d257-a399f299.json) — A (+380/-0)
- [`docs/reports/bench-history/runs/20261217T223651Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-474b0a4-afc74d39.json`](../../reports/bench-history/runs/20261217T223651Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-474b0a4-afc74d39.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261217T223716Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-474b0a4-ace06a63.json`](../../reports/bench-history/runs/20261217T223716Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-474b0a4-ace06a63.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261217T223809Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-474b0a4-d2fff858.json`](../../reports/bench-history/runs/20261217T223809Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-474b0a4-d2fff858.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261217T224134Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-474b0a4-46fad862.json`](../../reports/bench-history/runs/20261217T224134Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-474b0a4-46fad862.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261217T224151Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-474b0a4-678da6c3.json`](../../reports/bench-history/runs/20261217T224151Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-474b0a4-678da6c3.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261217T224219Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-474b0a4-c6f1e2cf.json`](../../reports/bench-history/runs/20261217T224219Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-474b0a4-c6f1e2cf.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261218T041915Z-Prim.Benchmarks.Time.HfClockBench-f7115fa-dbf70f90.json`](../../reports/bench-history/runs/20261218T041915Z-Prim.Benchmarks.Time.HfClockBench-f7115fa-dbf70f90.json) — A (+74/-0)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+5/-5)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-1)

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 26

**Arquivos:**
- [`tests/Prim.Tests/Buffers/MpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/MpscRingTests.cs)
- [`tests/Prim.Tests/Time/HfClockEnduranceTests.cs`](../../../tests/Prim.Tests/Time/HfClockEnduranceTests.cs)

## Benchmarks

### `BenchmarkDotNet.Artifacts\results\Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-report-github.md`

| Method | Mean (ns) |
|---|---:|
| `PublishConsume` | 7.0 |

## Commits ↔ changelog

- **test/261217-0-s2-6-gate-evidence — 2026-12-17:** `HfClock.UtcNanos` endurance test (60 min per TFM, both passed) and `SpinWaiterBench` record-only rows.
  - [`f93f175`](https://github.com/brunomaida/Prim/commit/f93f175459f2e8353726a42f53eebe380ea3d645) test(S2.6): add HfClock UtcNanos endurance test (S2.6 Task 12)
  - [`adf8616`](https://github.com/brunomaida/Prim/commit/adf86164d01af7d2e4920adb12b6b831bd315f08) docs(S2.6): scope the bench drift gate to budgeted Prim rows (S2.6 Task 13)
  - [`351df23`](https://github.com/brunomaida/Prim/commit/351df23e33bbd14803307f20854a8f1c192a2f25) test(S2.6): assert the resync policy before the endurance loop (S2.6 Task 12)
  - [`28f630a`](https://github.com/brunomaida/Prim/commit/28f630afbce59d2fa9584e54e4106d84f2ce29d1) docs(S2.6): record Prim 0.2 gate evidence (S2.6 Task 13)
  - [`695f90f`](https://github.com/brunomaida/Prim/commit/695f90fc8e86d7f1585e5d609da636426b341a5a) docs: changelog fragment for test-261217-0-s2-6-gate-evidence
  - [`8fcb0c2`](https://github.com/brunomaida/Prim/commit/8fcb0c2cdfcea32d9f807b90c2add506359d5763) test(S2.6): cover MpscRing zeroing across wrap and unflagged slots
  - [`4a0d257`](https://github.com/brunomaida/Prim/commit/4a0d257803566f6a6eeaba7338cfe78f452627cf) docs(S2.6): record MpscRing net9.0 run with zeroing restored
  - [`474b0a4`](https://github.com/brunomaida/Prim/commit/474b0a46ed090d94f66b038877bc81bdfd39b779) docs(S2.6): record MpscRing net10.0 run with zeroing restored
  - [`612503b`](https://github.com/brunomaida/Prim/commit/612503be65153c959f13d6ff55ecf69c80a23563) docs(S2.6): record the R7 probe and contended rows after the zeroing restore
  - [`ac997bd`](https://github.com/brunomaida/Prim/commit/ac997bdfb46a061cf2ed2c84999d940362f8c5fe) docs(S2.6): state the probe host caveat and the two non-clean gate rows (S2.6 Task 13)
- **test/261217-0-s2-6-gate-evidence — 2026-12-17:** S2.6 gate evidence report: gate passes on `net9.0` and `net10.0` (1 WARN-only ring row; `net10.0` `UtcNanos` PASS-with-noise).
  - [`0c7adc1`](https://github.com/brunomaida/Prim/commit/0c7adc1ded3b90a2ac8000e245d291eb889ea641) docs(S2.6): open row (S2.6 Task 12)
  - [`f93f175`](https://github.com/brunomaida/Prim/commit/f93f175459f2e8353726a42f53eebe380ea3d645) test(S2.6): add HfClock UtcNanos endurance test (S2.6 Task 12)
  - [`adf8616`](https://github.com/brunomaida/Prim/commit/adf86164d01af7d2e4920adb12b6b831bd315f08) docs(S2.6): scope the bench drift gate to budgeted Prim rows (S2.6 Task 13)
  - [`b9e277e`](https://github.com/brunomaida/Prim/commit/b9e277e06bb87137338e7704cf1a8620b4c28e8a) docs(S2.6): scope the bench gate notes to gated ids
  - [`28f630a`](https://github.com/brunomaida/Prim/commit/28f630afbce59d2fa9584e54e4106d84f2ce29d1) docs(S2.6): record Prim 0.2 gate evidence (S2.6 Task 13)
  - [`a4ef03c`](https://github.com/brunomaida/Prim/commit/a4ef03c97295024cb3a576b1c080063187b52f94) docs(S2.6): apply review findings to the gate evidence (S2.6 Task 13)
  - [`695f90f`](https://github.com/brunomaida/Prim/commit/695f90fc8e86d7f1585e5d609da636426b341a5a) docs: changelog fragment for test-261217-0-s2-6-gate-evidence
  - [`ecec32e`](https://github.com/brunomaida/Prim/commit/ecec32ed054ac37837a267ae2489a7851c45e24e) fix(buffers): zero MpscRing payloads on consume again
  - [`03c19b5`](https://github.com/brunomaida/Prim/commit/03c19b5cc4dff5d90f91fb77078e38017f19ab66) docs(S2.6): judge ring suites by the Relay ratio, not drift
  - [`4a0d257`](https://github.com/brunomaida/Prim/commit/4a0d257803566f6a6eeaba7338cfe78f452627cf) docs(S2.6): record MpscRing net9.0 run with zeroing restored
  - [`474b0a4`](https://github.com/brunomaida/Prim/commit/474b0a46ed090d94f66b038877bc81bdfd39b779) docs(S2.6): record MpscRing net10.0 run with zeroing restored
  - [`f0c5fbe`](https://github.com/brunomaida/Prim/commit/f0c5fbefdf43f30ac2ef35d06a0e0d6a27622670) docs(S2.6): update the gate evidence after the owner decisions (S2.6 Task 13)
  - [`bb78da4`](https://github.com/brunomaida/Prim/commit/bb78da4ee6ee7aa578f4014d705e92a3d7792254) docs(S2.6): close the net9.0 clock gates with a quiet-host run (S2.6 Task 13)
  - [`ac997bd`](https://github.com/brunomaida/Prim/commit/ac997bdfb46a061cf2ed2c84999d940362f8c5fe) docs(S2.6): state the probe host caveat and the two non-clean gate rows (S2.6 Task 13)
- **test/261217-0-s2-6-gate-evidence — 2026-12-17:** `MpscRing` `TryConsume` / `TryConsumeBatch` zero the consumed payload again (reverses `mpsc-payload-zeroing` Option A).
  - [`ecec32e`](https://github.com/brunomaida/Prim/commit/ecec32ed054ac37837a267ae2489a7851c45e24e) fix(buffers): zero MpscRing payloads on consume again
  - [`8fcb0c2`](https://github.com/brunomaida/Prim/commit/8fcb0c2cdfcea32d9f807b90c2add506359d5763) test(S2.6): cover MpscRing zeroing across wrap and unflagged slots
  - [`4a0d257`](https://github.com/brunomaida/Prim/commit/4a0d257803566f6a6eeaba7338cfe78f452627cf) docs(S2.6): record MpscRing net9.0 run with zeroing restored
  - [`474b0a4`](https://github.com/brunomaida/Prim/commit/474b0a46ed090d94f66b038877bc81bdfd39b779) docs(S2.6): record MpscRing net10.0 run with zeroing restored
  - [`612503b`](https://github.com/brunomaida/Prim/commit/612503be65153c959f13d6ff55ecf69c80a23563) docs(S2.6): record the R7 probe and contended rows after the zeroing restore
- **test/261217-0-s2-6-gate-evidence — 2026-12-17:** Bench drift gate covers budgeted Prim rows outside the ring suites (15 % fail, 5 % warn, no noise band). Ring suites: in-run Prim/Relay ratio only, by hand.
  - [`adf8616`](https://github.com/brunomaida/Prim/commit/adf86164d01af7d2e4920adb12b6b831bd315f08) docs(S2.6): scope the bench drift gate to budgeted Prim rows (S2.6 Task 13)
  - [`b9e277e`](https://github.com/brunomaida/Prim/commit/b9e277e06bb87137338e7704cf1a8620b4c28e8a) docs(S2.6): scope the bench gate notes to gated ids
  - [`28f630a`](https://github.com/brunomaida/Prim/commit/28f630afbce59d2fa9584e54e4106d84f2ce29d1) docs(S2.6): record Prim 0.2 gate evidence (S2.6 Task 13)
  - [`a4ef03c`](https://github.com/brunomaida/Prim/commit/a4ef03c97295024cb3a576b1c080063187b52f94) docs(S2.6): apply review findings to the gate evidence (S2.6 Task 13)
  - [`695f90f`](https://github.com/brunomaida/Prim/commit/695f90fc8e86d7f1585e5d609da636426b341a5a) docs: changelog fragment for test-261217-0-s2-6-gate-evidence
  - [`03c19b5`](https://github.com/brunomaida/Prim/commit/03c19b5cc4dff5d90f91fb77078e38017f19ab66) docs(S2.6): judge ring suites by the Relay ratio, not drift
  - [`4a0d257`](https://github.com/brunomaida/Prim/commit/4a0d257803566f6a6eeaba7338cfe78f452627cf) docs(S2.6): record MpscRing net9.0 run with zeroing restored
  - [`474b0a4`](https://github.com/brunomaida/Prim/commit/474b0a46ed090d94f66b038877bc81bdfd39b779) docs(S2.6): record MpscRing net10.0 run with zeroing restored
  - [`612503b`](https://github.com/brunomaida/Prim/commit/612503be65153c959f13d6ff55ecf69c80a23563) docs(S2.6): record the R7 probe and contended rows after the zeroing restore
  - [`f0c5fbe`](https://github.com/brunomaida/Prim/commit/f0c5fbefdf43f30ac2ef35d06a0e0d6a27622670) docs(S2.6): update the gate evidence after the owner decisions (S2.6 Task 13)
  - [`bb78da4`](https://github.com/brunomaida/Prim/commit/bb78da4ee6ee7aa578f4014d705e92a3d7792254) docs(S2.6): close the net9.0 clock gates with a quiet-host run (S2.6 Task 13)
  - [`ac997bd`](https://github.com/brunomaida/Prim/commit/ac997bdfb46a061cf2ed2c84999d940362f8c5fe) docs(S2.6): state the probe host caveat and the two non-clean gate rows (S2.6 Task 13)
  - [`59a5fe0`](https://github.com/brunomaida/Prim/commit/59a5fe042575aec5726f121357d85f3a85a3fb26) docs(S2.6): apply the quiet-run review findings (S2.6 Task 13)
- **test/261217-0-s2-6-gate-evidence — 2026-12-17:** Methodology: the noise rule applies to `MpscRing` rows again.
  - [`adf8616`](https://github.com/brunomaida/Prim/commit/adf86164d01af7d2e4920adb12b6b831bd315f08) docs(S2.6): scope the bench drift gate to budgeted Prim rows (S2.6 Task 13)
  - [`ecec32e`](https://github.com/brunomaida/Prim/commit/ecec32ed054ac37837a267ae2489a7851c45e24e) fix(buffers): zero MpscRing payloads on consume again
  - [`8fcb0c2`](https://github.com/brunomaida/Prim/commit/8fcb0c2cdfcea32d9f807b90c2add506359d5763) test(S2.6): cover MpscRing zeroing across wrap and unflagged slots
  - [`4a0d257`](https://github.com/brunomaida/Prim/commit/4a0d257803566f6a6eeaba7338cfe78f452627cf) docs(S2.6): record MpscRing net9.0 run with zeroing restored
  - [`474b0a4`](https://github.com/brunomaida/Prim/commit/474b0a46ed090d94f66b038877bc81bdfd39b779) docs(S2.6): record MpscRing net10.0 run with zeroing restored
  - [`612503b`](https://github.com/brunomaida/Prim/commit/612503be65153c959f13d6ff55ecf69c80a23563) docs(S2.6): record the R7 probe and contended rows after the zeroing restore
  - [`ac997bd`](https://github.com/brunomaida/Prim/commit/ac997bdfb46a061cf2ed2c84999d940362f8c5fe) docs(S2.6): state the probe host caveat and the two non-clean gate rows (S2.6 Task 13)
- **test/261217-0-s2-6-gate-evidence — 2026-12-17:** **estimated** — record-only, uncontrolled: unpinned `Batch32` with zeroing +8 to 12 % in three cells; `net9.0` MPSC probe 7.03 vs 6.64 ns.
  - [`28f630a`](https://github.com/brunomaida/Prim/commit/28f630afbce59d2fa9584e54e4106d84f2ce29d1) docs(S2.6): record Prim 0.2 gate evidence (S2.6 Task 13)
  - [`ecec32e`](https://github.com/brunomaida/Prim/commit/ecec32ed054ac37837a267ae2489a7851c45e24e) fix(buffers): zero MpscRing payloads on consume again
  - [`8fcb0c2`](https://github.com/brunomaida/Prim/commit/8fcb0c2cdfcea32d9f807b90c2add506359d5763) test(S2.6): cover MpscRing zeroing across wrap and unflagged slots
  - [`4a0d257`](https://github.com/brunomaida/Prim/commit/4a0d257803566f6a6eeaba7338cfe78f452627cf) docs(S2.6): record MpscRing net9.0 run with zeroing restored
  - [`474b0a4`](https://github.com/brunomaida/Prim/commit/474b0a46ed090d94f66b038877bc81bdfd39b779) docs(S2.6): record MpscRing net10.0 run with zeroing restored
  - [`612503b`](https://github.com/brunomaida/Prim/commit/612503be65153c959f13d6ff55ecf69c80a23563) docs(S2.6): record the R7 probe and contended rows after the zeroing restore
  - [`bb78da4`](https://github.com/brunomaida/Prim/commit/bb78da4ee6ee7aa578f4014d705e92a3d7792254) docs(S2.6): close the net9.0 clock gates with a quiet-host run (S2.6 Task 13)
  - [`ac997bd`](https://github.com/brunomaida/Prim/commit/ac997bdfb46a061cf2ed2c84999d940362f8c5fe) docs(S2.6): state the probe host caveat and the two non-clean gate rows (S2.6 Task 13)
- **test/261217-0-s2-6-gate-evidence — 2026-12-17:** **measured** — hot path changed (`MpscRing` consume). A/B in `docs/reports/2026-12-17-s2-6-gate-evidence.md` § Payload zeroing A/B, `net9.0`, pinned, two runs: capacity 65536 zeroing 8.4 / 8.0 ns vs no zeroing 9.6 / 9.5 ns; 64 and 1024 tie. `MpscRing` re-measured unpinned with zeroing: every `net9.0` parity row passes. `UtcAnchor` also gained one test-only accessor.
  - [`0c7adc1`](https://github.com/brunomaida/Prim/commit/0c7adc1ded3b90a2ac8000e245d291eb889ea641) docs(S2.6): open row (S2.6 Task 12)
  - [`f93f175`](https://github.com/brunomaida/Prim/commit/f93f175459f2e8353726a42f53eebe380ea3d645) test(S2.6): add HfClock UtcNanos endurance test (S2.6 Task 12)
  - [`adf8616`](https://github.com/brunomaida/Prim/commit/adf86164d01af7d2e4920adb12b6b831bd315f08) docs(S2.6): scope the bench drift gate to budgeted Prim rows (S2.6 Task 13)
  - [`b9e277e`](https://github.com/brunomaida/Prim/commit/b9e277e06bb87137338e7704cf1a8620b4c28e8a) docs(S2.6): scope the bench gate notes to gated ids
  - [`351df23`](https://github.com/brunomaida/Prim/commit/351df23e33bbd14803307f20854a8f1c192a2f25) test(S2.6): assert the resync policy before the endurance loop (S2.6 Task 12)
  - [`28f630a`](https://github.com/brunomaida/Prim/commit/28f630afbce59d2fa9584e54e4106d84f2ce29d1) docs(S2.6): record Prim 0.2 gate evidence (S2.6 Task 13)
  - [`a4ef03c`](https://github.com/brunomaida/Prim/commit/a4ef03c97295024cb3a576b1c080063187b52f94) docs(S2.6): apply review findings to the gate evidence (S2.6 Task 13)
  - [`695f90f`](https://github.com/brunomaida/Prim/commit/695f90fc8e86d7f1585e5d609da636426b341a5a) docs: changelog fragment for test-261217-0-s2-6-gate-evidence
  - [`f198dd8`](https://github.com/brunomaida/Prim/commit/f198dd865ef863974fbc5088523dc773c2dbe018) docs(S2.6): align the clock job wording (S2.6 Task 13)
  - [`ecec32e`](https://github.com/brunomaida/Prim/commit/ecec32ed054ac37837a267ae2489a7851c45e24e) fix(buffers): zero MpscRing payloads on consume again
  - [`03c19b5`](https://github.com/brunomaida/Prim/commit/03c19b5cc4dff5d90f91fb77078e38017f19ab66) docs(S2.6): judge ring suites by the Relay ratio, not drift
  - [`8fcb0c2`](https://github.com/brunomaida/Prim/commit/8fcb0c2cdfcea32d9f807b90c2add506359d5763) test(S2.6): cover MpscRing zeroing across wrap and unflagged slots
  - [`4a0d257`](https://github.com/brunomaida/Prim/commit/4a0d257803566f6a6eeaba7338cfe78f452627cf) docs(S2.6): record MpscRing net9.0 run with zeroing restored
  - [`474b0a4`](https://github.com/brunomaida/Prim/commit/474b0a46ed090d94f66b038877bc81bdfd39b779) docs(S2.6): record MpscRing net10.0 run with zeroing restored
  - [`612503b`](https://github.com/brunomaida/Prim/commit/612503be65153c959f13d6ff55ecf69c80a23563) docs(S2.6): record the R7 probe and contended rows after the zeroing restore
  - [`f0c5fbe`](https://github.com/brunomaida/Prim/commit/f0c5fbefdf43f30ac2ef35d06a0e0d6a27622670) docs(S2.6): update the gate evidence after the owner decisions (S2.6 Task 13)
  - [`f7115fa`](https://github.com/brunomaida/Prim/commit/f7115fa0c081ceb8c9adf57b5120fc273a1d9bd2) docs(S2.6): apply the final review nits (S2.6 Task 13)
  - [`bb78da4`](https://github.com/brunomaida/Prim/commit/bb78da4ee6ee7aa578f4014d705e92a3d7792254) docs(S2.6): close the net9.0 clock gates with a quiet-host run (S2.6 Task 13)
  - [`ac997bd`](https://github.com/brunomaida/Prim/commit/ac997bdfb46a061cf2ed2c84999d940362f8c5fe) docs(S2.6): state the probe host caveat and the two non-clean gate rows (S2.6 Task 13)
  - [`59a5fe0`](https://github.com/brunomaida/Prim/commit/59a5fe042575aec5726f121357d85f3a85a3fb26) docs(S2.6): apply the quiet-run review findings (S2.6 Task 13)
- **test/261217-0-s2-6-gate-evidence — 2026-12-17:** SpinWaiter first run: `BusySpin_Wait` 40.7 / 39.7 ns, `SpinThenYield_Wait` 288 / 295 ns (net9.0 / net10.0).
  - [`5803744`](https://github.com/brunomaida/Prim/commit/58037442d7813c9991ae7bf45aa3a844ca0d5eab) perf(S2.6): add SpinWaiter benchmark (S2.6 Task 13)
  - [`ecec32e`](https://github.com/brunomaida/Prim/commit/ecec32ed054ac37837a267ae2489a7851c45e24e) fix(buffers): zero MpscRing payloads on consume again
  - [`4a0d257`](https://github.com/brunomaida/Prim/commit/4a0d257803566f6a6eeaba7338cfe78f452627cf) docs(S2.6): record MpscRing net9.0 run with zeroing restored
  - [`474b0a4`](https://github.com/brunomaida/Prim/commit/474b0a46ed090d94f66b038877bc81bdfd39b779) docs(S2.6): record MpscRing net10.0 run with zeroing restored
  - [`bb78da4`](https://github.com/brunomaida/Prim/commit/bb78da4ee6ee7aa578f4014d705e92a3d7792254) docs(S2.6): close the net9.0 clock gates with a quiet-host run (S2.6 Task 13)
  - [`59a5fe0`](https://github.com/brunomaida/Prim/commit/59a5fe042575aec5726f121357d85f3a85a3fb26) docs(S2.6): apply the quiet-run review findings (S2.6 Task 13)
- **test/261217-0-s2-6-gate-evidence — 2026-12-17:** `net9.0` `SpscRing` `RoundTrip` 64 (1.275) is WARN under the noise rule: asm equals Relay but for displacements.
  - [`ecec32e`](https://github.com/brunomaida/Prim/commit/ecec32ed054ac37837a267ae2489a7851c45e24e) fix(buffers): zero MpscRing payloads on consume again
  - [`03c19b5`](https://github.com/brunomaida/Prim/commit/03c19b5cc4dff5d90f91fb77078e38017f19ab66) docs(S2.6): judge ring suites by the Relay ratio, not drift
  - [`4a0d257`](https://github.com/brunomaida/Prim/commit/4a0d257803566f6a6eeaba7338cfe78f452627cf) docs(S2.6): record MpscRing net9.0 run with zeroing restored
  - [`bb78da4`](https://github.com/brunomaida/Prim/commit/bb78da4ee6ee7aa578f4014d705e92a3d7792254) docs(S2.6): close the net9.0 clock gates with a quiet-host run (S2.6 Task 13)
- **test/261217-0-s2-6-gate-evidence — 2026-12-17:** **measured** — `net9.0` clock, quiet host: `UtcNanos` - `NowTicks` 1.656 ns, `NowTicks` / `Stopwatch` 0.995.
  - [`f93f175`](https://github.com/brunomaida/Prim/commit/f93f175459f2e8353726a42f53eebe380ea3d645) test(S2.6): add HfClock UtcNanos endurance test (S2.6 Task 12)
  - [`f198dd8`](https://github.com/brunomaida/Prim/commit/f198dd865ef863974fbc5088523dc773c2dbe018) docs(S2.6): align the clock job wording (S2.6 Task 13)
  - [`ecec32e`](https://github.com/brunomaida/Prim/commit/ecec32ed054ac37837a267ae2489a7851c45e24e) fix(buffers): zero MpscRing payloads on consume again
  - [`4a0d257`](https://github.com/brunomaida/Prim/commit/4a0d257803566f6a6eeaba7338cfe78f452627cf) docs(S2.6): record MpscRing net9.0 run with zeroing restored
  - [`bb78da4`](https://github.com/brunomaida/Prim/commit/bb78da4ee6ee7aa578f4014d705e92a3d7792254) docs(S2.6): close the net9.0 clock gates with a quiet-host run (S2.6 Task 13)
  - [`ac997bd`](https://github.com/brunomaida/Prim/commit/ac997bdfb46a061cf2ed2c84999d940362f8c5fe) docs(S2.6): state the probe host caveat and the two non-clean gate rows (S2.6 Task 13)
  - [`59a5fe0`](https://github.com/brunomaida/Prim/commit/59a5fe042575aec5726f121357d85f3a85a3fb26) docs(S2.6): apply the quiet-run review findings (S2.6 Task 13)

### Todos os commits

- [`0c7adc1`](https://github.com/brunomaida/Prim/commit/0c7adc1ded3b90a2ac8000e245d291eb889ea641) docs(S2.6): open row (S2.6 Task 12)
- [`f93f175`](https://github.com/brunomaida/Prim/commit/f93f175459f2e8353726a42f53eebe380ea3d645) test(S2.6): add HfClock UtcNanos endurance test (S2.6 Task 12)
- [`5803744`](https://github.com/brunomaida/Prim/commit/58037442d7813c9991ae7bf45aa3a844ca0d5eab) perf(S2.6): add SpinWaiter benchmark (S2.6 Task 13)
- [`adf8616`](https://github.com/brunomaida/Prim/commit/adf86164d01af7d2e4920adb12b6b831bd315f08) docs(S2.6): scope the bench drift gate to budgeted Prim rows (S2.6 Task 13)
- [`b9e277e`](https://github.com/brunomaida/Prim/commit/b9e277e06bb87137338e7704cf1a8620b4c28e8a) docs(S2.6): scope the bench gate notes to gated ids
- [`351df23`](https://github.com/brunomaida/Prim/commit/351df23e33bbd14803307f20854a8f1c192a2f25) test(S2.6): assert the resync policy before the endurance loop (S2.6 Task 12)
- [`28f630a`](https://github.com/brunomaida/Prim/commit/28f630afbce59d2fa9584e54e4106d84f2ce29d1) docs(S2.6): record Prim 0.2 gate evidence (S2.6 Task 13)
- [`a4ef03c`](https://github.com/brunomaida/Prim/commit/a4ef03c97295024cb3a576b1c080063187b52f94) docs(S2.6): apply review findings to the gate evidence (S2.6 Task 13)
- [`695f90f`](https://github.com/brunomaida/Prim/commit/695f90fc8e86d7f1585e5d609da636426b341a5a) docs: changelog fragment for test-261217-0-s2-6-gate-evidence
- [`f198dd8`](https://github.com/brunomaida/Prim/commit/f198dd865ef863974fbc5088523dc773c2dbe018) docs(S2.6): align the clock job wording (S2.6 Task 13)
- [`ecec32e`](https://github.com/brunomaida/Prim/commit/ecec32ed054ac37837a267ae2489a7851c45e24e) fix(buffers): zero MpscRing payloads on consume again
- [`03c19b5`](https://github.com/brunomaida/Prim/commit/03c19b5cc4dff5d90f91fb77078e38017f19ab66) docs(S2.6): judge ring suites by the Relay ratio, not drift
- [`8fcb0c2`](https://github.com/brunomaida/Prim/commit/8fcb0c2cdfcea32d9f807b90c2add506359d5763) test(S2.6): cover MpscRing zeroing across wrap and unflagged slots
- [`4a0d257`](https://github.com/brunomaida/Prim/commit/4a0d257803566f6a6eeaba7338cfe78f452627cf) docs(S2.6): record MpscRing net9.0 run with zeroing restored
- [`474b0a4`](https://github.com/brunomaida/Prim/commit/474b0a46ed090d94f66b038877bc81bdfd39b779) docs(S2.6): record MpscRing net10.0 run with zeroing restored
- [`612503b`](https://github.com/brunomaida/Prim/commit/612503be65153c959f13d6ff55ecf69c80a23563) docs(S2.6): record the R7 probe and contended rows after the zeroing restore
- [`f0c5fbe`](https://github.com/brunomaida/Prim/commit/f0c5fbefdf43f30ac2ef35d06a0e0d6a27622670) docs(S2.6): update the gate evidence after the owner decisions (S2.6 Task 13)
- [`f7115fa`](https://github.com/brunomaida/Prim/commit/f7115fa0c081ceb8c9adf57b5120fc273a1d9bd2) docs(S2.6): apply the final review nits (S2.6 Task 13)
- [`bb78da4`](https://github.com/brunomaida/Prim/commit/bb78da4ee6ee7aa578f4014d705e92a3d7792254) docs(S2.6): close the net9.0 clock gates with a quiet-host run (S2.6 Task 13)
- [`ac997bd`](https://github.com/brunomaida/Prim/commit/ac997bdfb46a061cf2ed2c84999d940362f8c5fe) docs(S2.6): state the probe host caveat and the two non-clean gate rows (S2.6 Task 13)
- [`59a5fe0`](https://github.com/brunomaida/Prim/commit/59a5fe042575aec5726f121357d85f3a85a3fb26) docs(S2.6): apply the quiet-run review findings (S2.6 Task 13)

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._

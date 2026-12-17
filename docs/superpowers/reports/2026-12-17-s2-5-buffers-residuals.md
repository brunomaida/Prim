# Implementation Report — s2-5-buffers-residuals

- **Branch:** `feature/261216-0-s2-5-buffers-residuals`
- **Range:** `develop..HEAD`
- **Período:** 2026-12-16 13:55 → 2026-12-17 10:26
- **Status:** `final`
- **Gerado em:** 2026-12-17 10:26

## Resumo

`MpscRingContendedBench` (2 and 4 producers) and the `PrimMpscRoundTripDisasm` probe.

## Mudanças

### Added (16)

- `benchmarks/Prim.Benchmarks/Buffers/MpscRingContendedBench.cs` (+93/-0, src)
- `benchmarks/Prim.Benchmarks/Buffers/PrimMpscRoundTripDisasm.cs` (+36/-0, src)
- `changelog.d/feature-261216-0-s2-5-buffers-residuals.md` (+21/-0, doc)
- `docs/reports/2026-12-16-s2-5-ring-residuals.md` (+301/-0, doc)
- `docs/reports/bench-history/runs/20261216T180709Z-Prim.Benchmarks.Buffers.MpscRingBench-1ae2fbf-01cd7167.json` (+380/-0, doc)
- `docs/reports/bench-history/runs/20261216T180756Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-1ae2fbf-0fb9fc01.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261216T180812Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-1ae2fbf-2d6038d8.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261216T180829Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-1ae2fbf-515454fa.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261216T180910Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-1ae2fbf-d5fc5dee.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261216T182009Z-Prim.Benchmarks.Buffers.SpscRingBench-1ae2fbf-2e0f67ff.json` (+431/-0, doc)
- `docs/reports/bench-history/runs/20261216T182930Z-Prim.Benchmarks.Buffers.MpscRingBench-1ae2fbf-efcf8b0c.json` (+380/-0, doc)
- `docs/reports/bench-history/runs/20261216T183012Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-1ae2fbf-4a2fed4e.json` (+57/-0, doc)
- `docs/reports/bench-history/runs/20261216T183029Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-1ae2fbf-afdc80ff.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261216T183134Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-1ae2fbf-3d421038.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261216T183159Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-1ae2fbf-eb9312f8.json` (+40/-0, doc)
- `docs/reports/bench-history/runs/20261216T184258Z-Prim.Benchmarks.Buffers.SpscRingBench-1ae2fbf-c5ff9b90.json` (+431/-0, doc)

### Changed (12)

- `benchmarks/Prim.Benchmarks/Buffers/MpscRingBench.cs` (+22/-10, src)
- `benchmarks/Prim.Benchmarks/Buffers/SpscRingBench.cs` (+22/-10, src)
- `docs/_index.md` (+2/-2, doc)
- `docs/bench-methodology.md` (+3/-3, doc)
- `docs/reports/bench-history/bench-history.json` (+3183/-238, doc)
- `docs/reports/bench-history/bench-history.md` (+192/-1, doc)
- `docs/roadmap.data.json` (+19/-5, doc)
- `docs/roadmap.md` (+1/-1, doc)
- `src/Prim/Buffers/MpscRing.cs` (+39/-29, src)
- `src/Prim/Buffers/SpscRing.cs` (+22/-4, src)
- `tests/Prim.Tests/Buffers/MpscRingTests.cs` (+31/-8, test)
- `tests/Prim.Tests/Buffers/SpscRingTests.cs` (+59/-0, test)

### Changelog fragment

**feature/261216-0-s2-5-buffers-residuals — 2026-12-16:**
- `MpscRingContendedBench` (2 and 4 producers) and the `PrimMpscRoundTripDisasm` probe.
- Ring residuals report: `docs/reports/2026-12-16-s2-5-ring-residuals.md`.
- `MpscRing.TryConsume` and `TryConsumeBatch` no longer zero the payload. Consumed bytes are not erased: they stay in native memory until overwritten, and `Dispose` does not clear them.
- `MpscRing` computes the slot stride per type and hoists slot addressing in batches.
- `SpscRing` batches copy at most two contiguous segments. On a disposed ring that still holds items, `TryConsumeBatch` with an empty destination now throws `NullReferenceException` (0.1 returned 0).
- Sub-ns ring round-trip rows loop x1024; their 0.1 history is not comparable.
- `MpscRing` `Batch32` before/after at capacity 64 / 1024 / 65536: `net9.0` -41.8 / -5.0 / +9.1 %, `net10.0` -48.4 / -19.4 / -8.9 % (includes the zeroing removal).
- `net9.0` parity with Relay: 19 PASS, 1 WARN (`MpscRing` `NoContention` 65536, ratio 1.12), 1 inconclusive, 0 FAIL. Ring rows 0 B/op.
- `SpscRing` batch probe, Prim vs Relay: -23.5 % `net9.0`, -33.8 % `net10.0`.
- Open: the bench-history drift gate exits 2 with 26 breaches, and it blocks `pack`.

## Arquivos tocados

### src (6)

- [`benchmarks/Prim.Benchmarks/Buffers/MpscRingBench.cs`](../../../benchmarks/Prim.Benchmarks/Buffers/MpscRingBench.cs) — M (+22/-10)
- [`benchmarks/Prim.Benchmarks/Buffers/MpscRingContendedBench.cs`](../../../benchmarks/Prim.Benchmarks/Buffers/MpscRingContendedBench.cs) — A (+93/-0)
- [`benchmarks/Prim.Benchmarks/Buffers/PrimMpscRoundTripDisasm.cs`](../../../benchmarks/Prim.Benchmarks/Buffers/PrimMpscRoundTripDisasm.cs) — A (+36/-0)
- [`benchmarks/Prim.Benchmarks/Buffers/SpscRingBench.cs`](../../../benchmarks/Prim.Benchmarks/Buffers/SpscRingBench.cs) — M (+22/-10)
- [`src/Prim/Buffers/MpscRing.cs`](../../../src/Prim/Buffers/MpscRing.cs) — M (+39/-29)
- [`src/Prim/Buffers/SpscRing.cs`](../../../src/Prim/Buffers/SpscRing.cs) — M (+22/-4)

### test (2)

- [`tests/Prim.Tests/Buffers/MpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/MpscRingTests.cs) — M (+31/-8)
- [`tests/Prim.Tests/Buffers/SpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/SpscRingTests.cs) — M (+59/-0)

### doc (20)

- [`changelog.d/feature-261216-0-s2-5-buffers-residuals.md`](../../../changelog.d/feature-261216-0-s2-5-buffers-residuals.md) — A (+21/-0)
- [`docs/_index.md`](../../_index.md) — M (+2/-2)
- [`docs/bench-methodology.md`](../../bench-methodology.md) — M (+3/-3)
- [`docs/reports/2026-12-16-s2-5-ring-residuals.md`](../../reports/2026-12-16-s2-5-ring-residuals.md) — A (+301/-0)
- [`docs/reports/bench-history/bench-history.json`](../../reports/bench-history/bench-history.json) — M (+3183/-238)
- [`docs/reports/bench-history/bench-history.md`](../../reports/bench-history/bench-history.md) — M (+192/-1)
- [`docs/reports/bench-history/runs/20261216T180709Z-Prim.Benchmarks.Buffers.MpscRingBench-1ae2fbf-01cd7167.json`](../../reports/bench-history/runs/20261216T180709Z-Prim.Benchmarks.Buffers.MpscRingBench-1ae2fbf-01cd7167.json) — A (+380/-0)
- [`docs/reports/bench-history/runs/20261216T180756Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-1ae2fbf-0fb9fc01.json`](../../reports/bench-history/runs/20261216T180756Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-1ae2fbf-0fb9fc01.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261216T180812Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-1ae2fbf-2d6038d8.json`](../../reports/bench-history/runs/20261216T180812Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-1ae2fbf-2d6038d8.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261216T180829Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-1ae2fbf-515454fa.json`](../../reports/bench-history/runs/20261216T180829Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-1ae2fbf-515454fa.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261216T180910Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-1ae2fbf-d5fc5dee.json`](../../reports/bench-history/runs/20261216T180910Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-1ae2fbf-d5fc5dee.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261216T182009Z-Prim.Benchmarks.Buffers.SpscRingBench-1ae2fbf-2e0f67ff.json`](../../reports/bench-history/runs/20261216T182009Z-Prim.Benchmarks.Buffers.SpscRingBench-1ae2fbf-2e0f67ff.json) — A (+431/-0)
- [`docs/reports/bench-history/runs/20261216T182930Z-Prim.Benchmarks.Buffers.MpscRingBench-1ae2fbf-efcf8b0c.json`](../../reports/bench-history/runs/20261216T182930Z-Prim.Benchmarks.Buffers.MpscRingBench-1ae2fbf-efcf8b0c.json) — A (+380/-0)
- [`docs/reports/bench-history/runs/20261216T183012Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-1ae2fbf-4a2fed4e.json`](../../reports/bench-history/runs/20261216T183012Z-Prim.Benchmarks.Buffers.MpscRingContendedBench-1ae2fbf-4a2fed4e.json) — A (+57/-0)
- [`docs/reports/bench-history/runs/20261216T183029Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-1ae2fbf-afdc80ff.json`](../../reports/bench-history/runs/20261216T183029Z-Prim.Benchmarks.Buffers.PrimMpscRoundTripDisasm-1ae2fbf-afdc80ff.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261216T183134Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-1ae2fbf-3d421038.json`](../../reports/bench-history/runs/20261216T183134Z-Prim.Benchmarks.Buffers.PrimSpscBatchDisasm-1ae2fbf-3d421038.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261216T183159Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-1ae2fbf-eb9312f8.json`](../../reports/bench-history/runs/20261216T183159Z-Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-1ae2fbf-eb9312f8.json) — A (+40/-0)
- [`docs/reports/bench-history/runs/20261216T184258Z-Prim.Benchmarks.Buffers.SpscRingBench-1ae2fbf-c5ff9b90.json`](../../reports/bench-history/runs/20261216T184258Z-Prim.Benchmarks.Buffers.SpscRingBench-1ae2fbf-c5ff9b90.json) — A (+431/-0)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+19/-5)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-1)

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 43

**Arquivos:**
- [`tests/Prim.Tests/Buffers/MpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/MpscRingTests.cs)
- [`tests/Prim.Tests/Buffers/SpscRingTests.cs`](../../../tests/Prim.Tests/Buffers/SpscRingTests.cs)

## Benchmarks

### `BenchmarkDotNet.Artifacts\results\Prim.Benchmarks.Buffers.SpscRingBench-report-github.md`

| Method | Mean (ns) |
|---|---:|
| `Prim_RoundTrip` | 1.3 |
| `Prim_RoundTrip` | 1.5 |
| `Prim_RoundTrip` | 3.7 |
| `Prim_RoundTrip_Batch32` | 27.5 |
| `Prim_RoundTrip_Batch32` | 39.7 |
| `Prim_RoundTrip_Batch32` | 58.7 |
| `Prim_TryConsume_Empty` | 0.3 |
| `Prim_TryConsume_Empty` | 0.3 |
| `Prim_TryConsume_Empty` | 0.3 |
| `Prim_TryPublish_Full` | 0.4 |
| `Prim_TryPublish_Full` | 0.4 |
| `Prim_TryPublish_Full` | 0.4 |

### `BenchmarkDotNet.Artifacts\results\Prim.Benchmarks.Buffers.RelaySpscBatchDisasm-report-github.md`

| Method | Mean (ns) |
|---|---:|
| `PublishBatch32` | 57.7 |

## Commits ↔ changelog

- **feature/261216-0-s2-5-buffers-residuals — 2026-12-16:** `MpscRingContendedBench` (2 and 4 producers) and the `PrimMpscRoundTripDisasm` probe.
  - [`f825555`](https://github.com/brunomaida/Prim/commit/f8255551b9a63c7a7e913d09b648714f6eb3a651) perf(S2.5): compute MpscRing stride per type and hoist slot addressing (S2.5 Task 8)
- **feature/261216-0-s2-5-buffers-residuals — 2026-12-16:** Ring residuals report: `docs/reports/2026-12-16-s2-5-ring-residuals.md`.
  - [`918ebab`](https://github.com/brunomaida/Prim/commit/918ebab851762f5ab48f672312666f22c4750670) docs(S2.5): open row (S2.5 Task 8)
  - [`54963ea`](https://github.com/brunomaida/Prim/commit/54963ea6e62c515cb18366aebc4a94368af4a5c4) test(S2.5): make byte-ring flag test detect a wrong stride (S2.5 Task 8)
  - [`48019ed`](https://github.com/brunomaida/Prim/commit/48019ed8258d3136a7413ace014c47b0bdf3fd91) perf(S2.5): amplify ring round-trip rows and add a contended MPSC bench (S2.5 Task 10)
  - [`092fcba`](https://github.com/brunomaida/Prim/commit/092fcbaecd73e41cb1742afc097e038171db2d96) perf(S2.5): record ring parity and R7 after the 0.2 ring edits (S2.5 Task 10)
  - [`870588c`](https://github.com/brunomaida/Prim/commit/870588c3ccd208b42c505e699c8cefdf5db81822) chore(S2.5): rebuild roadmap data after the ring residuals report (S2.5 Task 10)
  - [`e6c6357`](https://github.com/brunomaida/Prim/commit/e6c63577cb51726605ebded0324e3e44f925f6ea) docs(S2.5): apply final review findings and add the changelog fragment
  - [`9d5fb71`](https://github.com/brunomaida/Prim/commit/9d5fb71e7f4393cfa34c72573ad0207326dfb008) test(S2.5): rename byte-ring flag stride test
  - [`7301df5`](https://github.com/brunomaida/Prim/commit/7301df58742accf9b8d5eddb4b74ed432661097f) Merge branch 'develop' into feature/261216-0-s2-5-buffers-residuals
- **feature/261216-0-s2-5-buffers-residuals — 2026-12-16:** `MpscRing.TryConsume` and `TryConsumeBatch` no longer zero the payload. Consumed bytes are not erased: they stay in native memory until overwritten, and `Dispose` does not clear them.
  - [`f825555`](https://github.com/brunomaida/Prim/commit/f8255551b9a63c7a7e913d09b648714f6eb3a651) perf(S2.5): compute MpscRing stride per type and hoist slot addressing (S2.5 Task 8)
  - [`020253f`](https://github.com/brunomaida/Prim/commit/020253f2c192105b81668e847c7994b26092222a) perf(S2.5): copy SpscRing batches as contiguous segments (S2.5 Task 9)
  - [`8c0d4a1`](https://github.com/brunomaida/Prim/commit/8c0d4a1c0c6e9a11512d250d44dfb433fb7759c2) test(S2.5): make the SpscRing dispose test detect a removed null check (S2.5 Task 9)
- **feature/261216-0-s2-5-buffers-residuals — 2026-12-16:** `MpscRing` computes the slot stride per type and hoists slot addressing in batches.
  - [`f825555`](https://github.com/brunomaida/Prim/commit/f8255551b9a63c7a7e913d09b648714f6eb3a651) perf(S2.5): compute MpscRing stride per type and hoist slot addressing (S2.5 Task 8)
  - [`54963ea`](https://github.com/brunomaida/Prim/commit/54963ea6e62c515cb18366aebc4a94368af4a5c4) test(S2.5): make byte-ring flag test detect a wrong stride (S2.5 Task 8)
  - [`020253f`](https://github.com/brunomaida/Prim/commit/020253f2c192105b81668e847c7994b26092222a) perf(S2.5): copy SpscRing batches as contiguous segments (S2.5 Task 9)
  - [`9d5fb71`](https://github.com/brunomaida/Prim/commit/9d5fb71e7f4393cfa34c72573ad0207326dfb008) test(S2.5): rename byte-ring flag stride test
- **feature/261216-0-s2-5-buffers-residuals — 2026-12-16:** `SpscRing` batches copy at most two contiguous segments. On a disposed ring that still holds items, `TryConsumeBatch` with an empty destination now throws `NullReferenceException` (0.1 returned 0).
  - [`54963ea`](https://github.com/brunomaida/Prim/commit/54963ea6e62c515cb18366aebc4a94368af4a5c4) test(S2.5): make byte-ring flag test detect a wrong stride (S2.5 Task 8)
  - [`020253f`](https://github.com/brunomaida/Prim/commit/020253f2c192105b81668e847c7994b26092222a) perf(S2.5): copy SpscRing batches as contiguous segments (S2.5 Task 9)
  - [`8c0d4a1`](https://github.com/brunomaida/Prim/commit/8c0d4a1c0c6e9a11512d250d44dfb433fb7759c2) test(S2.5): make the SpscRing dispose test detect a removed null check (S2.5 Task 9)
  - [`48019ed`](https://github.com/brunomaida/Prim/commit/48019ed8258d3136a7413ace014c47b0bdf3fd91) perf(S2.5): amplify ring round-trip rows and add a contended MPSC bench (S2.5 Task 10)
  - [`092fcba`](https://github.com/brunomaida/Prim/commit/092fcbaecd73e41cb1742afc097e038171db2d96) perf(S2.5): record ring parity and R7 after the 0.2 ring edits (S2.5 Task 10)
  - [`870588c`](https://github.com/brunomaida/Prim/commit/870588c3ccd208b42c505e699c8cefdf5db81822) chore(S2.5): rebuild roadmap data after the ring residuals report (S2.5 Task 10)
  - [`9d5fb71`](https://github.com/brunomaida/Prim/commit/9d5fb71e7f4393cfa34c72573ad0207326dfb008) test(S2.5): rename byte-ring flag stride test
- **feature/261216-0-s2-5-buffers-residuals — 2026-12-16:** Sub-ns ring round-trip rows loop x1024; their 0.1 history is not comparable.
  - [`54963ea`](https://github.com/brunomaida/Prim/commit/54963ea6e62c515cb18366aebc4a94368af4a5c4) test(S2.5): make byte-ring flag test detect a wrong stride (S2.5 Task 8)
  - [`48019ed`](https://github.com/brunomaida/Prim/commit/48019ed8258d3136a7413ace014c47b0bdf3fd91) perf(S2.5): amplify ring round-trip rows and add a contended MPSC bench (S2.5 Task 10)
  - [`092fcba`](https://github.com/brunomaida/Prim/commit/092fcbaecd73e41cb1742afc097e038171db2d96) perf(S2.5): record ring parity and R7 after the 0.2 ring edits (S2.5 Task 10)
  - [`870588c`](https://github.com/brunomaida/Prim/commit/870588c3ccd208b42c505e699c8cefdf5db81822) chore(S2.5): rebuild roadmap data after the ring residuals report (S2.5 Task 10)
  - [`9d5fb71`](https://github.com/brunomaida/Prim/commit/9d5fb71e7f4393cfa34c72573ad0207326dfb008) test(S2.5): rename byte-ring flag stride test
- **feature/261216-0-s2-5-buffers-residuals — 2026-12-16:** `MpscRing` `Batch32` before/after at capacity 64 / 1024 / 65536: `net9.0` -41.8 / -5.0 / +9.1 %, `net10.0` -48.4 / -19.4 / -8.9 % (includes the zeroing removal).
  - [`f825555`](https://github.com/brunomaida/Prim/commit/f8255551b9a63c7a7e913d09b648714f6eb3a651) perf(S2.5): compute MpscRing stride per type and hoist slot addressing (S2.5 Task 8)
  - [`020253f`](https://github.com/brunomaida/Prim/commit/020253f2c192105b81668e847c7994b26092222a) perf(S2.5): copy SpscRing batches as contiguous segments (S2.5 Task 9)
  - [`092fcba`](https://github.com/brunomaida/Prim/commit/092fcbaecd73e41cb1742afc097e038171db2d96) perf(S2.5): record ring parity and R7 after the 0.2 ring edits (S2.5 Task 10)
  - [`870588c`](https://github.com/brunomaida/Prim/commit/870588c3ccd208b42c505e699c8cefdf5db81822) chore(S2.5): rebuild roadmap data after the ring residuals report (S2.5 Task 10)
- **feature/261216-0-s2-5-buffers-residuals — 2026-12-16:** `net9.0` parity with Relay: 19 PASS, 1 WARN (`MpscRing` `NoContention` 65536, ratio 1.12), 1 inconclusive, 0 FAIL. Ring rows 0 B/op.
  - [`f825555`](https://github.com/brunomaida/Prim/commit/f8255551b9a63c7a7e913d09b648714f6eb3a651) perf(S2.5): compute MpscRing stride per type and hoist slot addressing (S2.5 Task 8)
  - [`54963ea`](https://github.com/brunomaida/Prim/commit/54963ea6e62c515cb18366aebc4a94368af4a5c4) test(S2.5): make byte-ring flag test detect a wrong stride (S2.5 Task 8)
  - [`48019ed`](https://github.com/brunomaida/Prim/commit/48019ed8258d3136a7413ace014c47b0bdf3fd91) perf(S2.5): amplify ring round-trip rows and add a contended MPSC bench (S2.5 Task 10)
  - [`092fcba`](https://github.com/brunomaida/Prim/commit/092fcbaecd73e41cb1742afc097e038171db2d96) perf(S2.5): record ring parity and R7 after the 0.2 ring edits (S2.5 Task 10)
  - [`870588c`](https://github.com/brunomaida/Prim/commit/870588c3ccd208b42c505e699c8cefdf5db81822) chore(S2.5): rebuild roadmap data after the ring residuals report (S2.5 Task 10)
  - [`9d5fb71`](https://github.com/brunomaida/Prim/commit/9d5fb71e7f4393cfa34c72573ad0207326dfb008) test(S2.5): rename byte-ring flag stride test
- **feature/261216-0-s2-5-buffers-residuals — 2026-12-16:** `SpscRing` batch probe, Prim vs Relay: -23.5 % `net9.0`, -33.8 % `net10.0`.
  - [`f825555`](https://github.com/brunomaida/Prim/commit/f8255551b9a63c7a7e913d09b648714f6eb3a651) perf(S2.5): compute MpscRing stride per type and hoist slot addressing (S2.5 Task 8)
  - [`020253f`](https://github.com/brunomaida/Prim/commit/020253f2c192105b81668e847c7994b26092222a) perf(S2.5): copy SpscRing batches as contiguous segments (S2.5 Task 9)
  - [`8c0d4a1`](https://github.com/brunomaida/Prim/commit/8c0d4a1c0c6e9a11512d250d44dfb433fb7759c2) test(S2.5): make the SpscRing dispose test detect a removed null check (S2.5 Task 9)
- **feature/261216-0-s2-5-buffers-residuals — 2026-12-16:** Open: the bench-history drift gate exits 2 with 26 breaches, and it blocks `pack`.
  - [`918ebab`](https://github.com/brunomaida/Prim/commit/918ebab851762f5ab48f672312666f22c4750670) docs(S2.5): open row (S2.5 Task 8)
  - [`48019ed`](https://github.com/brunomaida/Prim/commit/48019ed8258d3136a7413ace014c47b0bdf3fd91) perf(S2.5): amplify ring round-trip rows and add a contended MPSC bench (S2.5 Task 10)

### Todos os commits

- [`918ebab`](https://github.com/brunomaida/Prim/commit/918ebab851762f5ab48f672312666f22c4750670) docs(S2.5): open row (S2.5 Task 8)
- [`f825555`](https://github.com/brunomaida/Prim/commit/f8255551b9a63c7a7e913d09b648714f6eb3a651) perf(S2.5): compute MpscRing stride per type and hoist slot addressing (S2.5 Task 8)
- [`54963ea`](https://github.com/brunomaida/Prim/commit/54963ea6e62c515cb18366aebc4a94368af4a5c4) test(S2.5): make byte-ring flag test detect a wrong stride (S2.5 Task 8)
- [`020253f`](https://github.com/brunomaida/Prim/commit/020253f2c192105b81668e847c7994b26092222a) perf(S2.5): copy SpscRing batches as contiguous segments (S2.5 Task 9)
- [`8c0d4a1`](https://github.com/brunomaida/Prim/commit/8c0d4a1c0c6e9a11512d250d44dfb433fb7759c2) test(S2.5): make the SpscRing dispose test detect a removed null check (S2.5 Task 9)
- [`48019ed`](https://github.com/brunomaida/Prim/commit/48019ed8258d3136a7413ace014c47b0bdf3fd91) perf(S2.5): amplify ring round-trip rows and add a contended MPSC bench (S2.5 Task 10)
- [`1ae2fbf`](https://github.com/brunomaida/Prim/commit/1ae2fbf2ffe7d2a3e9e4a435da0f5aa3637a78eb) perf(S2.5): align contended producer priority and guard the item split (S2.5 Task 10)
- [`092fcba`](https://github.com/brunomaida/Prim/commit/092fcbaecd73e41cb1742afc097e038171db2d96) perf(S2.5): record ring parity and R7 after the 0.2 ring edits (S2.5 Task 10)
- [`870588c`](https://github.com/brunomaida/Prim/commit/870588c3ccd208b42c505e699c8cefdf5db81822) chore(S2.5): rebuild roadmap data after the ring residuals report (S2.5 Task 10)
- [`e6c6357`](https://github.com/brunomaida/Prim/commit/e6c63577cb51726605ebded0324e3e44f925f6ea) docs(S2.5): apply final review findings and add the changelog fragment
- [`9d5fb71`](https://github.com/brunomaida/Prim/commit/9d5fb71e7f4393cfa34c72573ad0207326dfb008) test(S2.5): rename byte-ring flag stride test
- [`7301df5`](https://github.com/brunomaida/Prim/commit/7301df58742accf9b8d5eddb4b74ed432661097f) Merge branch 'develop' into feature/261216-0-s2-5-buffers-residuals

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._

# Implementation Report — s3-3-ring-size-unid-stall

- **Branch:** `fix/261225-0-s3-3-ring-size-unid-stall`
- **Range:** `develop..HEAD`
- **Período:** 2026-12-25 21:08 → 2026-12-25 22:38
- **Status:** `final`
- **Gerado em:** 2026-12-25 22:38

## Resumo

`SpscRing<T>` derives its byte length instead of storing it: the object is 552 B on x64, as Relay's ring; it was 560 B.

## Mudanças

### Added (2)

- `changelog.d/fix-261225-0-s3-3-ring-size-unid-stall.md` (+18/-0, doc)
- `docs/reports/2026-12-25-s3-3-hot-path-audit-delta.md` (+38/-0, doc)

### Changed (9)

- `docs/_index.md` (+1/-1, doc)
- `docs/roadmap.config.json` (+1/-1, doc)
- `docs/roadmap.data.json` (+49/-5, doc)
- `docs/roadmap.md` (+1/-0, doc)
- `src/Prim/Buffers/SpscRing.cs` (+8/-7, src)
- `src/Prim/Identity/Unid.cs` (+6/-4, src)
- `src/Prim/Identity/UnidGenerator.cs` (+34/-2, src)
- `tests/Prim.Tests/Buffers/LayoutTests.cs` (+15/-0, test)
- `tests/Prim.Tests/Identity/UnidTests.cs` (+63/-0, test)

### Changelog fragment

**fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25:**
- `SpscRing<T>` derives its byte length instead of storing it: the object is 552 B on x64, as Relay's ring; it was 560 B.
- Root-cause: NA · Regression-test: Prim.Tests.Buffers.LayoutTests.SpscRing_ObjectSize_MatchesRelayRing
- `Unid.NewId` reads the clock again when other calls cross a 65,536-id epoch while it runs. Before, a call stalled between the clock read and the counter could repeat an id. Restarts run in a loop, so they never grow the stack. The documented limit is now 1 ms per 4,000,000 calls, was 4,194,304.
- Root-cause: NA · Regression-test: Prim.Tests.Identity.UnidTests.NewId_CallStalledForOneCounterWrap_DoesNotRepeatId, NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth
- **measured** — `Unid.NewId`, `SystemClock`, p50 / p95: 35.3 / 36.1 → 36.8 / 40.7 ns on `net9.0` (+4 % p50), 37.5 / 38.4 → 35.4 / 40.3 ns on `net10.0` (-6 %) [BDN: UnidBench 4b23f14]
- **measured** — `Unid.NewId`, `ManualClock`, p50 / p95: 7.9 / 9.7 → 7.8 / 8.3 ns on `net9.0` (-2 %), 6.4 / 7.2 → 7.9 / 8.3 ns on `net10.0` (+23 %) [BDN: UnidBench 4b23f14]. `UnidBench` is record only; the owner accepted this row on 2026-12-25, since `ManualClock` serves tests and replay.
- Relay pipes on this ring allocate the same bytes as on Relay's own ring in the fast SPSC rows (`net9.0`).
- Timings are from 441235d; the later restart loop changes only the cold path.
- Shared cloud VM, mean of two runs per side in A B B A order; BDN reports no p99. Not comparable with `bench-history`.

## Arquivos tocados

### src (3)

- [`src/Prim/Buffers/SpscRing.cs`](../../../src/Prim/Buffers/SpscRing.cs) — M (+8/-7)
- [`src/Prim/Identity/Unid.cs`](../../../src/Prim/Identity/Unid.cs) — M (+6/-4)
- [`src/Prim/Identity/UnidGenerator.cs`](../../../src/Prim/Identity/UnidGenerator.cs) — M (+34/-2)

### test (2)

- [`tests/Prim.Tests/Buffers/LayoutTests.cs`](../../../tests/Prim.Tests/Buffers/LayoutTests.cs) — M (+15/-0)
- [`tests/Prim.Tests/Identity/UnidTests.cs`](../../../tests/Prim.Tests/Identity/UnidTests.cs) — M (+63/-0)

### doc (6)

- [`changelog.d/fix-261225-0-s3-3-ring-size-unid-stall.md`](../../../changelog.d/fix-261225-0-s3-3-ring-size-unid-stall.md) — A (+18/-0)
- [`docs/_index.md`](../../_index.md) — M (+1/-1)
- [`docs/reports/2026-12-25-s3-3-hot-path-audit-delta.md`](../../reports/2026-12-25-s3-3-hot-path-audit-delta.md) — A (+38/-0)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+1/-1)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+49/-5)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-0)

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 14

**Arquivos:**
- [`tests/Prim.Tests/Buffers/LayoutTests.cs`](../../../tests/Prim.Tests/Buffers/LayoutTests.cs)
- [`tests/Prim.Tests/Identity/UnidTests.cs`](../../../tests/Prim.Tests/Identity/UnidTests.cs)

## Commits ↔ changelog

- **fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25:** `SpscRing<T>` derives its byte length instead of storing it: the object is 552 B on x64, as Relay's ring; it was 560 B.
  - [`95a1bf4`](https://github.com/brunomaida/Prim/commit/95a1bf4bddd4d3185bc4d5509c12a733a20e5291) fix(S3.3): derive the SpscRing byte length instead of storing it
  - [`9a4b224`](https://github.com/brunomaida/Prim/commit/9a4b224dc2e9addc5a1c1ccc4aeaa5a847b86625) fix(S3.3): restart Unid.NewId in a loop instead of recursion
- **fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25:** Root-cause: NA · Regression-test: Prim.Tests.Buffers.LayoutTests.SpscRing_ObjectSize_MatchesRelayRing
  - [`6f27972`](https://github.com/brunomaida/Prim/commit/6f27972401e9fbd33208f438adc0b5ad07f1aa76) test(S3.3): check stack growth, not an exact depth
- **fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25:** `Unid.NewId` reads the clock again when other calls cross a 65,536-id epoch while it runs. Before, a call stalled between the clock read and the counter could repeat an id. Restarts run in a loop, so they never grow the stack. The documented limit is now 1 ms per 4,000,000 calls, was 4,194,304.
  - [`40f102c`](https://github.com/brunomaida/Prim/commit/40f102c1f90cb528aedd459e82386794737adf81) fix(S3.3): read the clock again when a stalled NewId call spans a counter wrap
  - [`26c843a`](https://github.com/brunomaida/Prim/commit/26c843ac3920c3c0d47a7cb3f19311bbdb9de837) docs(S3.3): wrap the NewId remarks
  - [`dc950c5`](https://github.com/brunomaida/Prim/commit/dc950c5bc18126bc42d4192414d2f37d0d068c4e) perf(S3.3): keep the stall retry of NewId out of line
  - [`441235d`](https://github.com/brunomaida/Prim/commit/441235d27b48937776be534d1eca48f669b242aa) perf(S3.3): detect a stalled NewId call through a read-mostly epoch
  - [`9a4b224`](https://github.com/brunomaida/Prim/commit/9a4b224dc2e9addc5a1c1ccc4aeaa5a847b86625) fix(S3.3): restart Unid.NewId in a loop instead of recursion
  - [`d22862a`](https://github.com/brunomaida/Prim/commit/d22862a9d71107e042dad7fdd6d8ecce21e90be0) docs(S3.3): record the restart loop
  - [`6f27972`](https://github.com/brunomaida/Prim/commit/6f27972401e9fbd33208f438adc0b5ad07f1aa76) test(S3.3): check stack growth, not an exact depth
- **fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25:** Root-cause: NA · Regression-test: Prim.Tests.Identity.UnidTests.NewId_CallStalledForOneCounterWrap_DoesNotRepeatId, NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth
  - [`6f27972`](https://github.com/brunomaida/Prim/commit/6f27972401e9fbd33208f438adc0b5ad07f1aa76) test(S3.3): check stack growth, not an exact depth
- **fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25:** **measured** — `Unid.NewId`, `SystemClock`, p50 / p95: 35.3 / 36.1 → 36.8 / 40.7 ns on `net9.0` (+4 % p50), 37.5 / 38.4 → 35.4 / 40.3 ns on `net10.0` (-6 %) [BDN: UnidBench 4b23f14]
  - [`40f102c`](https://github.com/brunomaida/Prim/commit/40f102c1f90cb528aedd459e82386794737adf81) fix(S3.3): read the clock again when a stalled NewId call spans a counter wrap
  - [`26c843a`](https://github.com/brunomaida/Prim/commit/26c843ac3920c3c0d47a7cb3f19311bbdb9de837) docs(S3.3): wrap the NewId remarks
  - [`dc950c5`](https://github.com/brunomaida/Prim/commit/dc950c5bc18126bc42d4192414d2f37d0d068c4e) perf(S3.3): keep the stall retry of NewId out of line
  - [`441235d`](https://github.com/brunomaida/Prim/commit/441235d27b48937776be534d1eca48f669b242aa) perf(S3.3): detect a stalled NewId call through a read-mostly epoch
  - [`e033532`](https://github.com/brunomaida/Prim/commit/e03353201d0472a31fc60734bf19d680aebc1a4e) docs(S3.3): record the measured cost of both fixes
  - [`9a4b224`](https://github.com/brunomaida/Prim/commit/9a4b224dc2e9addc5a1c1ccc4aeaa5a847b86625) fix(S3.3): restart Unid.NewId in a loop instead of recursion
- **fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25:** **measured** — `Unid.NewId`, `ManualClock`, p50 / p95: 7.9 / 9.7 → 7.8 / 8.3 ns on `net9.0` (-2 %), 6.4 / 7.2 → 7.9 / 8.3 ns on `net10.0` (+23 %) [BDN: UnidBench 4b23f14]. `UnidBench` is record only; the owner accepted this row on 2026-12-25, since `ManualClock` serves tests and replay.
  - [`40f102c`](https://github.com/brunomaida/Prim/commit/40f102c1f90cb528aedd459e82386794737adf81) fix(S3.3): read the clock again when a stalled NewId call spans a counter wrap
  - [`26c843a`](https://github.com/brunomaida/Prim/commit/26c843ac3920c3c0d47a7cb3f19311bbdb9de837) docs(S3.3): wrap the NewId remarks
  - [`dc950c5`](https://github.com/brunomaida/Prim/commit/dc950c5bc18126bc42d4192414d2f37d0d068c4e) perf(S3.3): keep the stall retry of NewId out of line
  - [`441235d`](https://github.com/brunomaida/Prim/commit/441235d27b48937776be534d1eca48f669b242aa) perf(S3.3): detect a stalled NewId call through a read-mostly epoch
  - [`e033532`](https://github.com/brunomaida/Prim/commit/e03353201d0472a31fc60734bf19d680aebc1a4e) docs(S3.3): record the measured cost of both fixes
  - [`f1fd246`](https://github.com/brunomaida/Prim/commit/f1fd246006b8198a606b092dde180ae33bcd69fb) docs(S3.3): record the accepted ManualClock cost
  - [`9a4b224`](https://github.com/brunomaida/Prim/commit/9a4b224dc2e9addc5a1c1ccc4aeaa5a847b86625) fix(S3.3): restart Unid.NewId in a loop instead of recursion
  - [`d22862a`](https://github.com/brunomaida/Prim/commit/d22862a9d71107e042dad7fdd6d8ecce21e90be0) docs(S3.3): record the restart loop
- **fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25:** Relay pipes on this ring allocate the same bytes as on Relay's own ring in the fast SPSC rows (`net9.0`).
  - [`6e361f2`](https://github.com/brunomaida/Prim/commit/6e361f27b7bd8c14872f2784dfae7a634434c8e6) docs(S3.3): open the leaf for the 0.2.1 fixes
  - [`95a1bf4`](https://github.com/brunomaida/Prim/commit/95a1bf4bddd4d3185bc4d5509c12a733a20e5291) fix(S3.3): derive the SpscRing byte length instead of storing it
  - [`40f102c`](https://github.com/brunomaida/Prim/commit/40f102c1f90cb528aedd459e82386794737adf81) fix(S3.3): read the clock again when a stalled NewId call spans a counter wrap
  - [`26c843a`](https://github.com/brunomaida/Prim/commit/26c843ac3920c3c0d47a7cb3f19311bbdb9de837) docs(S3.3): wrap the NewId remarks
  - [`dc950c5`](https://github.com/brunomaida/Prim/commit/dc950c5bc18126bc42d4192414d2f37d0d068c4e) perf(S3.3): keep the stall retry of NewId out of line
  - [`441235d`](https://github.com/brunomaida/Prim/commit/441235d27b48937776be534d1eca48f669b242aa) perf(S3.3): detect a stalled NewId call through a read-mostly epoch
  - [`e033532`](https://github.com/brunomaida/Prim/commit/e03353201d0472a31fc60734bf19d680aebc1a4e) docs(S3.3): record the measured cost of both fixes
  - [`f1fd246`](https://github.com/brunomaida/Prim/commit/f1fd246006b8198a606b092dde180ae33bcd69fb) docs(S3.3): record the accepted ManualClock cost
  - [`5810e0d`](https://github.com/brunomaida/Prim/commit/5810e0d97d9495db5ad27b4d2aecafd8462b4fa3) docs(S3.3): complete the changelog fragment and add the delta hot-path audit
  - [`d269fe7`](https://github.com/brunomaida/Prim/commit/d269fe778265ec296fb3dd5b76a02f41e96cc379) chore: regenerate docs index and roadmap data
  - [`9a4b224`](https://github.com/brunomaida/Prim/commit/9a4b224dc2e9addc5a1c1ccc4aeaa5a847b86625) fix(S3.3): restart Unid.NewId in a loop instead of recursion
  - [`d22862a`](https://github.com/brunomaida/Prim/commit/d22862a9d71107e042dad7fdd6d8ecce21e90be0) docs(S3.3): record the restart loop
  - [`6f27972`](https://github.com/brunomaida/Prim/commit/6f27972401e9fbd33208f438adc0b5ad07f1aa76) test(S3.3): check stack growth, not an exact depth
- **fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25:** Timings are from 441235d; the later restart loop changes only the cold path.
  - [`5810e0d`](https://github.com/brunomaida/Prim/commit/5810e0d97d9495db5ad27b4d2aecafd8462b4fa3) docs(S3.3): complete the changelog fragment and add the delta hot-path audit
  - [`9a4b224`](https://github.com/brunomaida/Prim/commit/9a4b224dc2e9addc5a1c1ccc4aeaa5a847b86625) fix(S3.3): restart Unid.NewId in a loop instead of recursion
  - [`d22862a`](https://github.com/brunomaida/Prim/commit/d22862a9d71107e042dad7fdd6d8ecce21e90be0) docs(S3.3): record the restart loop
- **fix/261225-0-s3-3-ring-size-unid-stall — 2026-12-25:** Shared cloud VM, mean of two runs per side in A B B A order; BDN reports no p99. Not comparable with `bench-history`.
  - [`6f27972`](https://github.com/brunomaida/Prim/commit/6f27972401e9fbd33208f438adc0b5ad07f1aa76) test(S3.3): check stack growth, not an exact depth

### Todos os commits

- [`6e361f2`](https://github.com/brunomaida/Prim/commit/6e361f27b7bd8c14872f2784dfae7a634434c8e6) docs(S3.3): open the leaf for the 0.2.1 fixes
- [`95a1bf4`](https://github.com/brunomaida/Prim/commit/95a1bf4bddd4d3185bc4d5509c12a733a20e5291) fix(S3.3): derive the SpscRing byte length instead of storing it
- [`40f102c`](https://github.com/brunomaida/Prim/commit/40f102c1f90cb528aedd459e82386794737adf81) fix(S3.3): read the clock again when a stalled NewId call spans a counter wrap
- [`26c843a`](https://github.com/brunomaida/Prim/commit/26c843ac3920c3c0d47a7cb3f19311bbdb9de837) docs(S3.3): wrap the NewId remarks
- [`dc950c5`](https://github.com/brunomaida/Prim/commit/dc950c5bc18126bc42d4192414d2f37d0d068c4e) perf(S3.3): keep the stall retry of NewId out of line
- [`441235d`](https://github.com/brunomaida/Prim/commit/441235d27b48937776be534d1eca48f669b242aa) perf(S3.3): detect a stalled NewId call through a read-mostly epoch
- [`e033532`](https://github.com/brunomaida/Prim/commit/e03353201d0472a31fc60734bf19d680aebc1a4e) docs(S3.3): record the measured cost of both fixes
- [`f1fd246`](https://github.com/brunomaida/Prim/commit/f1fd246006b8198a606b092dde180ae33bcd69fb) docs(S3.3): record the accepted ManualClock cost
- [`5810e0d`](https://github.com/brunomaida/Prim/commit/5810e0d97d9495db5ad27b4d2aecafd8462b4fa3) docs(S3.3): complete the changelog fragment and add the delta hot-path audit
- [`d269fe7`](https://github.com/brunomaida/Prim/commit/d269fe778265ec296fb3dd5b76a02f41e96cc379) chore: regenerate docs index and roadmap data
- [`9a4b224`](https://github.com/brunomaida/Prim/commit/9a4b224dc2e9addc5a1c1ccc4aeaa5a847b86625) fix(S3.3): restart Unid.NewId in a loop instead of recursion
- [`d22862a`](https://github.com/brunomaida/Prim/commit/d22862a9d71107e042dad7fdd6d8ecce21e90be0) docs(S3.3): record the restart loop
- [`6f27972`](https://github.com/brunomaida/Prim/commit/6f27972401e9fbd33208f438adc0b5ad07f1aa76) test(S3.3): check stack growth, not an exact depth

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
